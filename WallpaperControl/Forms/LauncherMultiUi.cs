namespace WallpaperControl;
internal static class LauncherMultiUi
{
    internal static async Task<LauncherCommitResult?> EditAsync(LauncherUiBinding binding,MultiLauncherItem? original,string language,SystemWidgetStyle style,bool dark,IWin32Window owner,Func<MultiLauncherItem?,MultiLauncherItem?>? editor=null)
    {
        if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&editor!=null)
        {
            var value=editor(original);
            return value==null?null:await binding.Context.SaveMultiAsync(binding.WidgetId,binding.ContainerId??binding.WidgetId,binding.Version,original,value);
        }
        // Shell-only Start menu drops are staged for the draft. Keep the dialog (and staging)
        // alive until the central writer has imported every shortcut into managed resources.
        using var dialog=new LauncherMultiForm(original,binding.Context.CreateDraft(),language,style,dark);
        if(LauncherDialogs.Show(dialog,owner,binding)!=DialogResult.OK||dialog.Result==null)return null;
        return await binding.Context.SaveMultiAsync(binding.WidgetId,binding.ContainerId??binding.WidgetId,binding.Version,original,dialog.Result);
    }
    internal static async Task<LauncherCommitResult?> RemoveAsync(LauncherUiBinding binding,MultiLauncherItem multi,string language,IWin32Window owner,Func<MultiLauncherItem,bool>? confirm=null)
    {
        bool yes=binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&confirm!=null?confirm(multi):LauncherDialogs.Message(owner,string.Format(Localization.Get("LauncherMultiRemoveConfirm",language),multi.Name,multi.Jobs.Count),Localization.Get("LauncherMultiType",language),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2,binding)==DialogResult.Yes;
        return yes?await binding.Context.RemoveMultiAsync(binding.WidgetId,binding.Version,multi):null;
    }
    internal static string Summary(LauncherMultiProgress progress,string language)
    {
        string L(string key)=>Localization.Get(key,language);
        return progress.Running?string.Format(L("LauncherMultiProgress"),progress.Completed,progress.Total):string.Format(L(progress.Canceled?"LauncherMultiCanceledSummary":"LauncherMultiFinishedSummary"),progress.Results.Count(r=>r.Outcome==LauncherJobOutcome.Started),progress.Results.Count(r=>r.Outcome==LauncherJobOutcome.Skipped),progress.Results.Count(r=>r.Outcome==LauncherJobOutcome.Failed),progress.Results.Count(r=>r.Outcome==LauncherJobOutcome.NotRun));
    }
    internal static Form SummaryForm(LauncherMultiProgress progress,string language,SystemWidgetStyle style,bool dark)
    {
        var form=new Form{Text=progress.Name,ClientSize=new(580,310),StartPosition=FormStartPosition.CenterParent,ShowInTaskbar=false,MinimizeBox=false,MaximizeBox=false,AutoScaleMode=AutoScaleMode.Dpi};
        string text=Summary(progress,language)+Environment.NewLine+Environment.NewLine;
        for(int i=0;i<progress.Results.Count;i++){var r=progress.Results[i];text+=(i+1)+". "+(string.IsNullOrWhiteSpace(r.Name)?Localization.Get("LauncherMultiJob",language):r.Name)+": "+Localization.Get("LauncherMultiOutcome"+r.Outcome,language)+(r.Error!=null?" – "+Localization.Get("LauncherMultiError"+r.Error,language):"")+Environment.NewLine;}
        var content=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Text=text};var close=new Button{Text=Localization.Get("ClipboardClose",language),Dock=DockStyle.Bottom,Height=36,DialogResult=DialogResult.OK};form.Controls.Add(content);form.Controls.Add(close);form.AcceptButton=form.CancelButton=close;form.Shown+=(_,_)=>{content.SelectionStart=0;content.SelectionLength=0;close.Focus();};NotesDialogStyle.Apply(form,style,dark);return form;
    }
}
