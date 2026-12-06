using System.Text.Json;

namespace WallpaperControl;

internal static class LauncherConversions
{
    internal static T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;
    private static LauncherConversionProperties? Properties(Dictionary<string,JsonElement>? values)
        =>values==null?null:new(){AdditionalData=values.ToDictionary(p=>p.Key,p=>p.Value.Clone())};
    private static bool FreshId(LauncherDocument document,Guid id)
    {
        if(id==Guid.Empty||document.Widgets.Any(w=>w.Id==id))return false;
        var stack=new Stack<LauncherContainer>(document.Widgets.Select(w=>w.Root));
        while(stack.TryPop(out var container))foreach(var item in container.Items)
        {if(item.Id==id||item is MultiLauncherItem multi&&multi.Jobs.Any(j=>j.Id==id))return false;if(item is FolderLauncherItem folder)stack.Push(folder.Content);}
        return true;
    }
    internal static LauncherOperationDecision FolderToWidget(LauncherDocument document,Guid sourceId,Guid folderId,string fingerprint,Guid newId,Point location)
    {
        var source=document.Widgets.FirstOrDefault(w=>w.Id==sourceId);
        if(source==null||!LauncherAggregateContext.CanPresentWidget(source))return LauncherOperationDecision.Reject("MissingOwner");
        var found=LauncherOperations.Locate(source,folderId);
        if(found?.Item is not FolderLauncherItem folder||LauncherOperations.Fingerprint(folder)!=fingerprint||!LauncherAppearance.ValidTitle(folder.Name)||!FreshId(document,newId))return LauncherOperationDecision.Reject("FolderChanged");
        var metadata=folder.Conversion==null?new LauncherConversionMetadata():Copy(folder.Conversion);
        metadata.FolderIcon=folder.CustomIcon;metadata.FolderProperties=Properties(folder.AdditionalData);
        var widget=new LauncherWidgetSettings {
            Id=newId,Name=folder.Name,Enabled=true,Locked=metadata.PreviousLocked??false,
            Presentation=Copy(folder.OriginPresentation??source.Presentation),Geometry=Copy(folder.OriginGeometry??source.Geometry),
            Root=folder.Content,Conversion=metadata,AdditionalData=metadata.WidgetProperties?.AdditionalData?.ToDictionary(p=>p.Key,p=>p.Value.Clone())
        };
        widget.Geometry.X=location.X;widget.Geometry.Y=location.Y;
        if(!LauncherAggregateContext.CanPresentWidget(widget))return LauncherOperationDecision.Reject("UnsupportedConversionPresentation");
        int count=found.Value.Parent.Items.Count;found.Value.Parent.Items.Remove(folder);
        LauncherOperations.DissolveReducedFolder(source,found.Value.Parent,count);
        document.Widgets.Insert(document.Widgets.IndexOf(source)+1,widget);
        return LauncherOperationDecision.Applied;
    }
    internal static LauncherOperationDecision WidgetToFolder(LauncherDocument document,Guid sourceId,string fingerprint,Guid targetId,Guid containerId,Guid newId,string name)
    {
        var source=document.Widgets.FirstOrDefault(w=>w.Id==sourceId);var target=document.Widgets.FirstOrDefault(w=>w.Id==targetId);
        if(source==null||target==null||sourceId==targetId||!LauncherAggregateContext.CanPresentWidget(source)||!LauncherAggregateContext.CanPresentWidget(target)||!LauncherAppearance.ValidTitle(name)||!FreshId(document,newId))return LauncherOperationDecision.Reject("InvalidConversionTarget");
        if(LauncherAggregateContext.WidgetFingerprint(source)!=fingerprint)return LauncherOperationDecision.Reject("WidgetChanged");
        var container=LauncherOperations.Container(target,containerId);if(container==null)return LauncherOperationDecision.Reject("MissingContainer");
        var metadata=source.Conversion==null?new LauncherConversionMetadata():Copy(source.Conversion);
        metadata.PreviousWidgetId=source.Id;metadata.PreviousWidgetName=source.Name;metadata.PreviousEnabled=source.Enabled;metadata.PreviousLocked=source.Locked;metadata.WidgetProperties=Properties(source.AdditionalData);
        var folder=new FolderLauncherItem {
            Id=newId,Name=name.Trim(),CustomIcon=metadata.FolderIcon,Content=source.Root,
            OriginPresentation=Copy(source.Presentation),OriginGeometry=Copy(source.Geometry),Conversion=metadata,
            AdditionalData=metadata.FolderProperties?.AdditionalData?.ToDictionary(p=>p.Key,p=>p.Value.Clone())
        };
        container.Items.Add(folder);document.Widgets.Remove(source);
        // Addition is deliberate, not removal: never dissolve a newly created singleton folder.
        return LauncherOperationDecision.Applied;
    }
}

internal sealed partial class LauncherAggregateContext
{
    internal IDisposable HoldConversionSnapshot(LauncherDocument document)=>protection.Hold(document);
    internal Task<LauncherCommitResult> FolderToWidgetAsync(Guid source,LauncherVersion? version,FolderLauncherItem folder,Guid newId,Rectangle area,int dpi=96)
    {
        var frozen=(FolderLauncherItem)LauncherDocumentJson.DeepCopy(new(){Widgets=[new(){Id=source,Name="conversion",Root=new(){Items=[folder]}}]}).Widgets[0].Root.Items[0];
        return ConversionAsync(source,version,d=> {
            var widget=d.Widgets.FirstOrDefault(w=>w.Id==source);if(widget==null||area.Width<=0||area.Height<=0)return LauncherOperationDecision.Reject("MissingOwnerOrWorkArea");
            var template=new LauncherWidgetSettings{Presentation=LauncherConversions.Copy(frozen.OriginPresentation??widget.Presentation),Geometry=LauncherConversions.Copy(frozen.OriginGeometry??widget.Geometry),Root=frozen.Content};
            Point location=area.Width<120||area.Height<120?area.Location:NewWidgetPosition(d,area,template,dpi);
            location=new(Math.Clamp(location.X,area.Left,area.Right-1),Math.Clamp(location.Y,area.Top,area.Bottom-1));
            return LauncherConversions.FolderToWidget(d,source,frozen.Id,LauncherOperations.Fingerprint(frozen),newId,location);
        },createdWidget:newId);
    }
    internal Task<LauncherCommitResult> WidgetToFolderAsync(Guid source,LauncherVersion? version,string fingerprint,Guid target,Guid container,Guid newId,string name)
        =>ConversionAsync(source,version,d=>LauncherConversions.WidgetToFolder(d,source,fingerprint,target,container,newId,name),removedWidget:source);
    private Task<LauncherCommitResult> ConversionAsync(Guid source,LauncherVersion? version,Func<LauncherDocument,LauncherOperationDecision> change,Guid? createdWidget=null,Guid? removedWidget=null)
        =>Enqueue(()=> {
            if(version==null||!AllowsWidgetStructureChanges)return Rejected;
            using var reservation=MultiRunner.TryReserveConversion(source);
            if(reservation==null)return new(LauncherCommitStatus.OperationFailed,State,"LauncherConversionRunning");
            LauncherCommitResult result;
            try{result=repository.Commit(version,change);}catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or System.Security.SecurityException){result=new(LauncherCommitStatus.OperationFailed,ErrorCode:ex.GetType().Name);}
            if(result.Confirmed){if(removedWidget is {} id)CancelPresentation(id);if(createdWidget!=null)result=result with{CreatedWidgetId=createdWidget};}
            Publish(repository.Load(),result);return result;
        },Rejected);
}
