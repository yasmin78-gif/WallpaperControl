namespace WallpaperControl;
internal sealed partial class LauncherEntryList : UserControl
{
    private LauncherAggregateContext? launcherContext;
    private Guid? selectedWidgetId;
    private LauncherSettings Projection => selectedWidgetId is Guid id ? launcherContext!.ProjectWidget(id) : launcherContext!.Project();
    private bool pendingAction;
    private LauncherEntryForm? activeDialog;
    private readonly ListBox list=new() { Dock=DockStyle.Fill,DisplayMember="Name",IntegralHeight=false };
    private readonly FlowLayoutPanel buttons=new() { Dock=DockStyle.Bottom,Height=42,WrapContents=false };
    private readonly List<Button> actions=[];
    private Func<List<LauncherEntry>> read;
    private Action<List<LauncherEntry>> save;
    private string language;
    private SystemWidgetStyle style;
    private bool dark;
    internal LauncherEntryList(Func<List<LauncherEntry>> read,Action<List<LauncherEntry>> save,string language,SystemWidgetStyle style,bool dark,LauncherAggregateContext? launcherContext=null,Guid? widgetId=null)
    {
        this.launcherContext=launcherContext;selectedWidgetId=widgetId;
        this.read=read; this.save=save; this.language=language; this.style=style; this.dark=dark;
        Size=new(550,245); Controls.Add(list); Controls.Add(buttons);InitializeHierarchy();
        string[] keys=["LauncherAdd","LauncherEdit","LauncherDelete","LauncherUp","LauncherDown"];
        for(int i=0;i<keys.Length;i++) { int action=i; var button=new Button { AutoSize=true,Tag=keys[i] }; button.Click+=(_,_)=>Act(action); actions.Add(button); buttons.Controls.Add(button); }
        list.SelectedIndexChanged+=(_,_)=>UpdateButtons(); list.DoubleClick+=(_,_)=>{if(list.SelectedItem is LauncherEntry {Folder:not null} selected){listNavigation?.Open(selected.Id);RefreshEntries();}else Act(1);}; RefreshEntries(); ApplyPresentation(language,style,dark);
    }
    internal void Configure(Func<List<LauncherEntry>> getter,Action<List<LauncherEntry>> setter,LauncherAggregateContext? context=null,Guid? widgetId=null) { launcherContext=context??launcherContext; if(selectedWidgetId!=widgetId)listNavigation=null;selectedWidgetId=widgetId; read=getter; save=setter; RefreshEntries(); }
    internal void ApplyPresentation(string lang,SystemWidgetStyle value,bool darkMode)
    { language=lang; style=value; dark=darkMode; list.BackColor=AppTheme.InputBackground(dark); list.ForeColor=AppTheme.TextPrimary(dark); foreach(var button in actions)button.Text=Localization.Get((string)button.Tag!,language); UpdateButtons(); }
    internal void RefreshEntries(int selected=-1)
    { list.BeginUpdate(); try { list.Items.Clear(); foreach(var entry in HierarchyEntries())list.Items.Add(entry); list.SelectedIndex=list.Items.Count==0?-1:Math.Clamp(selected,0,list.Items.Count-1); } finally { list.EndUpdate(); } UpdateButtons(); }
    private void UpdateButtons()
    { if(launcherContext!=null&&(pendingAction||Projection.Binding?.Editable!=true)) { foreach(var b in actions)b.Enabled=false; return; } int index=list.SelectedIndex; actions[0].Enabled=list.Items.Count<(launcherContext==null?LauncherSettings.MaximumEntries:int.MaxValue); actions[1].Enabled=actions[2].Enabled=index>=0; actions[3].Enabled=index>0; actions[4].Enabled=index>=0&&index<list.Items.Count-1; }
    private async void Act(int action)
    {
        if(launcherContext==null) { ActLegacy(action); return; }
        LauncherDialogs.Remember(this,Projection.Binding);
        if(listNavigation!=null&&(action==0||list.SelectedItem is LauncherEntry {Folder:not null}||list.SelectedItem is LauncherEntry {Multi:not null})){ActHierarchy(action);return;}
        if(pendingAction)return; pendingAction=true; UpdateButtons();
        try
        {
            var projection=Projection; var binding=projection.Binding! with {ContainerId=listNavigation?.CurrentId};
            if(!binding.Editable)return;
            // Bind actions to the IDs actually displayed, even if a newer snapshot arrived.
            int index=list.SelectedIndex; var entries=list.Items.Cast<LauncherEntry>().ToList();
            LauncherCommitResult result;
            if(action==0||action==1)
            {
                if(action==1&&(index<0||index>=entries.Count))return;
                var before=action==1?entries[index]:null;
                using var dialog=new LauncherEntryForm(before,language,style,dark,cachedEntries:entries,draftSession:launcherContext.CreateDraft());
                activeDialog=dialog;
                if(LauncherDialogs.Show(dialog,FindForm(),Projection.Binding)!=DialogResult.OK||dialog.Result==null)return;
                result=before==null?await binding.AddAsync(dialog.Result):await binding.EditAsync(before,dialog.Result,dialog.IconIntent);
            }
            else
            {
                if(index<0||index>=entries.Count)return;
                result=action==2?await binding.RemoveAsync(entries[index]):listNavigation!=null?await launcherContext.MoveTreeAsync(binding.WidgetId,binding.Version,listNavigation.CurrentId,entries[index].Id,listNavigation.CurrentId,index+(action==3?-1:2)):await binding.MoveAsync(entries,index,action==3?-1:1);
            }
            OnHierarchyUi(()=> {binding.Report(result,language);RefreshEntries(index);});
        }
        catch(OperationCanceledException) { }
        catch(ObjectDisposedException) { }
        finally {activeDialog=null;OnHierarchyUi(()=>{pendingAction=false;UpdateButtons();});}
    }
    protected override void Dispose(bool disposing)
    { if(disposing){activeDialog?.Close();hierarchyTypes?.Dispose();} base.Dispose(disposing); }
    private void ActLegacy(int action)
    {
        var entries=read().ToList(); int index=list.SelectedIndex;
        if(action==0||action==1)
        {
            if(action==1&&(index<0||index>=entries.Count)||action==0&&entries.Count>=LauncherSettings.MaximumEntries)return;
            using var dialog=new LauncherEntryForm(action==0?null:entries[index],language,style,dark,cachedEntries:entries);
            if(LauncherDialogs.Show(dialog,FindForm())!=DialogResult.OK||dialog.Result==null)return;
            if(action==0) { entries.Add(dialog.Result); index=entries.Count-1; } else entries[index]=dialog.Result;
        }
        else if(index>=0&&index<entries.Count) { if(action==2)entries.RemoveAt(index); else { int direction=action==3?-1:1; LauncherTargets.Move(entries,index,direction); index=Math.Clamp(index+direction,0,Math.Max(0,entries.Count-1)); } }
        else return;
        save(entries); RefreshEntries(index);
    }
}
