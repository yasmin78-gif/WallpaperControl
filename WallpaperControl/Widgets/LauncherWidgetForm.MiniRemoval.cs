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
            LauncherFolderRemoval choice;
            if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&MiniRemovalForChecks!=null)choice=MiniRemovalForChecks(folder);
            else
            {
                using var dialog=new LauncherFolderRemovalForm(folder.Name,folder.Content.Items.Count,language,settings.Style,dark);
                choice=dialog.ShowDialog(this)==DialogResult.OK?dialog.Choice:LauncherFolderRemoval.Cancel;
            }
            if(choice==LauncherFolderRemoval.Cancel)return;
            var result=await binding.Context.RemoveFolderAsync(binding.WidgetId,binding.Version,folder,choice==LauncherFolderRemoval.MoveEntries);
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
