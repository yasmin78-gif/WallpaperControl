namespace WallpaperControl;
internal sealed partial class WidgetSettingsEditor
{
    private readonly CheckBox launcherEnabled=new(),launcherLocked=new(),launcherNames=new();
    private readonly ComboBox launcherStyle=new() { DropDownStyle=ComboBoxStyle.DropDownList,Width=280 };
    private readonly NumericUpDown launcherColumns=new() { Minimum=2,Maximum=6,Width=100 },launcherHeight=new() { Minimum=300,Maximum=1400,Increment=50,Width=100 };
    private LauncherEntryList launcherList=null!;
    private List<LauncherEntry> launcherEntries=[];
    private Func<List<LauncherEntry>>? launcherRead;
    private bool launcherProjectionLoaded;
    private readonly ComboBox launcherWidgetChoice=new() { DropDownStyle=ComboBoxStyle.DropDownList,Width=550 };
    private readonly FlowLayoutPanel launcherMultiPanel=new() { AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false };
    private readonly Button launcherCreate=new() { AutoSize=true },launcherRemove=new() { AutoSize=true },launcherToggle=new() { AutoSize=true };
    private Guid launcherSelection;
    internal Func<LauncherWidgetSettings,bool>? ConfirmLauncherRemovalForChecks;
    private bool launcherManagementPending;
    private Action<Guid>? selectLauncher;
    private sealed record Choice(Guid Id,string Text) { public override string ToString()=>Text; }
    internal void ConfigureLauncher(Func<List<LauncherEntry>> read,Action<List<LauncherEntry>> save,LauncherAggregateContext? context=null,Action<Guid>? select=null)
    {
        launcherRead=read;selectLauncher=select;
        launcherList.Configure(context==null?read:()=>context.ProjectWidget(launcherSelection).Entries,save,context,context==null?null:launcherSelection);
        RefreshLauncherEntries();
    }
    internal void RefreshLauncherEntries()
    {
        if(initialWidgetSettings.LauncherContext is { } context)
        {
            bool previous=loadingControls;loadingControls=true;
            try
            {
                var widgets=context.Widgets;
                if(!widgets.Any(w=>w.Id==launcherSelection))launcherSelection=widgets.FirstOrDefault()?.Id??Guid.Empty;
                launcherWidgetChoice.Items.Clear();
                foreach(var w in widgets)launcherWidgetChoice.Items.Add(new Choice(w.Id,w.Name+(w.Enabled?"":" ("+Localization.Get("LauncherInstanceInactive",previewLanguageCode)+")")));
                launcherWidgetChoice.SelectedItem=launcherWidgetChoice.Items.Cast<Choice>().FirstOrDefault(c=>c.Id==launcherSelection);
                selectLauncher?.Invoke(launcherSelection);
                var value=initialWidgetSettings.Clone();value.Launcher=context.ProjectWidget(launcherSelection);LoadLauncherControls(value);
                launcherList.Configure(()=>context.ProjectWidget(launcherSelection).Entries,_=>{},context,launcherSelection);
                bool valid=context.State.Status==LauncherLoadStatus.Valid&&!context.IsStopping&&!launcherManagementPending;
                launcherCreate.Enabled=valid&&context.AllowsWidgetStructureChanges;
                launcherRemove.Enabled=valid&&launcherSelection!=Guid.Empty&&context.AllowsWidgetStructureChanges;
                launcherToggle.Enabled=valid&&launcherSelection!=Guid.Empty;
                launcherWidgetChoice.Enabled=!launcherManagementPending;
                bool enabled=widgets.FirstOrDefault(w=>w.Id==launcherSelection)?.Enabled==true;
                launcherToggle.Text=Localization.Get(enabled?"LauncherInstanceDeactivate":"LauncherInstanceActivate",previewLanguageCode);
                launcherCreate.Text=Localization.Get("LauncherInstanceCreate",previewLanguageCode);launcherRemove.Text=Localization.Get("LauncherInstanceRemove",previewLanguageCode);
            }
            finally {loadingControls=previous;}
        }
        launcherList.RefreshEntries();
    }
    private async Task ManageLauncherAsync(int action)
    {
        var context=initialWidgetSettings.LauncherContext;if(context==null||launcherManagementPending)return;
        Guid id=launcherSelection;var widget=context.Widgets.FirstOrDefault(w=>w.Id==id);var version=context.State.Version;
        string? fingerprint=widget==null?null:LauncherAggregateContext.WidgetFingerprint(widget);
        if(action==1&&(widget==null||(context.Mode==LauncherOperatingMode.IsolatedV2&&ConfirmLauncherRemovalForChecks!=null ? !ConfirmLauncherRemovalForChecks(widget) : MessageBox.Show(FindForm(),string.Format(Localization.Get("LauncherInstanceRemoveConfirm",previewLanguageCode),widget.Name),Localization.Get("LauncherTitle",previewLanguageCode),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)))return;
        launcherManagementPending=true;RefreshLauncherEntries();
        try
        {
            LauncherCommitResult result;
            if(action==0) {id=Guid.NewGuid();result=await context.CreateWidgetAsync(version,id,Screen.FromControl(this).WorkingArea);}
            else if(action==1)result=await context.RemoveWidgetAsync(id,version,fingerprint!);
            else {if(widget==null)return;result=await context.SetWidgetEnabledAsync(id,version,widget.Enabled,!widget.Enabled);}
            if(!context.UiHostAttached&&!result.Confirmed)context.Report(LauncherAggregateContext.ErrorKey(result),previewLanguageCode);
            if(result.Confirmed&&action==0)launcherSelection=id;
        }
        finally {launcherManagementPending=false;if(!IsDisposed)RefreshLauncherEntries();}
    }
    private void InitializeLauncherPage(TabPage page)
    {
        var layout=new FlowLayoutPanel { AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Location=new(18,18) }; page.Controls.Add(layout);
        AddWallpaperInfoControl(layout,new Label { Font=CreateOwnedFont("Segoe UI",12,FontStyle.Bold) },"LauncherTitle");
        if(initialWidgetSettings.LauncherContext!=null)
        {
            launcherSelection=initialWidgetSettings.Launcher.Binding?.WidgetId??Guid.Empty;
            var row=new FlowLayoutPanel {AutoSize=true,WrapContents=false};row.Controls.AddRange([launcherCreate,launcherToggle,launcherRemove]);
            launcherMultiPanel.Controls.Add(launcherWidgetChoice);launcherMultiPanel.Controls.Add(row);
            var managementHint=new Label {AutoSize=true,MaximumSize=new(550,0),Text=Localization.Get("LauncherInstanceHint",previewLanguageCode)};launcherMultiPanel.Controls.Add(managementHint);layout.Controls.Add(launcherMultiPanel);
            launcherCreate.Click+=async(_,_)=>await ManageLauncherAsync(0);launcherRemove.Click+=async(_,_)=>await ManageLauncherAsync(1);launcherToggle.Click+=async(_,_)=>await ManageLauncherAsync(2);
            launcherWidgetChoice.SelectedIndexChanged+=(_,_)=>
            {
                if(loadingControls||launcherWidgetChoice.SelectedItem is not Choice choice)return;
                var context=initialWidgetSettings.LauncherContext!;
                context.Preview(ReadWidgetSettings(false).Launcher);launcherSelection=choice.Id;selectLauncher?.Invoke(choice.Id);context.BeginPresentation(choice.Id);RefreshLauncherEntries();
            };
        }
        AddWallpaperInfoControl(layout,launcherEnabled,"LauncherEnabled"); AddWallpaperInfoControl(layout,launcherLocked,"SettingsWidgetLocked");
        AddWallpaperInfoControl(layout,new Label(),"SettingsSystemStyle"); layout.Controls.Add(launcherStyle);
        AddWallpaperInfoControl(layout,launcherNames,"LauncherNames"); AddWallpaperInfoControl(layout,new Label(),"LauncherColumns"); layout.Controls.Add(launcherColumns);
        AddWallpaperInfoControl(layout,new Label(),"SettingsCalendarMaximumHeight"); layout.Controls.Add(launcherHeight);
        AddWallpaperInfoControl(layout,new Label(),"LauncherEntries");
        launcherList=new(()=>launcherEntries.ToList(),value=> { launcherEntries=value.ToList(); NotifyWidgetPreviewChanged(); },previewLanguageCode,SystemWidgetStyle.Glow,darkMode,initialWidgetSettings.LauncherContext); layout.Controls.Add(launcherList);
        AddWallpaperInfoControl(layout,new Label { MaximumSize=new(550,0) },initialWidgetSettings.LauncherContext==null?"LauncherHint":"LauncherV2Hint"); LoadLauncherControls(initialWidgetSettings);
        if(initialWidgetSettings.LauncherContext!=null)RefreshLauncherEntries();
        launcherEnabled.CheckedChanged+=(_,_)=>NotifyWidgetPreviewChanged(); launcherLocked.CheckedChanged+=(_,_)=>NotifyWidgetPreviewChanged(); launcherNames.CheckedChanged+=(_,_)=>NotifyWidgetPreviewChanged();
        launcherColumns.ValueChanged+=(_,_)=>NotifyWidgetPreviewChanged(); launcherHeight.ValueChanged+=(_,_)=>NotifyWidgetPreviewChanged(); launcherStyle.SelectedIndexChanged+=(_,_)=> { launcherList.ApplyPresentation(previewLanguageCode,(SystemWidgetStyle)Math.Max(0,launcherStyle.SelectedIndex),darkMode); NotifyWidgetPreviewChanged(); };
    }
    private void LoadLauncherControls(WidgetSettings value)
    {
        var launcher=value.Launcher;
        if(value.LauncherContext is { } context)
        {
            if(!context.Widgets.Any(w=>w.Id==launcherSelection))launcherSelection=context.Widgets.FirstOrDefault()?.Id??Guid.Empty;
            launcher=context.ProjectWidget(launcherSelection);
        }
        launcherProjectionLoaded=launcher.Binding?.Version!=null;
        if(value.LauncherContext!=null) { bool editable=launcher.Binding?.Editable==true; launcherEnabled.Enabled=launcherLocked.Enabled=launcherNames.Enabled=launcherStyle.Enabled=launcherColumns.Enabled=launcherHeight.Enabled=editable; }
        launcherEnabled.Checked=launcher.Enabled; launcherLocked.Checked=launcher.Locked; launcherNames.Checked=launcher.ShowNames;
        launcherColumns.Value=Math.Clamp(launcher.Columns,2,6); launcherHeight.Value=CalendarViewport.NormalizeMaximum(launcher.MaximumHeight); launcherEntries=launcher.Entries.ToList();
        RefreshWidgetStyleChoices(launcherStyle,launcher.Style); launcherList.RefreshEntries();
    }
}
