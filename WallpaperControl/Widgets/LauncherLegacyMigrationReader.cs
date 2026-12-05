using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
namespace WallpaperControl;

// Pure raw-data analysis: never uses LauncherSettings.Parse, PATH resolution or filesystem existence.
internal sealed class LauncherLegacyMigrationReader(LauncherManagedAssets assets)
{
    private static readonly HashSet<string> settings = ["Enabled", "Locked", "Style", "ShowNames", "Columns", "MaximumHeight", "Location", "Entries", "Width", "Height"];
    private static readonly HashSet<string> entryFields = ["Id", "Name", "Target", "Arguments", "ManagedShortcut", "CustomIcon", "Favicon", "FaviconFor", "WorkingDirectory"];
    internal LauncherMigrationPlan Analyze(LauncherStoredValue source, string localizedTitle)
    {
        var plan = new LauncherMigrationPlan { SourceHash = source.Hash, SourceNativeKind = source.NativeKind,
            NativePayloadEncoding = source.NativeKind == "MultiString" ? "JsonArrayOfUtf16LeBase64" : source.NativeKind is "String" or "ExpandString" ? "LogicalUtf16Text" : "JsonNativeValue" };
        plan.ContextHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("reader-v1\n" + localizedTitle + "\n" + assets.MigrationPolicyKey)));
        var reserved = new HashSet<Guid>();
        void Block(string code) { plan.Blockers.Add(code); plan.CanInitialize = false; }
        void Repair(string path, string code, JsonElement? original, string action) => plan.Repairs.Add(new(path, code, LauncherMigrationEncoding.Base64(original?.GetRawText() ?? "<absent>"), action));
        plan.MigrationId = LauncherMigrationIdentity.Create(source.Hash, "migration", reserved);
        if (source.Raw.Length > LauncherDocumentLimits.MaximumJsonBytes / 2) { Block("LegacyUtf16ByteBudget"); return plan; }
        if (!source.IsJsonString || source.NativeKind != "String") { Block("UnsupportedRegistryType"); return plan; }
        try { new UnicodeEncoding(false, false, true).GetByteCount(source.Raw); }
        catch (EncoderFallbackException) { Block("InvalidUtf16Source"); return plan; }
        try
        {
            using var json = JsonDocument.Parse(source.Raw, new() { MaxDepth = LauncherDocumentLimits.MaximumJsonDepth });
            var root = json.RootElement;
            ScanResources(root, plan);
            if (root.ValueKind != JsonValueKind.Object)
            {
                if (root.ValueKind == JsonValueKind.Array)
                {
                    plan.SourceStructure = "UnsupportedRootArray"; int index = 0;
                    foreach (var record in root.EnumerateArray())
                        plan.Records.Add(new(index, LauncherMigrationEncoding.Base64(record.GetRawText()), null,
                            LauncherMigrationIdentity.Create(source.Hash, "archive/" + (index++).ToString(System.Globalization.CultureInfo.InvariantCulture), reserved), "Archive", ["UnsupportedRootArray"]));
                    plan.EntryCount = plan.ArchivedCount = index;
                }
                Block("UnsupportedRootStructure"); return plan;
            }
            if (HasDuplicateProperties(root)) { Block("AmbiguousRootProperties"); return plan; }
            if (root.TryGetProperty("SchemaVersion", out _)) { Block("UnsupportedLegacyVersion"); return plan; }
            if (root.EnumerateObject().Any() && !root.EnumerateObject().Any(p => settings.Contains(p.Name))) { Block("UnrecognizedSettingsObject"); return plan; }
            plan.SourceStructure = root.TryGetProperty("Entries", out var entries) && entries.ValueKind == JsonValueKind.Array && entries.EnumerateArray().Any(e => e.ValueKind == JsonValueKind.Object && (e.TryGetProperty("CustomIcon", out _) || e.TryGetProperty("Favicon", out _) || e.TryGetProperty("FaviconFor", out _)))
                ? "LegacyFlatWithIcons" : "LegacyFlatOriginalOrDefaults";
            if (entries.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null or JsonValueKind.Array)) { Block("InvalidEntriesStructure"); return plan; }
            var originals = entries.ValueKind == JsonValueKind.Array ? entries.EnumerateArray().ToArray() : [];
            plan.EntryCount = originals.Length;
            if (entries.ValueKind != JsonValueKind.Array) Repair("$.Entries", "MissingOrNullEntries", entries.ValueKind == JsonValueKind.Undefined ? null : entries, "Known legacy empty-list default");
            // Reserve every valid original ID, even in a subsequently archived entry.
            reserved.Clear();
            foreach (var original in originals)
                if (original.ValueKind == JsonValueKind.Object && original.TryGetProperty("Id", out var id) && id.ValueKind == JsonValueKind.String && id.TryGetGuid(out var guid) && guid != Guid.Empty) reserved.Add(guid);
            // Regenerate infrastructure IDs against all source IDs (source alone determines the result).
            plan.MigrationId = LauncherMigrationIdentity.Create(source.Hash, "migration", reserved);
            var widget = new LauncherWidgetSettings { Id = LauncherMigrationIdentity.Create(source.Hash, "widget", reserved), Name = localizedTitle };
            bool Bool(JsonElement obj, string key, bool fallback, string path)
            {
                if (!obj.TryGetProperty(key, out var value)) return fallback;
                if (value.ValueKind is JsonValueKind.True or JsonValueKind.False) return value.GetBoolean();
                Repair(path + "." + key, "InvalidBoolean", value, "Use documented legacy default"); return fallback;
            }
            double Number(JsonElement obj, string key, double fallback, double min, double max, string path)
            {
                if (!obj.TryGetProperty(key, out var value)) return fallback;
                if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out double n) && double.IsFinite(n) && n >= min && n <= max) return n;
                Repair(path + "." + key, "InvalidNumericSetting", value, "Use documented fallback; raw preserved"); return fallback;
            }
            widget.Enabled = Bool(root, "Enabled", false, "$"); widget.Locked = Bool(root, "Locked", false, "$");
            widget.Presentation.ShowNames = Bool(root, "ShowNames", true, "$");
            widget.Presentation.LegacyLayout = true; widget.Presentation.IconSize = 32;
            if (root.TryGetProperty("Columns", out var columns))
            {
                if (columns.ValueKind == JsonValueKind.Number && columns.TryGetInt32(out int n))
                { widget.Presentation.Columns = Math.Clamp(n, 2, 6); if (n != widget.Presentation.Columns) Repair("$.Columns", "LegacyColumnClamp", columns, "Use previous 2..6 runtime range"); }
                else Repair("$.Columns", "InvalidColumns", columns, "Use legacy default 4");
            }
            if (root.TryGetProperty("MaximumHeight", out var maxHeight))
            {
                if (maxHeight.ValueKind == JsonValueKind.Number && maxHeight.TryGetInt32(out int n))
                { widget.Presentation.MaximumHeight = Math.Clamp(n, 300, 1400); if (n != widget.Presentation.MaximumHeight) Repair("$.MaximumHeight", "LegacyHeightClamp", maxHeight, "Use previous 300..1400 runtime range"); }
                else Repair("$.MaximumHeight", "InvalidMaximumHeight", maxHeight, "Use legacy default 500");
            }
            if (root.TryGetProperty("Style", out var style))
            {
                if (style.ValueKind == JsonValueKind.Number && style.TryGetInt32(out int n) && Enum.IsDefined((SystemWidgetStyle)n)) widget.Presentation.Style = (SystemWidgetStyle)n;
                else if (style.ValueKind == JsonValueKind.String && Enum.TryParse<SystemWidgetStyle>(style.GetString(), out var parsed) && Enum.IsDefined(parsed)) widget.Presentation.Style = parsed;
                else Repair("$.Style", "InvalidStyle", style, "Use legacy Glow default");
            }
            if (root.TryGetProperty("Location", out var location))
            {
                if (location.ValueKind == JsonValueKind.Object && !HasDuplicateProperties(location))
                {
                    widget.Geometry.X = Number(location, "X", 700, -LauncherDocumentLimits.MaximumCoordinate, LauncherDocumentLimits.MaximumCoordinate, "$.Location");
                    widget.Geometry.Y = Number(location, "Y", 500, -LauncherDocumentLimits.MaximumCoordinate, LauncherDocumentLimits.MaximumCoordinate, "$.Location");
                }
                else Repair("$.Location", "InvalidLocation", location, "Use legacy (700,500)");
            }
            var locationExtra = location.ValueKind == JsonValueKind.Object && !HasDuplicateProperties(location)
                ? location.EnumerateObject().Where(p => p.Name is not ("X" or "Y" or "IsEmpty")).ToDictionary(p => p.Name, p => p.Value.Clone()) : [];
            var rootExtra = root.EnumerateObject().Where(p => !settings.Contains(p.Name)).ToDictionary(p => p.Name, p => p.Value.Clone());
            if (locationExtra.Count > 0) { rootExtra["LocationUnmapped"] = JsonSerializer.SerializeToElement(locationExtra); plan.Uncertainties.Add("UnknownLocationPropertiesPreserved"); }
            if (rootExtra.Count > 0) { widget.AdditionalData = new() { ["LegacyProperties"] = JsonSerializer.SerializeToElement(rootExtra) }; plan.Uncertainties.Add("UnmappedSettingsPreservedIncludingTransparency"); }
            var preserved = new HashSet<Guid>();
            for (int i = 0; i < originals.Length; i++)
            {
                var original = originals[i]; string path = "$.Entries[" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "]";
                var reasons = new List<string>(); Guid assigned;
                string? oldId = original.ValueKind == JsonValueKind.Object && original.TryGetProperty("Id", out var identity) ? identity.GetRawText() : null;
                if (oldId != null && original.GetProperty("Id").ValueKind == JsonValueKind.String && Guid.TryParse(original.GetProperty("Id").GetString(), out var validId) && validId != Guid.Empty && preserved.Add(validId)) assigned = validId;
                else { assigned = LauncherMigrationIdentity.Create(source.Hash, "entry/" + i.ToString(System.Globalization.CultureInfo.InvariantCulture), reserved); reasons.Add("IdentityRepaired"); Repair(path + ".Id", "IdentityRepaired", oldId == null ? null : original.GetProperty("Id"), "Deterministic source-hash/index GUID"); }
                SingleLauncherItem? item = null;
                try
                {
                    if (original.ValueKind != JsonValueKind.Object || ContainsDuplicates(original)) throw new InvalidDataException("UninterpretableRecord");
                    if (original.TryGetProperty("Kind", out _)) throw new InvalidDataException("UnknownRecordKind");
                    string? Text(string name, bool optional = true)
                    {
                        if (!original.TryGetProperty(name, out var v) || v.ValueKind == JsonValueKind.Null) return optional ? null : throw new InvalidDataException("Missing" + name);
                        if (v.ValueKind != JsonValueKind.String) throw new InvalidDataException("Invalid" + name);
                        return v.GetString();
                    }
                    string target = Text("Target", false)!;
                    if (string.IsNullOrWhiteSpace(target)) throw new InvalidDataException("MissingTarget");
                    string classified = target.Trim().Trim('"');
                    if (Uri.TryCreate(classified, UriKind.Absolute, out var uri) && !uri.IsFile && !LauncherTargets.IsWebsite(classified)) throw new InvalidDataException("UnsupportedTargetScheme");
                    if (!LauncherTargets.IsWebsite(classified) && !Path.IsPathFullyQualified(classified) && !(Path.GetFileName(classified) == classified && classified.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) && !(classified.StartsWith('%') && classified.IndexOf('%', 1) > 1))
                        throw new InvalidDataException("UnresolvableLegacyTarget");
                    var kind = LauncherTargets.IsWebsite(classified) ? LauncherLaunchTargetKind.Website : classified.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) ? LauncherLaunchTargetKind.ShellShortcut : classified.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? LauncherLaunchTargetKind.Program : LauncherLaunchTargetKind.File;
                    string? name = Text("Name");
                    if (string.IsNullOrWhiteSpace(name)) { name = target; reasons.Add("NameDerivedFromTarget"); Repair(path + ".Name", "NameDerivedFromTarget", original.TryGetProperty("Name", out var value) ? value : null, "Use exact existing target as readable name"); }
                    string arguments = Text("Arguments") ?? ""; string? working = Text("WorkingDirectory");
                    if (working != null) plan.Uncertainties.Add(path + ":WorkingDirectoryExtensionMapped");
                    if (kind == LauncherLaunchTargetKind.File) plan.Uncertainties.Add(path + ":ShellFileOrFolderTargetNotProbed");
                    if (kind != LauncherLaunchTargetKind.Program && (arguments.Length > 0 || working != null))
                    { arguments = ""; working = null; reasons.Add("IgnoredLegacyShellOverridesArchived"); Repair(path, "IgnoredLegacyShellOverridesArchived", original, "Preserve previous shell/.lnk semantics without ineffective overrides"); }
                    bool managed = false;
                    if (original.TryGetProperty("ManagedShortcut", out var flag))
                    {
                        if (flag.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) throw new InvalidDataException("InvalidManagedShortcut");
                        managed = flag.GetBoolean();
                    }
                    if (managed && (kind != LauncherLaunchTargetKind.ShellShortcut || !assets.Owns(target, LauncherResourceKind.ManagedShortcut)))
                    { managed = false; reasons.Add("NoncanonicalOwnershipRetainedAsReference"); Repair(path + ".ManagedShortcut", "NoncanonicalOwnershipRetainedAsReference", flag, "Preserve exact shell target and protected asset archive; no cleanup ownership"); }
                    item = new() { Id = assigned, Name = name, CustomIcon = Text("CustomIcon"), LaunchTarget = new() { Kind = kind, Target = target, Arguments = arguments, WorkingDirectory = working, ManagedShortcut = managed, Favicon = Text("Favicon"), FaviconFor = Text("FaviconFor") } };
                    var extra = original.EnumerateObject().Where(p => !entryFields.Contains(p.Name)).ToDictionary(p => p.Name, p => p.Value.Clone());
                    if (extra.Count > 0) { item.AdditionalData = new() { ["LegacyProperties"] = JsonSerializer.SerializeToElement(extra) }; plan.Uncertainties.Add(path + ":UnknownFieldsMayReferenceResources"); }
                    var one = new LauncherDocument { Widgets = [new() { Id = widget.Id, Name = widget.Name, Root = new() { Items = [item] } }] };
                    if (LauncherDocumentValidation.Validate(one).Count != 0) throw new InvalidDataException("InvalidV2EntryValues");
                }
                catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or ArgumentException or JsonException)
                { item = null; reasons.Add(ex is InvalidDataException ? ex.Message : "UndecodableRecordValue"); }
                string disposition = item == null ? "Archive" : "Imported";
                if (item != null) { widget.Root.Items.Add(item); plan.ImportedCount++; if (reasons.Count > 0) plan.RepairedCount++; } else plan.ArchivedCount++;
                plan.Records.Add(new(i, LauncherMigrationEncoding.Base64(original.GetRawText()), oldId, assigned, disposition, reasons));
            }
            int cw = widget.Presentation.ShowNames ? 99 : 76, ch = widget.Presentation.ShowNames ? 78 : 50;
            widget.Geometry.Width = Number(root, "Width", widget.Presentation.Columns * cw + 44, 1, LauncherDocumentLimits.MaximumDimension, "$");
            widget.Geometry.Height = Number(root, "Height", Math.Min(widget.Presentation.MaximumHeight, Math.Max(120, 79 + Math.Ceiling((widget.Root.Items.Count + 1d) / widget.Presentation.Columns) * ch)), 1, LauncherDocumentLimits.MaximumDimension, "$");
            plan.Uncertainties.Add("LegacyHeightIsContentDerivedAndScreenClampedAtRuntime");
            var candidate = new LauncherDocument { Widgets = [widget], Migration = new() { MigrationId = plan.MigrationId, SourceHash = source.Hash, PlanReference = plan.MigrationId.ToString("N") + "/plan.json", Status = "LegacyMigrationPrepared" } };
            plan.Validation = LauncherDocumentValidation.Validate(candidate).ToList();
            plan.CandidateValidationStatus = plan.Validation.Count == 0 ? "ModelValid" : "ModelInvalid";
            if (originals.Length > 0 && plan.ImportedCount == 0) Block("NoRenderableEntries");
            if (plan.Validation.Count != 0) Block("CandidateValidationFailed");
            if (plan.Blockers.Count == 0) { plan.CandidateJson = LauncherDocumentJson.Write(candidate); plan.CandidateValidationStatus = "SerializedRoundtripValid"; plan.CanInitialize = true; }
        }
        catch (LauncherDocumentException ex)
        { plan.CandidateJson = null; plan.Validation.AddRange(ex.Issues); plan.CandidateValidationStatus = "SerializationBlocked"; Block("CandidateSerializationFailed"); }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentException)
        { plan.CandidateJson = null; Block("SourceOrCandidateNotSafelyInterpretable"); }
        return plan;
    }
    private void ScanResources(JsonElement root, LauncherMigrationPlan plan)
    {
        var stack = new Stack<(JsonElement Node, string Path)>(); stack.Push((root, "$")); int count = 0;
        while (stack.TryPop(out var frame))
        {
            if (++count > LauncherDocumentLimits.MaximumObjects) throw new JsonException("Legacy node budget.");
            if (frame.Node.ValueKind == JsonValueKind.Object)
                foreach (var property in frame.Node.EnumerateObject())
                {
                    var value = property.Value; string path = frame.Path + "." + property.Name;
                    if (value.ValueKind == JsonValueKind.String)
                    {
                        string? text;
                        try { text = value.GetString(); } catch (InvalidOperationException) { text = null; plan.Uncertainties.Add(path + ":UndecodableResourceValue"); }
                        LauncherResourceKind? kind = property.Name switch { "CustomIcon" => LauncherResourceKind.CustomIcon, "Favicon" => LauncherResourceKind.Favicon, "Target" when text?.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) == true || (frame.Node.TryGetProperty("ManagedShortcut", out var m) && m.ValueKind == JsonValueKind.True) => LauncherResourceKind.ManagedShortcut, _ => null };
                        if (kind != null && !string.IsNullOrWhiteSpace(text)) plan.Resources.Add(new(path, kind.Value, text, assets.Owns(text, kind.Value) ? "CurrentManaged" : assets.AllowsLegacy(text, kind.Value) ? "HistoricalManaged" : "ExternalOrUncertain"));
                    }
                    stack.Push((value, path));
                }
            else if (frame.Node.ValueKind == JsonValueKind.Array)
            { int index = 0; foreach (var child in frame.Node.EnumerateArray()) stack.Push((child, frame.Path + "[" + (index++).ToString(System.Globalization.CultureInfo.InvariantCulture) + "]")); }
        }
    }
    private static bool HasDuplicateProperties(JsonElement element) => element.ValueKind == JsonValueKind.Object && element.EnumerateObject().Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != element.EnumerateObject().Count();
    private static bool ContainsDuplicates(JsonElement root)
    {
        var stack = new Stack<JsonElement>(); stack.Push(root);
        while (stack.TryPop(out var value))
        {
            if (HasDuplicateProperties(value)) return true;
            if (value.ValueKind == JsonValueKind.Object) foreach (var p in value.EnumerateObject()) stack.Push(p.Value);
            else if (value.ValueKind == JsonValueKind.Array) foreach (var child in value.EnumerateArray()) stack.Push(child);
        }
        return false;
    }
}
