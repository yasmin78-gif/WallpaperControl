extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Text.Json;
using System.Text.Json.Nodes;

internal static class LauncherDocumentTests
{
    private static App.SingleLauncherItem Single(string name = "Starter") => new()
    {
        Id = Guid.NewGuid(), Name = name,
        LaunchTarget = new() { Kind = App.LauncherLaunchTargetKind.Program, Target = @"C:\missing\app.exe", Arguments = "--profile test", WorkingDirectory = @"C:\missing" }
    };
    private static App.LauncherWidgetSettings Widget() => new() { Id = Guid.NewGuid(), Name = "Werkzeuge \u65e5\u672c\u8a9e" };
    private static App.LauncherDocument Fixture()
    {
        var widget = Widget(); widget.Enabled = true; widget.Locked = true;
        widget.Geometry = new() { X = -1920.5, Y = -30, Width = 651.25, Height = 455.5 };
        widget.Presentation = new() { Style = App.SystemWidgetStyle.Clean, ShowNames = false, ShowTitle = false, IconSize = 48.5, LegacyLayout = false, Columns = 7, MaximumHeight = 950.5 };
        var folder = new App.FolderLauncherItem
        {
            Id = Guid.NewGuid(), Name = "Ordner", CustomIcon = "folder.png",
            OriginPresentation = new() { Style = App.SystemWidgetStyle.Minimal, IconSize = 16 },
            OriginGeometry = new() { X = -50, Y = 4, Width = 200, Height = 900 }
        };
        folder.Content.Items.Add(Single());
        folder.Content.Items.Add(new App.FolderLauncherItem { Id = Guid.NewGuid(), Name = "Leer" });
        var multi = new App.MultiLauncherItem { Id = Guid.NewGuid(), Name = "Arbeitsplatz", CustomIcon = "multi.png", ErrorPolicy = App.LauncherErrorPolicy.Abort };
        foreach (var kind in Enum.GetValues<App.LauncherLaunchTargetKind>())
            multi.Jobs.Add(new()
            {
                Id = Guid.NewGuid(), Name = kind.ToString(), DelayAfterMs = 321, SkipIfRunning = true,
                LaunchTarget = new()
                {
                    Kind = kind,
                    Target = kind == App.LauncherLaunchTargetKind.Website ? "https://example.invalid/?a=1&b=2" : @"C:\missing\" + kind,
                    Arguments = kind == App.LauncherLaunchTargetKind.Program ? "--quoted \"test\"" : "",
                    WorkingDirectory = kind == App.LauncherLaunchTargetKind.Program ? @"C:\work" : null,
                    ManagedShortcut = kind == App.LauncherLaunchTargetKind.ShellShortcut,
                    CustomIcon = "job-" + kind + ".png", Favicon = "cached-" + kind + ".png", FaviconFor = "https://old.invalid/"
                }
            });
        folder.Content.Items.Add(multi); widget.Root.Items.Add(folder); widget.Root.Items.Add(Single("Root"));
        return new()
        {
            Revision = 42, Widgets = [widget, Widget()],
            Migration = new() { MigrationId = Guid.NewGuid(), SourceHash = "hash", PlanReference = "plan.json", Status = "complete" }
        };
    }
    private static HashSet<Guid> Ids(App.LauncherWidgetSettings widget)
    {
        var ids = new HashSet<Guid> { widget.Id }; var stack = new Stack<App.LauncherContainer>(); stack.Push(widget.Root);
        while (stack.TryPop(out var container)) foreach (var item in container.Items)
        {
            ids.Add(item.Id);
            if (item is App.FolderLauncherItem folder) stack.Push(folder.Content);
            if (item is App.MultiLauncherItem multi) foreach (var job in multi.Jobs) ids.Add(job.Id);
        }
        return ids;
    }
    internal static void Run(Action<bool, string> check)
    {
        var fixture = Fixture();
        string json = App.LauncherDocumentJson.Write(fixture);
        var read = App.LauncherDocumentJson.Read(json);
        check(read.CanEdit && App.LauncherDocumentJson.Write(read.Document!) == json, "V2 full roundtrip preserves all types, values, order and IDs");
        check(json.Contains("\"Kind\":\"single\"") && json.Contains("\"Kind\":\"folder\"") && json.Contains("\"Kind\":\"multi\"") && !json.Contains("$type"), "V2 uses explicit discriminators without CLR types");
        check(App.LauncherDocumentJson.Read(App.LauncherDocumentJson.Write(new())).Document!.Widgets.Count == 0, "Empty V2 document roundtrips");
        check(read.Document!.Widgets.Count == 2 && read.Document.Widgets[1].Root.Items.Count == 0, "Independent widgets and empty root roundtrip");
        var copy = App.LauncherDocumentJson.DeepCopy(fixture);
        var copyFolder = (App.FolderLauncherItem)copy.Widgets[0].Root.Items[0];
        var originalFolder = (App.FolderLauncherItem)fixture.Widgets[0].Root.Items[0];
        ((App.SingleLauncherItem)copyFolder.Content.Items[0]).LaunchTarget.Arguments = "changed";
        copy.Widgets[0].Geometry.X = 99; copyFolder.OriginPresentation!.IconSize = 100;
        check(App.LauncherDocumentJson.Write(fixture) == json && !ReferenceEquals(copyFolder.Content, originalFolder.Content), "Deep copy isolates nested containers, targets, geometry and origin metadata");
        check(Ids(copy.Widgets[0]).SetEquals(Ids(fixture.Widgets[0])), "Deep copy retains stable identities");
        var duplicate = App.LauncherDocumentJson.Duplicate(fixture.Widgets[0]);
        check(!Ids(duplicate).Overlaps(Ids(fixture.Widgets[0])) && Ids(duplicate).Count == Ids(fixture.Widgets[0]).Count, "Duplicate renews every widget, item and job identity");
        check(App.LauncherDocumentValidation.Validate(new() { Widgets = [fixture.Widgets[0], duplicate] }).Count == 0, "Original and duplicate form valid independent document");
        check(duplicate.Name == fixture.Widgets[0].Name && duplicate.Geometry.X == fixture.Widgets[0].Geometry.X && duplicate.Root.Items.Select(i => i.Name).SequenceEqual(fixture.Widgets[0].Root.Items.Select(i => i.Name)), "Duplicate retains names, geometry and order");
        ((App.FolderLauncherItem)duplicate.Root.Items[0]).Content.Items.Clear();
        check(originalFolder.Content.Items.Count == 3, "Editing duplicate does not mutate source");
        var large = new App.LauncherDocument { Widgets = [Widget()] };
        large.Widgets[0].Root.Items = Enumerable.Range(0, 150).Select(i => (App.LauncherItem)Single(i.ToString())).ToList();
        check(App.LauncherDocumentJson.Read(App.LauncherDocumentJson.Write(large)).Document!.Widgets[0].Root.Items.Count == 150, "V2 preserves more than 100 entries without truncation");
        large.Widgets = Enumerable.Range(0, 150).Select(_ => Widget()).ToList();
        check(App.LauncherDocumentJson.Read(App.LauncherDocumentJson.Write(large)).Document!.Widgets.Count == 150, "No artificial widget count limit");
        var multiOriginal = (App.MultiLauncherItem)originalFolder.Content.Items[2];
        var savedJobTarget = multiOriginal.Jobs[0].LaunchTarget.Target;
        originalFolder.Content.Items.RemoveAt(0);
        check(multiOriginal.Jobs[0].LaunchTarget.Target == savedJobTarget, "Deleting single leaves self-contained multistart job unchanged");
        var refs = App.LauncherDocumentResources.Collect(fixture);
        check(refs.Count == 13 && refs.Count(r => r.Kind == App.LauncherResourceKind.ManagedShortcut) == 1, "All folder, multi, job, favicon and managed shortcut resources collected");
        check(refs.Any(r => r.OwnerId == multiOriginal.Id && r.Path == "multi.png") && refs.Any(r => r.OwnerId == originalFolder.Id && r.Path == "folder.png"), "Resource ownership identifies folder and multi icons");
        check(refs.Where(r => r.Kind == App.LauncherResourceKind.Favicon).Count() == 5, "Stale favicons remain referenced until an explicit future operation removes them");
        var singleResources = Single(); singleResources.CustomIcon = "item.png"; singleResources.LaunchTarget.CustomIcon = "target.png";
        singleResources.LaunchTarget.Favicon = "cached.png";
        check(App.LauncherDocumentResources.Collect(new() { Widgets = [new() { Id = Guid.NewGuid(), Name = "R", Root = new() { Items = [singleResources] } }] }).Count == 3, "Single item and target icon references both retained");

        void Invalid(Action<App.LauncherDocument> mutate, string code, string label)
        {
            var value = Fixture(); mutate(value);
            check(App.LauncherDocumentValidation.Validate(value).Any(i => i.Code == code), label);
            bool rejected = false; try { App.LauncherDocumentJson.Write(value); } catch (App.LauncherDocumentException ex) { rejected = ex.Issues.Any(i => i.Code == code); }
            check(rejected, label + " blocks serialization");
        }
        Invalid(d => d.Widgets[0].Id = Guid.Empty, "EmptyId", "Empty identity rejected");
        Invalid(d => d.Widgets[1].Id = d.Widgets[0].Id, "DuplicateId", "Duplicate widget identity rejected");
        Invalid(d => ((App.MultiLauncherItem)((App.FolderLauncherItem)d.Widgets[0].Root.Items[0]).Content.Items[2]).Jobs[0].Id = d.Widgets[0].Id, "DuplicateId", "Job IDs share global namespace");
        Invalid(d => d.Widgets[0].Root.Items.Add(d.Widgets[0].Root.Items[0]), "SharedObject", "Repeated child object rejected");
        Invalid(d => ((App.FolderLauncherItem)d.Widgets[0].Root.Items[0]).Content = d.Widgets[0].Root, "Cycle", "Container cycle rejected without recursion");
        Invalid(d => d.Widgets[1].Root = d.Widgets[0].Root, "SharedObject", "Two parents cannot share root container");
        Invalid(d => d.Widgets[1].Root.Items = d.Widgets[0].Root.Items, "SharedObject", "Two containers cannot share child list");
        Invalid(d => d.Widgets[0].Root.Items = null!, "RequiredObject", "Null item list rejected");
        Invalid(d => d.Widgets[0].Root.Items.Add(null!), "RequiredObject", "Null list element rejected");
        Invalid(d => d.Widgets[0].Name = " ", "RequiredValue", "Required names validated");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget.Kind = (App.LauncherLaunchTargetKind)999, "InvalidTargetKind", "Invalid target enum rejected");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget.Target = "", "RequiredValue", "Empty target rejected");
        Invalid(d => d.Widgets[0].Geometry.X = double.NaN, "InvalidCoordinate", "NaN coordinate rejected");
        Invalid(d => d.Widgets[0].Geometry.Width = double.PositiveInfinity, "InvalidDimension", "Infinite size rejected");
        Invalid(d => d.Widgets[0].Geometry.Height = 0, "InvalidDimension", "Zero size rejected");
        Invalid(d => d.Widgets[0].Presentation.IconSize = -1, "InvalidDimension", "Negative icon size rejected");
        Invalid(d => d.Widgets[0].Presentation.Columns = int.MaxValue, "InvalidColumns", "Column overflow budget rejected");
        Invalid(d => d.Revision = long.MaxValue, "InvalidRevision", "Revision increment overflow rejected");
        Invalid(d => d.Revision = -1, "InvalidRevision", "Negative revision rejected");
        Invalid(d => d.SchemaVersion = 999, "UnsupportedSchemaVersion", "In-memory unsupported version rejected");
        Invalid(d => ((App.MultiLauncherItem)((App.FolderLauncherItem)d.Widgets[0].Root.Items[0]).Content.Items[2]).Jobs[0].DelayAfterMs = -1, "InvalidDelay", "Negative or infinite-sentinel delay rejected");
        Invalid(d => ((App.MultiLauncherItem)((App.FolderLauncherItem)d.Widgets[0].Root.Items[0]).Content.Items[2]).ErrorPolicy = (App.LauncherErrorPolicy)999, "InvalidErrorPolicy", "Invalid error policy rejected");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget.ManagedShortcut = true, "InvalidManagedShortcut", "Managed flag requires shortcut target");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget.Kind = App.LauncherLaunchTargetKind.Folder, "UnsupportedStartOptions", "Nonprogram cannot override shell start options");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget.WorkingDirectory = " ", "InvalidWorkingDirectory", "Blank working directory rejected");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget = ((App.SingleLauncherItem)((App.FolderLauncherItem)d.Widgets[0].Root.Items[0]).Content.Items[0]).LaunchTarget, "SharedObject", "Targets must be independent value objects");
        Invalid(d => d.AdditionalData = new() { ["Future"] = default }, "InvalidExtensionData", "Undefined raw extension rejected");
        Invalid(d => ((App.SingleLauncherItem)d.Widgets[0].Root.Items[1]).LaunchTarget = new() { Kind = App.LauncherLaunchTargetKind.Website, Target = "ftp://example.invalid/" }, "InvalidWebsite", "Unsupported website protocol rejected");
        check(App.LauncherDocumentValidation.Validate(Fixture()).Count == 0, "Missing target files are preserved without filesystem access");

        void Rejected(string raw, string code, string label)
        {
            var result = App.LauncherDocumentJson.Read(raw);
            check(!result.CanEdit && result.OriginalJson == raw && result.Issues.Any(i => i.Code == code), label + " retains exact original and reports " + code);
        }
        Rejected("{", "InvalidJson", "Damaged JSON");
        Rejected("null", "InvalidDocument", "Null document");
        Rejected("{}", "UnsupportedSchemaVersion", "Missing schema version");
        Rejected("{\"SchemaVersion\":99,\"Future\":[1,2]}", "UnsupportedSchemaVersion", "Unknown schema");
        Rejected("{\"SchemaVersion\":\"2\"}", "UnsupportedSchemaVersion", "Wrong schema type");
        Rejected("{\"SchemaVersion\":2}", "InvalidJson", "Missing required revision/widgets");
        Rejected("{\"SchemaVersion\":2,\"SchemaVersion\":2}", "DuplicateJsonProperty", "Ambiguous duplicate properties");
        var delayBoundary = Fixture();
        ((App.MultiLauncherItem)((App.FolderLauncherItem)delayBoundary.Widgets[0].Root.Items[0]).Content.Items[2]).Jobs[0].DelayAfterMs = App.LauncherDocumentLimits.MaximumDelayMs;
        check(App.LauncherDocumentJson.Read(App.LauncherDocumentJson.Write(delayBoundary)).CanEdit, "Maximum finite Int32 delay roundtrips without artificial time cap");
        var node = JsonNode.Parse(json)!;
        node["Widgets"]![0]!["Root"]!["Items"]![0]!["Kind"] = "future";
        var unknown = App.LauncherDocumentJson.Read(node.ToJsonString());
        check(!unknown.CanEdit && unknown.Document!.Widgets[0].Root.Items[0] is App.UnknownLauncherItem u && u.Raw.GetProperty("Kind").GetString() == "future" && unknown.OriginalJson == node.ToJsonString(), "Unknown element raw subtree and entire original preserved read-only");
        bool unknownBlocked = false; try { App.LauncherDocumentJson.Write(unknown.Document!); } catch (App.LauncherDocumentException) { unknownBlocked = true; }
        check(unknownBlocked, "Unknown node cannot silently be rewritten");
        node = JsonNode.Parse(json)!;
        node["Widgets"]![0]!["Root"]!["Items"]![1]!["LaunchTarget"]!["Kind"] = "FutureTarget";
        Rejected(node.ToJsonString(), "InvalidJson", "Unknown target type");
        node = JsonNode.Parse(json)!;
        node["Widgets"]![0]!["Root"]!["Items"]![0]!["Content"]!["Items"]![2]!["Jobs"]![0]!["DelayAfterMs"] = 2147483648L;
        Rejected(node.ToJsonString(), "InvalidJson", "Delay integer overflow");
        node = JsonNode.Parse(json)!; node["Widgets"]![0]!["Geometry"]!["X"] = 1e100;
        Rejected(node.ToJsonString(), "InvalidCoordinate", "Excessive numeric geometry");
        node = JsonNode.Parse(json)!; node["Revision"] = JsonValue.Create(18446744073709551615UL);
        Rejected(node.ToJsonString(), "InvalidJson", "Integer overflow");
        node = JsonNode.Parse(json)!;
        node["Future"] = JsonNode.Parse("{\"nested\":[1,{\"x\":true}],\"null\":null}");
        node["Widgets"]![0]!["FutureWidget"] = "preserve";
        node["Widgets"]![0]!["Root"]!["Items"]![0]!["FutureItem"] = 123;
        var extensions = App.LauncherDocumentJson.Read(node.ToJsonString());
        var extendedCopy = App.LauncherDocumentJson.DeepCopy(extensions.Document!);
        var extendedJson = JsonNode.Parse(App.LauncherDocumentJson.Write(extendedCopy))!;
        check(extensions.CanEdit && JsonNode.DeepEquals(node["Future"], extendedJson["Future"]) && extendedJson["Widgets"]![0]!["FutureWidget"]!.GetValue<string>() == "preserve", "Unknown fields roundtrip at document and widget levels");
        check(extendedJson["Widgets"]![0]!["Root"]!["Items"]![0]!["FutureItem"]!.GetValue<int>() == 123, "Unknown known-element fields preserved through converter");
        extendedCopy.AdditionalData!["Future"] = JsonSerializer.SerializeToElement("changed");
        check(extensions.Document!.AdditionalData!["Future"].ValueKind == JsonValueKind.Object, "Deep copy isolates extension dictionaries");

        string emptyJson = App.LauncherDocumentJson.Write(new());
        string atByteLimit = emptyJson + new string(' ', App.LauncherDocumentLimits.MaximumJsonBytes - System.Text.Encoding.UTF8.GetByteCount(emptyJson));
        check(App.LauncherDocumentJson.Read(atByteLimit).CanEdit, "Exact JSON byte boundary is accepted");
        var unicodeBudget = "{\"SchemaVersion\":2,\"Revision\":0,\"Widgets\":[],\"Extra\":\"" + new string('\u00e4', App.LauncherDocumentLimits.MaximumJsonBytes / 2) + "\"}";
        Rejected(unicodeBudget, "JsonByteBudget", "UTF8 byte limit counts multibyte text");
        bool writeBudget = false;
        var excessiveText = new App.LauncherDocument { Widgets = [Widget()] };
        excessiveText.Widgets[0].Name = new string('x', App.LauncherDocumentLimits.MaximumJsonBytes + 1);
        try { App.LauncherDocumentJson.Write(excessiveText); } catch (App.LauncherDocumentException ex) { writeBudget = ex.Issues.Any(i => i.Code == "JsonByteBudget"); }
        check(writeBudget, "Writer enforces the same byte budget as reader");
        var deep = new App.LauncherDocument { Widgets = [Widget()] }; var current = deep.Widgets[0].Root;
        for (int i = 1; i < App.LauncherDocumentLimits.MaximumContainerDepth; i++)
        {
            var next = new App.FolderLauncherItem { Id = Guid.NewGuid(), Name = "Level" }; current.Items.Add(next); current = next.Content;
        }
        check(App.LauncherDocumentJson.Read(App.LauncherDocumentJson.Write(deep)).CanEdit, "Container depth boundary roundtrips");
        current.Items.Add(new App.FolderLauncherItem { Id = Guid.NewGuid(), Name = "Too deep" });
        check(App.LauncherDocumentValidation.Validate(deep).Any(i => i.Code == "ContainerDepthBudget"), "Excessive folder depth explicitly rejected without truncation");
        Rejected(new string('[', 513) + "0" + new string(']', 513), "JsonDepthBudget", "Excessive JSON depth");
        Rejected(new string(' ', App.LauncherDocumentLimits.MaximumJsonBytes + 1), "JsonByteBudget", "Excessive JSON bytes");
        Rejected("{\"SchemaVersion\":2,\"Revision\":0,\"Widgets\":[],\"Extra\":[" + string.Join(',', Enumerable.Repeat("0", App.LauncherDocumentLimits.MaximumObjects)) + "]}", "JsonNodeBudget", "Excessive JSON nodes");
        var many = new App.LauncherDocument { Widgets = [Widget()] };
        many.Widgets[0].Root.Items = Enumerable.Repeat<App.LauncherItem>(Single(), App.LauncherDocumentLimits.MaximumObjects + 1).ToList();
        check(App.LauncherDocumentValidation.Validate(many).Any(i => i.Code == "ObjectBudget"), "In-memory list budget explicitly rejected");
    }
}
