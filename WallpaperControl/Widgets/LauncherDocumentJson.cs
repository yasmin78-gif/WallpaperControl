using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;

internal sealed record LauncherDocumentReadResult(string OriginalJson, LauncherDocument? Document,
    IReadOnlyList<LauncherValidationIssue> Issues)
{
    internal bool CanEdit => Document != null && Issues.Count == 0;
}
internal static class LauncherDocumentJson
{
    private static readonly JsonSerializerOptions options = new()
    {
        MaxDepth = LauncherDocumentLimits.MaximumJsonDepth,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };
    internal static LauncherDocumentReadResult Read(string json)
    {
        if (Encoding.UTF8.GetByteCount(json) > LauncherDocumentLimits.MaximumJsonBytes)
            return new(json, null, [new("JsonByteBudget", "$")]);
        try
        {
            var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json), new JsonReaderOptions { MaxDepth = int.MaxValue });
            while (reader.Read())
                if (reader.CurrentDepth >= LauncherDocumentLimits.MaximumJsonDepth)
                    return new(json, null, [new("JsonDepthBudget", "$")]);
            using var raw = JsonDocument.Parse(json, new() { MaxDepth = LauncherDocumentLimits.MaximumJsonDepth });
            if (raw.RootElement.ValueKind != JsonValueKind.Object)
                return new(json, null, [new("InvalidDocument", "$")]);
            var nodes = new Stack<JsonElement>(); nodes.Push(raw.RootElement);
            int count = 0;
            while (nodes.TryPop(out var node))
            {
                if (++count > LauncherDocumentLimits.MaximumObjects)
                    return new(json, null, [new("JsonNodeBudget", "$")]);
                if (node.ValueKind == JsonValueKind.Object)
                {
                    var names = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var property in node.EnumerateObject())
                    {
                        if (!names.Add(property.Name)) return new(json, null, [new("DuplicateJsonProperty", "$")]);
                        nodes.Push(property.Value);
                    }
                }
                else if (node.ValueKind == JsonValueKind.Array)
                    foreach (var child in node.EnumerateArray()) nodes.Push(child);
            }
            if (!raw.RootElement.TryGetProperty("SchemaVersion", out var version) || version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int number) || number != LauncherDocument.CurrentSchemaVersion)
                return new(json, null, [new("UnsupportedSchemaVersion", "$.SchemaVersion")]);
            var document = JsonSerializer.Deserialize<LauncherDocument>(json, options);
            return new(json, document, LauncherDocumentValidation.Validate(document));
        }
        catch (JsonException ex)
        { return new(json, null, [new("InvalidJson", ex.Path ?? "$")]); }
    }
    internal static string Write(LauncherDocument document)
    {
        LauncherDocumentValidation.RequireValid(document);
        string json;
        try { json = JsonSerializer.Serialize(document, options); }
        catch (JsonException) { throw new LauncherDocumentException([new("JsonDepthOrValueBudget", "$")]); }
        catch (ArgumentException) { throw new LauncherDocumentException([new("InvalidJsonValue", "$")]); }
        var checkedResult = Read(json);
        if (!checkedResult.CanEdit) throw new LauncherDocumentException(checkedResult.Issues);
        return json;
    }
    internal static string Fingerprint<T>(T value)=>JsonSerializer.Serialize(value,options);
    internal static LauncherDocument DeepCopy(LauncherDocument document) => Read(Write(document)).Document!;
    internal static LauncherWidgetSettings Duplicate(LauncherWidgetSettings widget)
    {
        var copy = DeepCopy(new() { Widgets = [widget] }).Widgets[0];
        var ids = new HashSet<Guid> { widget.Id };
        Guid NewId() { Guid value; do value = Guid.NewGuid(); while (!ids.Add(value)); return value; }
        var all = new List<LauncherItem>(); var pending = new Stack<LauncherContainer>(); pending.Push(copy.Root);
        while (pending.TryPop(out var container))
            foreach (var item in container.Items)
            {
                all.Add(item); ids.Add(item.Id);
                if (item is FolderLauncherItem folder) pending.Push(folder.Content);
                if (item is MultiLauncherItem multi) foreach (var job in multi.Jobs) ids.Add(job.Id);
            }
        copy.Id = NewId();
        foreach (var item in all)
        {
            item.Id = NewId();
            if (item is MultiLauncherItem multi) foreach (var job in multi.Jobs) job.Id = NewId();
        }
        return copy;
    }
}
internal sealed class LauncherItemJsonConverter : JsonConverter<LauncherItem>
{
    public override LauncherItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var raw = JsonDocument.ParseValue(ref reader);
        var node = raw.RootElement;
        if (node.ValueKind != JsonValueKind.Object) throw new JsonException();
        var kind = node.TryGetProperty("Kind", out var discriminator) && discriminator.ValueKind == JsonValueKind.String ? discriminator.GetString() : null;
        LauncherItem? item = kind switch
        {
            "single" => node.Deserialize<SingleLauncherItem>(options),
            "folder" => node.Deserialize<FolderLauncherItem>(options),
            "multi" => node.Deserialize<MultiLauncherItem>(options),
            _ => new UnknownLauncherItem { Raw = node.Clone() }
        };
        if (item is UnknownLauncherItem unknown)
        {
            if (node.TryGetProperty("Id", out var id) && id.ValueKind == JsonValueKind.String && id.TryGetGuid(out var guid)) unknown.Id = guid;
            if (node.TryGetProperty("Name", out var name) && name.ValueKind == JsonValueKind.String) unknown.Name = name.GetString()!;
        }
        else item?.AdditionalData?.Remove("Kind");
        return item;
    }
    public override void Write(Utf8JsonWriter writer, LauncherItem value, JsonSerializerOptions options)
    {
        string kind = value switch
        {
            SingleLauncherItem => "single", FolderLauncherItem => "folder", MultiLauncherItem => "multi",
            _ => throw new JsonException("Unknown element cannot be edited.")
        };
        var node = value switch
        {
            SingleLauncherItem single => JsonSerializer.SerializeToElement(single, options),
            FolderLauncherItem folder => JsonSerializer.SerializeToElement(folder, options),
            MultiLauncherItem multi => JsonSerializer.SerializeToElement(multi, options),
            _ => throw new JsonException()
        };
        writer.WriteStartObject(); writer.WriteString("Kind", kind);
        foreach (var property in node.EnumerateObject()) property.WriteTo(writer);
        writer.WriteEndObject();
    }
}
