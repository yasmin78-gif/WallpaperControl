namespace WallpaperControl;

internal sealed record LauncherValidationIssue(string Code, string Path);
internal sealed class LauncherDocumentException : Exception
{
    internal IReadOnlyList<LauncherValidationIssue> Issues { get; }
    internal LauncherDocumentException(IReadOnlyList<LauncherValidationIssue> issues)
        : base("Launcher document rejected: " + string.Join(", ", issues.Select(i => i.Code).Distinct())) => Issues = issues;
}
internal static class LauncherDocumentLimits
{
    // Input protection, not product capacities. Never truncate to these limits.
    internal const int MaximumJsonBytes = 16 * 1024 * 1024;
    internal const int MaximumObjects = 100_000;
    internal const int MaximumContainerDepth = 64;
    internal const int MaximumJsonDepth = 512;
    internal const int MaximumDelayMs = int.MaxValue;
    internal const double MaximumDimension = 1_000_000;
    internal const double MaximumCoordinate = 10_000_000;
}
internal static class LauncherDocumentValidation
{
    internal static IReadOnlyList<LauncherValidationIssue> Validate(LauncherDocument? document)
    {
        var issues = new List<LauncherValidationIssue>();
        var identities = new HashSet<Guid>();
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var active = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<(object? Value, string Path, int Depth, bool Exit)>();
        stack.Push((document, "$", 0, false));
        void Error(string code, string path) => issues.Add(new(code, path));
        void Id(Guid id, string path)
        {
            if (id == Guid.Empty) Error("EmptyId", path);
            else if (!identities.Add(id)) Error("DuplicateId", path);
        }
        void Required(string? text, string path) { if (string.IsNullOrWhiteSpace(text)) Error("RequiredValue", path); }
        void Child(object? value, string path, int depth) => stack.Push((value, path, depth, false));
        void Dimension(double value, string path)
        { if (!double.IsFinite(value) || value <= 0 || value > LauncherDocumentLimits.MaximumDimension) Error("InvalidDimension", path); }
        while (stack.TryPop(out var frame))
        {
            var (value, path, depth, exit) = frame;
            if (value == null) { Error("RequiredObject", path); continue; }
            if (exit) { active.Remove(value); continue; }
            if (active.Contains(value)) { Error("Cycle", path); continue; }
            if (!seen.Add(value)) { Error("SharedObject", path); continue; }
            if (seen.Count > LauncherDocumentLimits.MaximumObjects) { Error("ObjectBudget", path); break; }
            if (value is LauncherData data && data.AdditionalData != null)
                foreach (var extra in data.AdditionalData)
                    if (extra.Value.ValueKind == System.Text.Json.JsonValueKind.Undefined)
                        Error("InvalidExtensionData", path);
            active.Add(value);
            stack.Push((value, path, depth, true));
            switch (value)
            {
                case LauncherDocument doc:
                    if (doc.SchemaVersion != LauncherDocument.CurrentSchemaVersion) Error("UnsupportedSchemaVersion", path + ".SchemaVersion");
                    if (doc.Revision < 0 || doc.Revision == long.MaxValue) Error("InvalidRevision", path + ".Revision");
                    Child(doc.Widgets, path + ".Widgets", depth);
                    if (doc.Migration != null) Child(doc.Migration, path + ".Migration", depth);
                    break;
                case LauncherMigrationMetadata migration:
                    Id(migration.MigrationId, path + ".MigrationId");
                    Required(migration.SourceHash, path + ".SourceHash");
                    Required(migration.PlanReference, path + ".PlanReference");
                    Required(migration.Status, path + ".Status");
                    break;
                case LauncherWidgetSettings widget:
                    Id(widget.Id, path + ".Id"); Required(widget.Name, path + ".Name");
                    Child(widget.Presentation, path + ".Presentation", depth);
                    Child(widget.Geometry, path + ".Geometry", depth);
                    Child(widget.Root, path + ".Root", 1);
                    if(widget.Conversion!=null)Child(widget.Conversion,path+".Conversion",depth);
                    break;
                case LauncherPresentation presentation:
                    if (!Enum.IsDefined(presentation.Style)) Error("InvalidStyle", path + ".Style");
                    Dimension(presentation.IconSize, path + ".IconSize");
                    Dimension(presentation.MaximumHeight, path + ".MaximumHeight");
                    if (presentation.Columns <= 0 || presentation.Columns > LauncherDocumentLimits.MaximumDimension) Error("InvalidColumns", path + ".Columns");
                    break;
                case LauncherGeometry geometry:
                    Dimension(geometry.Width, path + ".Width"); Dimension(geometry.Height, path + ".Height");
                    if (!double.IsFinite(geometry.X) || Math.Abs(geometry.X) > LauncherDocumentLimits.MaximumCoordinate) Error("InvalidCoordinate", path + ".X");
                    if (!double.IsFinite(geometry.Y) || Math.Abs(geometry.Y) > LauncherDocumentLimits.MaximumCoordinate) Error("InvalidCoordinate", path + ".Y");
                    break;
                case LauncherContainer container:
                    if (depth > LauncherDocumentLimits.MaximumContainerDepth) { Error("ContainerDepthBudget", path); break; }
                    Child(container.Items, path + ".Items", depth);
                    break;
                case LauncherConversionMetadata metadata:
                    if(metadata.FormatVersion!=1)Error("UnsupportedConversionMetadata",path);
                    if(metadata.PreviousWidgetId==Guid.Empty)Error("InvalidConversionOrigin",path);
                    if(metadata.WidgetProperties!=null)Child(metadata.WidgetProperties,path+".WidgetProperties",depth);
                    if(metadata.FolderProperties!=null)Child(metadata.FolderProperties,path+".FolderProperties",depth);
                    break;
                case LauncherConversionProperties: break;
                case LauncherItem item:
                    Id(item.Id, path + ".Id"); Required(item.Name, path + ".Name");
                    switch (item)
                    {
                        case SingleLauncherItem single: Child(single.LaunchTarget, path + ".LaunchTarget", depth); break;
                        case FolderLauncherItem folder:
                            Child(folder.Content, path + ".Content", depth + 1);
                            if (folder.OriginPresentation != null) Child(folder.OriginPresentation, path + ".OriginPresentation", depth);
                            if (folder.OriginGeometry != null) Child(folder.OriginGeometry, path + ".OriginGeometry", depth);
                            if(folder.Conversion!=null)Child(folder.Conversion,path+".Conversion",depth);
                            break;
                        case MultiLauncherItem multi:
                            if (!Enum.IsDefined(multi.ErrorPolicy)) Error("InvalidErrorPolicy", path + ".ErrorPolicy");
                            Child(multi.Jobs, path + ".Jobs", depth); break;
                        default: Error("UnknownElementType", path); break;
                    }
                    break;
                case LauncherLaunchJob job:
                    Id(job.Id, path + ".Id");
                    if (job.DelayAfterMs < 0 || job.DelayAfterMs > LauncherDocumentLimits.MaximumDelayMs) Error("InvalidDelay", path + ".DelayAfterMs");
                    Child(job.LaunchTarget, path + ".LaunchTarget", depth);
                    break;
                case LauncherLaunchTarget target:
                    if (!Enum.IsDefined(target.Kind)) Error("InvalidTargetKind", path + ".Kind");
                    Required(target.Target, path + ".Target");
                    if (target.Arguments == null) Error("RequiredValue", path + ".Arguments");
                    if (target.Kind == LauncherLaunchTargetKind.Website && !LauncherTargets.IsWebsite(target.Target)) Error("InvalidWebsite", path + ".Target");
                    if (target.Kind != LauncherLaunchTargetKind.Program && (!string.IsNullOrEmpty(target.Arguments) || !string.IsNullOrEmpty(target.WorkingDirectory))) Error("UnsupportedStartOptions", path);
                    if (target.WorkingDirectory != null && string.IsNullOrWhiteSpace(target.WorkingDirectory)) Error("InvalidWorkingDirectory", path + ".WorkingDirectory");
                    if (target.ManagedShortcut && target.Kind != LauncherLaunchTargetKind.ShellShortcut) Error("InvalidManagedShortcut", path);
                    break;
                case System.Collections.IList list:
                    if (list.Count > LauncherDocumentLimits.MaximumObjects) { Error("ObjectBudget", path); break; }
                    for (int i = list.Count - 1; i >= 0; i--) Child(list[i], path + "[" + i + "]", depth);
                    break;
                default: Error("InvalidObjectType", path); break;
            }
        }
        return issues;
    }
    internal static void RequireValid(LauncherDocument document)
    {
        var issues = Validate(document);
        if (issues.Count != 0) throw new LauncherDocumentException(issues);
    }
}
