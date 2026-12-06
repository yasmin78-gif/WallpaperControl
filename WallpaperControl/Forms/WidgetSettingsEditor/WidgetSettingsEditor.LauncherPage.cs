namespace WallpaperControl;
internal sealed partial class WidgetSettingsEditor
{
    private readonly CheckBox launcherEnabled=new(),launcherLocked=new();
    private readonly RadioButton launcherNames=new(),launcherSymbolsOnly=new();
    private readonly ComboBox launcherStyle=new() { DropDownStyle=ComboBoxStyle.DropDownList,Width=280 };
    private readonly NumericUpDown launcherColumns=new() { Minimum=2,Maximum=6,Width=100 },launcherHeight=new() { Minimum=300,Maximum=1400,Increment=50,Width=100 };
    private readonly ToolTip launcherTitleTip=new();
    private readonly TextBox launcherTitle=new() { Width=550,MaxLength=LauncherAppearance.MaximumTitleLength };
    private readonly CheckBox launcherShowTitle=new(),launcherAutoLayout=new();
    private readonly ComboBox launcherIconSize=new() {DropDownStyle=ComboBoxStyle.DropDownList,Width=100};
    private readonly NumericUpDown launcherWidth=new() {Minimum=180,Maximum=2400,Increment=10,Width=100},launcherFixedHeight=new() {Minimum=120,Maximum=1400,Increment=10,Width=100};
    private readonly Label launcherTitleError=new() {AutoSize=true,MaximumSize=new(550,0),ForeColor=Color.Firebrick};
    private LauncherEntryList launcherList=null!;
    private List<LauncherEntry> launcherEntries=[];
    private Func<List<LauncherEntry>>? launcherRead;
    private bool launcherProjectionLoaded;
    private readonly ComboBox launcherWidgetChoice=new() { DropDownStyle=ComboBoxStyle.DropDownList,Width=550 };
    private readonly FlowLayoutPanel launcherMultiPanel=new() { AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false };
    private readonly Button launcherDuplicate=new() {AutoSize=true};
    private readonly Button launcherCreate=new() { AutoSize=true },launcherRemove=new() { AutoSize=true };
    private readonly CheckBox launcherToggle=new() {AutoSize=true};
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
    internal void SelectLauncherWidget(Guid id) {if(IsDisposed)return;launcherSelection=id;RefreshLauncherEntries();}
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
                foreach(var w in widgets) {string title=context.ProjectWidget(w.Id).DisplayTitle??w.Name;bool duplicate=widgets.Count(other=>(context.ProjectWidget(other.Id).DisplayTitle??other.Name)==title)>1;launcherWidgetChoice.Items.Add(new Choice(w.Id,(duplicate?"["+(widgets.ToList().FindIndex(item=>item.Id==w.Id)+1)+"] ":"")+title+(w.Enabled?"":" ("+Localization.Get("LauncherInstanceInactive",previewLanguageCode)+")")));}
                launcherWidgetChoice.SelectedItem=launcherWidgetChoice.Items.Cast<Choice>().FirstOrDefault(c=>c.Id==launcherSelection);
                selectLauncher?.Invoke(launcherSelection);
                var value=initialWidgetSettings.Clone();value.Launcher=context.ProjectWidget(launcherSelection);LoadLauncherControls(value);
                launcherList.Configure(()=>context.ProjectWidget(launcherSelection).Entries,_=>{},context,launcherSelection);
                bool valid=context.State.Status==LauncherLoadStatus.Valid&&!context.IsStopping&&!launcherManagementPending;
                launcherCreate.Enabled=valid&&context.AllowsWidgetStructureChanges;
                launcherDuplicate.Enabled=valid&&launcherSelection!=Guid.Empty&&context.AllowsWidgetStructureChanges;launcherDuplicate.Text=Localization.Get("LauncherDuplicate",previewLanguageCode);
                launcherRemove.Enabled=valid&&launcherSelection!=Guid.Empty&&context.AllowsWidgetStructureChanges;
                launcherToggle.Enabled=valid&&launcherSelection!=Guid.Empty;
                launcherWidgetChoice.Enabled=!launcherManagementPending;
                bool enabled=widgets.FirstOrDefault(w=>w.Id==launcherSelection)?.Enabled==true;
                launcherToggle.Checked=enabled;
                launcherCreate.Text=Localization.Get("LauncherInstanceCreate",previewLanguageCode);launcherRemove.Text=Localization.Get("LauncherInstanceRemove",previewLanguageCode);
            }
            finally {loadingControls=previous;}
        }
        launcherList.RefreshEntries();
    }
    private void RefreshLauncherChoiceTitles()
    {
        var context=initialWidgetSettings.LauncherContext;if(context==null||loadingControls)return;
        bool previous=loadingControls;loadingControls=true;
        try
        {
            var widgets=context.Widgets;var titles=widgets.ToDictionary(w=>w.Id,w=>context.ProjectWidget(w.Id).DisplayTitle??w.Name);
            for(int i=0;i<launcherWidgetChoice.Items.Count;i++)if(launcherWidgetChoice.Items[i] is Choice choice&&titles.TryGetValue(choice.Id,out var title))
            {
                string text=(titles.Values.Count(t=>t==title)>1?"["+(widgets.ToList().FindIndex(item=>item.Id==choice.Id)+1)+"] ":"")+title+(widgets.First(w=>w.Id==choice.Id).Enabled?"":" ("+Localization.Get("LauncherInstanceInactive",previewLanguageCode)+")");
                launcherWidgetChoice.Items[i]=new Choice(choice.Id,text);
            }
        }
        finally {loadingControls=previous;}
    }
    private async Task ManageLauncherAsync(int action)
    {
        var context=initialWidgetSettings.LauncherContext;if(context==null||launcherManagementPending)return;
        Guid id=launcherSelection;LauncherDialogs.Remember(this,context.ProjectWidget(id).Binding);var widget=context.Widgets.FirstOrDefault(w=>w.Id==id);var version=context.State.Version;
        string? fingerprint=widget==null?null:LauncherAggregateContext.WidgetFingerprint(widget);
        if(action==1&&(widget==null||(context.Mode==LauncherOperatingMode.IsolatedV2&&ConfirmLauncherRemovalForChecks!=null ? !ConfirmLauncherRemovalForChecks(widget) : LauncherDialogs.Message(FindForm(),string.Format(Localization.Get("LauncherInstanceRemoveConfirm",previewLanguageCode),widget.Name),Localization.Get("LauncherTitle",previewLanguageCode),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2,binding:context.ProjectWidget(id).Binding)!=DialogResult.Yes)))return;
        launcherManagementPending=true;RefreshLauncherEntries();
        LauncherCommitResult? result=null;
        try
        {
            if(action==0) {id=Guid.NewGuid();result=await context.CreateWidgetAsync(version,id,Screen.FromControl(this).WorkingArea);}
            else if(action==3)result=await context.DuplicateWidgetAsync(id,version,Screen.FromControl(this).WorkingArea,DeviceDpi);
            else if(action==1)result=await context.RemoveWidgetAsync(id,version,fingerprint!);
            else {if(widget==null)return;result=await context.SetWidgetEnabledAsync(id,version,widget.Enabled,!widget.Enabled);}
        }
        finally
        {
            void Complete()
            {
                launcherManagementPending=false;if(IsDisposed)return;
                if(result!=null)
                {
                    if(!context.UiHostAttached&&!result.Confirmed)context.Report(LauncherAggregateContext.ErrorKey(result),previewLanguageCode);
                    if(result.Confirmed&&action==0)launcherSelection=id;
                    if(result.Confirmed&&action==3)launcherSelection=result.CreatedWidgetId!.Value;
                }
                RefreshLauncherEntries();
            }
            if(!IsDisposed&&InvokeRequired) {try {BeginInvoke((Action)Complete);}catch(InvalidOperationException) {}}
            else Complete();
        }
    }

    private void InitializeLauncherPage(TabPage page)
    {
        var layout=new FlowLayoutPanel { AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Location=new(18,18) }; page.Controls.Add(layout);
        AddWallpaperInfoControl(layout,new Label { Font=CreateOwnedFont("Segoe UI",12,FontStyle.Bold) },"LauncherTitle");
        if(initialWidgetSettings.LauncherContext!=null)
        {
            launcherSelection=initialWidgetSettings.Launcher.Binding?.WidgetId??Guid.Empty;
            var row=new FlowLayoutPanel {AutoSize=true,WrapContents=true,MaximumSize=new(550,0)};row.Controls.AddRange([launcherCreate,launcherDuplicate,launcherRemove]);
            launcherMultiPanel.Controls.Add(launcherWidgetChoice);launcherMultiPanel.Controls.Add(row);
            AddWallpaperInfoControl(launcherMultiPanel,launcherToggle,"LauncherInstanceEnabled");
            var managementHint=new Label {AutoSize=true,MaximumSize=new(550,0),Text=Localization.Get("LauncherInstanceHint",previewLanguageCode)};launcherMultiPanel.Controls.Add(managementHint);layout.Controls.Add(launcherMultiPanel);
            launcherDuplicate.Click+=async(_,_)=>await ManageLauncherAsync(3);launcherCreate.Click+=async(_,_)=>await ManageLauncherAsync(0);launcherRemove.Click+=async(_,_)=>await ManageLauncherAsync(1);launcherToggle.CheckedChanged+=async(_,_)=> {if(!loadingControls)await ManageLauncherAsync(2);};
            launcherWidgetChoice.SelectedIndexChanged+=(_,_)=>
            {
                if(loadingControls||launcherWidgetChoice.SelectedItem is not Choice choice)return;
                var context=initialWidgetSettings.LauncherContext!;
                context.Preview(ReadWidgetSettings(false).Launcher);launcherSelection=choice.Id;selectLauncher?.Invoke(choice.Id);context.BeginPresentation(choice.Id);RefreshLauncherEntries();
            };
        }
        if(initialWidgetSettings.LauncherContext==null)AddWallpaperInfoControl(layout,launcherEnabled,"LauncherEnabled");
        else
        {
            AddWallpaperInfoControl(layout,new Label {Font=CreateOwnedFont("Segoe UI",10,FontStyle.Bold)},"LauncherGeneral");
            AddWallpaperInfoControl(layout,new Label(),"LauncherWidgetTitle");layout.Controls.Add(launcherTitle);layout.Controls.Add(launcherTitleError);
            AddWallpaperInfoControl(layout,launcherShowTitle,"LauncherShowTitle");
        }
        AddWallpaperInfoControl(layout,launcherLocked,"SettingsWidgetLocked");
        if(initialWidgetSettings.LauncherContext!=null)AddWallpaperInfoControl(layout,new Label {Font=CreateOwnedFont("Segoe UI",10,FontStyle.Bold)},"LauncherAppearance");
        AddWallpaperInfoControl(layout,new Label(),"SettingsSystemStyle"); layout.Controls.Add(launcherStyle);
        var nameOptions=new FlowLayoutPanel {AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false};
        AddWallpaperInfoControl(nameOptions,launcherNames,"LauncherNamesVisible");AddWallpaperInfoControl(nameOptions,launcherSymbolsOnly,"LauncherSymbolsOnly");
        launcherNames.Margin=new Padding(0,4,0,0);launcherSymbolsOnly.Margin=new Padding(0,0,0,12);
        layout.Controls.Add(nameOptions); AddWallpaperInfoControl(layout,new Label(),"LauncherColumns"); layout.Controls.Add(launcherColumns);
        if(initialWidgetSettings.LauncherContext!=null)
        {
            AddWallpaperInfoControl(layout,new Label(),"LauncherIconSize");launcherIconSize.Items.AddRange([24,32,48,64]);layout.Controls.Add(launcherIconSize);
            AddWallpaperInfoControl(layout,new Label {Font=CreateOwnedFont("Segoe UI",10,FontStyle.Bold)},"LauncherDimensions");
            AddWallpaperInfoControl(layout,launcherAutoLayout,"LauncherAutomaticLayout");
            AddWallpaperInfoControl(layout,new Label(),"LauncherWidth");layout.Controls.Add(launcherWidth);
            AddWallpaperInfoControl(layout,new Label(),"LauncherHeight");layout.Controls.Add(launcherFixedHeight);
            AddWallpaperInfoControl(layout,new Label {AutoSize=true,MaximumSize=new(550,0)},"LauncherLayoutHint");
        }
        AddWallpaperInfoControl(layout,new Label(),"SettingsCalendarMaximumHeight"); layout.Controls.Add(launcherHeight);
        AddWallpaperInfoControl(layout,initialWidgetSettings.LauncherContext==null?new Label():new Label {Font=CreateOwnedFont("Segoe UI",10,FontStyle.Bold)},"LauncherEntries");
        launcherList=new(()=>launcherEntries.ToList(),value=> { launcherEntries=value.ToList(); NotifyWidgetPreviewChanged(); },previewLanguageCode,SystemWidgetStyle.Glow,darkMode,initialWidgetSettings.LauncherContext); layout.Controls.Add(launcherList);
        AddWallpaperInfoControl(layout,new Label { MaximumSize=new(550,0) },initialWidgetSettings.LauncherContext==null?"LauncherHint":"LauncherV2Hint"); LoadLauncherControls(initialWidgetSettings);
        if(initialWidgetSettings.LauncherContext!=null)RefreshLauncherEntries();
        launcherTitle.TextChanged+=(_,_)=> {launcherTitleTip.SetToolTip(launcherTitle,launcherTitle.Text);launcherTitleTip.SetToolTip(launcherWidgetChoice,launcherTitle.Text);launcherTitleError.Text=LauncherAppearance.ValidTitle(launcherTitle.Text)?"":Localization.Get("LauncherInvalidTitle",previewLanguageCode);NotifyWidgetPreviewChanged();RefreshLauncherChoiceTitles();};
        launcherShowTitle.CheckedChanged+=(_,_)=>NotifyWidgetPreviewChanged();launcherIconSize.SelectedIndexChanged+=(_,_)=>NotifyWidgetPreviewChanged();
        launcherAutoLayout.CheckedChanged+=(_,_)=> {launcherWidth.Enabled=launcherFixedHeight.Enabled=!launcherAutoLayout.Checked;launcherHeight.Enabled=launcherAutoLayout.Checked;NotifyWidgetPreviewChanged();};
        launcherWidth.ValueChanged+=(_,_)=> {if(!loadingControls){launcherAutoLayout.Checked=false;NotifyWidgetPreviewChanged();}};
        launcherFixedHeight.ValueChanged+=(_,_)=> {if(!loadingControls){launcherAutoLayout.Checked=false;NotifyWidgetPreviewChanged();}};
        launcherEnabled.CheckedChanged+=(_,_)=>NotifyWidgetPreviewChanged(); launcherLocked.CheckedChanged+=(_,_)=>NotifyWidgetPreviewChanged(); launcherNames.CheckedChanged+=(_,_)=> {if(launcherNames.Checked)NotifyWidgetPreviewChanged();}; launcherSymbolsOnly.CheckedChanged+=(_,_)=> {if(launcherSymbolsOnly.Checked)NotifyWidgetPreviewChanged();};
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
        if(value.LauncherContext!=null) { bool editable=launcher.Binding?.Editable==true; launcherEnabled.Enabled=launcherLocked.Enabled=launcherSymbolsOnly.Enabled=launcherNames.Enabled=launcherStyle.Enabled=launcherColumns.Enabled=launcherHeight.Enabled=editable; }
        launcherTitle.Text=launcher.DisplayTitle??Localization.Get("LauncherTitle",previewLanguageCode);launcherShowTitle.Checked=launcher.ShowTitle;
        launcherIconSize.SelectedItem=launcher.IconSize;launcherAutoLayout.Checked=launcher.LegacyLayout;
        launcherWidth.Value=Math.Clamp(launcher.LogicalSize.Width,180,2400);launcherFixedHeight.Value=Math.Clamp(launcher.LogicalSize.Height,120,1400);
        launcherWidth.Enabled=launcherFixedHeight.Enabled=!launcher.LegacyLayout&&launcher.Binding?.Editable==true;launcherHeight.Enabled=launcher.LegacyLayout;
        launcherTitle.Enabled=launcherShowTitle.Enabled=launcherIconSize.Enabled=launcherAutoLayout.Enabled=launcher.Binding?.Editable==true;
        launcherEnabled.Checked=launcher.Enabled; launcherLocked.Checked=launcher.Locked; launcherNames.Checked=launcher.ShowNames;launcherSymbolsOnly.Checked=!launcher.ShowNames;
        launcherColumns.Value=Math.Clamp(launcher.Columns,2,6); launcherHeight.Value=CalendarViewport.NormalizeMaximum(launcher.MaximumHeight); launcherEntries=launcher.Entries.ToList();
        RefreshWidgetStyleChoices(launcherStyle,launcher.Style); launcherList.RefreshEntries();
    }
}
