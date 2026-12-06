namespace WallpaperControl;
internal static class LauncherFolderUi
{
    internal static ContextMenuStrip Types(string language,bool dark,Action single,Action folder,Action? multi=null)
    {
        var menu=new ContextMenuStrip();menu.Items.Add(Localization.Get("LauncherSingleType",language),null,(_,_)=>single());menu.Items.Add(Localization.Get("LauncherOrganizationalFolder",language),null,(_,_)=>folder());var item=menu.Items.Add(Localization.Get("LauncherMultiType",language),null,(_,_)=>multi?.Invoke());item.Enabled=multi!=null;ContextMenuTheme.Apply(menu,dark);return menu;
    }
    internal static async Task<LauncherCommitResult?> EditAsync(LauncherUiBinding binding,FolderLauncherItem? original,string language,SystemWidgetStyle style,bool dark,IWin32Window owner,Func<FolderLauncherItem?,FolderLauncherItem?>? editor=null)
    {
        FolderLauncherItem? value;
        if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&editor!=null)value=editor(original);
        else {using var dialog=new LauncherFolderForm(original,binding.Context.CreateDraft(),language,style,dark);value=LauncherDialogs.Show(dialog,owner,binding)==DialogResult.OK?dialog.Result:null;}
        if(value==null)return null;
        return original==null?await binding.Context.AddFolderAsync(binding.WidgetId,binding.ContainerId??binding.WidgetId,binding.Version,value):await binding.Context.EditFolderAsync(binding.WidgetId,binding.Version,original,value.Name,value.CustomIcon);
    }
    internal static async Task<LauncherCommitResult?> RemoveAsync(LauncherUiBinding binding,FolderLauncherItem folder,string language,IWin32Window owner,Func<FolderLauncherItem,bool>? confirm=null,Func<FolderLauncherItem,LauncherFolderRemoval>? choose=null,SystemWidgetStyle style=SystemWidgetStyle.Glow,bool? dark=null)
    {
        LauncherFolderRemoval choice;
        if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&choose!=null)choice=choose(folder);
        else if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&confirm!=null)choice=confirm(folder)?LauncherFolderRemoval.DeleteContents:LauncherFolderRemoval.Cancel;
        else
        {
            using var dialog=new LauncherFolderRemovalForm(folder.Name,folder.Content.Items.Count,language,style,dark??NotesDialogStyle.ResolveDarkMode());
            choice=LauncherDialogs.Show(dialog,owner,binding)==DialogResult.OK?dialog.Choice:LauncherFolderRemoval.Cancel;
        }
        return choice==LauncherFolderRemoval.Cancel?null:await binding.Context.RemoveFolderAsync(binding.WidgetId,binding.Version,folder,choice==LauncherFolderRemoval.MoveEntries);
    }
}
