namespace WallpaperControl;
internal static class LauncherFolderUi
{
    internal static ContextMenuStrip Types(string language,bool dark,Action single,Action folder)
    {
        var menu=new ContextMenuStrip();menu.Items.Add(Localization.Get("LauncherSingleType",language),null,(_,_)=>single());menu.Items.Add(Localization.Get("LauncherOrganizationalFolder",language),null,(_,_)=>folder());menu.Items.Add(Localization.Get("LauncherMultiType",language)).Enabled=false;ContextMenuTheme.Apply(menu,dark);return menu;
    }
    internal static async Task<LauncherCommitResult?> EditAsync(LauncherUiBinding binding,FolderLauncherItem? original,string language,SystemWidgetStyle style,bool dark,IWin32Window owner,Func<FolderLauncherItem?,FolderLauncherItem?>? editor=null)
    {
        FolderLauncherItem? value;
        if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&editor!=null)value=editor(original);
        else {using var dialog=new LauncherFolderForm(original,binding.Context.CreateDraft(),language,style,dark);value=dialog.ShowDialog(owner)==DialogResult.OK?dialog.Result:null;}
        if(value==null)return null;
        return original==null?await binding.Context.AddFolderAsync(binding.WidgetId,binding.ContainerId??binding.WidgetId,binding.Version,value):await binding.Context.EditFolderAsync(binding.WidgetId,binding.Version,original,value.Name,value.CustomIcon);
    }
    internal static async Task<LauncherCommitResult?> RemoveAsync(LauncherUiBinding binding,FolderLauncherItem folder,string language,IWin32Window owner,Func<FolderLauncherItem,bool>? confirm=null)
    {
        bool yes=binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&confirm!=null?confirm(folder):MessageBox.Show(owner,string.Format(Localization.Get("LauncherFolderRemoveConfirm",language),folder.Name,LauncherOperations.Descendants(folder)),Localization.Get("LauncherOrganizationalFolder",language),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        return yes?await binding.Context.RemoveFolderAsync(binding.WidgetId,binding.Version,folder):null;
    }
}
