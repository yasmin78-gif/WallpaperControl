namespace WallpaperControl;

internal sealed partial class LauncherWidgetForm
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<FolderLauncherItem,LauncherFolderRemoval>? MiniRemovalForChecks {get;set;}

    private async Task RemoveMiniFolderAsync()
    {
        var root=FamilyRoot;var binding=ScopedBinding;
        if(!IsMini||root.structuralPending||binding?.Editable!=true||miniAnchor is not Guid id)return;
        var widget=binding.Context.Widgets.FirstOrDefault(w=>w.Id==binding.WidgetId);
        if(widget==null||LauncherOperations.Locate(widget,id)?.Item is not FolderLauncherItem folder)return;
        root.structuralPending=true;
        try
        {
            var result=await LauncherFolderUi.RemoveAsync(binding,folder,language,this,choose:MiniRemovalForChecks,style:settings.Style,dark:dark);
            if(result==null)return;
            if(!root.disposed)binding.Report(result,language);
        }
        catch(OperationCanceledException) { }
        catch(ObjectDisposedException) { }
        finally
        {
            void Complete(){root.structuralPending=false;if(!root.disposed&&root.settings.Binding is {} current)root.Apply(current.Context.ProjectWidget(current.WidgetId),language);}
            if(root.disposed)root.structuralPending=false;
            else if(root.InvokeRequired){try{root.BeginInvoke((Action)Complete);}catch(InvalidOperationException){root.structuralPending=false;}}
            else Complete();
        }
    }
}
