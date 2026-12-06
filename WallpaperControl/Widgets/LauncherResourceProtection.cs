using System.Collections;
using System.Reflection;
namespace WallpaperControl;

internal sealed record LauncherResourceProof(bool CanConsiderCleanup, IReadOnlySet<string> RetainedPaths);
internal sealed class LauncherResourceProtection
{
    private readonly object sync = new();
    private readonly Dictionary<Guid, (HashSet<string> Paths, bool Unknown)> leases = [];
    internal IDisposable Hold(LauncherDocument? document, bool unknown = false)
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (document != null)
        {
            var copy = LauncherDocumentJson.DeepCopy(document);
            foreach (var resource in LauncherDocumentResources.Collect(copy)) paths.Add(resource.Path);
            // Extension fields may contain future resource semantics. Retain everything in doubt.
            var stack = new Stack<object>(); stack.Push(copy);
            while (stack.TryPop(out var value))
                if (value is LauncherData data)
                {
                    unknown |= data.AdditionalData?.Count > 0;
                    foreach (var property in data.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
                        if (property.Name != nameof(LauncherData.AdditionalData) && property.GetValue(data) is object child && (child is LauncherData || child is IList)) stack.Push(child);
                }
                else if (value is IList list) foreach (var child in list) if (child != null) stack.Push(child);
        }
        return HoldPaths(paths, unknown);
    }
    internal IDisposable HoldPaths(IEnumerable<string?> paths, bool unknown = false)
    {
        var frozen = paths.Where(p => !string.IsNullOrWhiteSpace(p)).Cast<string>().ToHashSet(StringComparer.OrdinalIgnoreCase);
        var id = Guid.NewGuid(); lock (sync) leases.Add(id, (frozen, unknown)); return new ResourceLease(this, id);
    }
    internal LauncherResourceProof Inspect()
    {
        lock (sync) return new(!leases.Values.Any(l => l.Unknown), leases.Values.SelectMany(l => l.Paths).ToHashSet(StringComparer.OrdinalIgnoreCase));
    }
    private sealed class ResourceLease(LauncherResourceProtection owner, Guid id) : IDisposable
    {
        public void Dispose() { lock (owner.sync) owner.leases.Remove(id); }
    }
}

internal static partial class LauncherOperations
{
    // Resolve only within the exclusive candidate supplied by LauncherRepository.Commit.
    internal static LauncherWidgetSettings? Widget(LauncherDocument candidate, Guid id) => candidate.Widgets.SingleOrDefault(w => w.Id == id);
    internal static LauncherItem? Item(LauncherDocument candidate, Guid widgetId, Guid itemId)
    {
        var widget = Widget(candidate, widgetId); if (widget == null) return null;
        var stack = new Stack<LauncherContainer>(); stack.Push(widget.Root);
        var seen = new HashSet<LauncherContainer>(ReferenceEqualityComparer.Instance);
        while (stack.TryPop(out var container))
        {
            if (!seen.Add(container)) return null;
            foreach (var item in container.Items)
            {
                if (item.Id == itemId) return item;
                if (item is FolderLauncherItem folder) stack.Push(folder.Content);
            }
        }
        return null;
    }
}
