namespace WallpaperControl;
internal sealed partial class LauncherEntryList
{
    private LauncherNavigation? listNavigation;
    private readonly Button back=new(){Text="‹",AutoSize=true};
    private readonly Label containerName=new(){AutoSize=true};
    private ContextMenuStrip? hierarchyTypes;
    internal void SelectContainer(Guid id){EnsureNavigation();if(listNavigation?.Select(id)==true)RefreshEntries();}
    private void EnsureNavigation(){if(launcherContext!=null&&selectedWidgetId is Guid id)listNavigation??=new(launcherContext,id);listNavigation?.Repair();}
    private IEnumerable<LauncherEntry> HierarchyEntries(){EnsureNavigation();back.Parent!.Visible=listNavigation!=null;back.Visible=containerName.Visible=listNavigation!=null;back.Enabled=listNavigation?.ParentId!=null;containerName.Text=listNavigation?.Title??"";return listNavigation?.Entries??read();}
    private void InitializeHierarchy()
    {
        var header=new FlowLayoutPanel{Dock=DockStyle.Top,Height=35,WrapContents=false};header.Controls.AddRange([back,containerName]);Controls.Add(header);back.Click+=(_,_)=>{if(listNavigation?.Back()==true)RefreshEntries();};
        list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=24;list.DrawItem+=(_,e)=>{e.DrawBackground();if(e.Index>=0&&e.Index<list.Items.Count&&list.Items[e.Index] is LauncherEntry entry){using var brush=new SolidBrush(e.ForeColor);e.Graphics.DrawString((entry.Folder!=null?"▰  ":entry.Multi!=null?"»  ":"↗  ")+entry.Name,e.Font??Font,brush,e.Bounds);}e.DrawFocusRectangle();};
        list.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Back&&listNavigation?.Back()==true){RefreshEntries();e.Handled=true;}else if(e.KeyCode==Keys.Enter&&list.SelectedItem is LauncherEntry {Folder:not null} selected){listNavigation?.Open(selected.Id);RefreshEntries();e.Handled=true;}};
    }
    private void OnHierarchyUi(Action action){if(IsDisposed)return;if(InvokeRequired){try{BeginInvoke((Action)(()=>{if(!IsDisposed)action();}));}catch(InvalidOperationException){}}else action();}
    private void ActHierarchy(int action)
    {
        if(pendingAction||Projection.Binding?.Editable!=true)return;var selected=list.SelectedItem as LauncherEntry;var binding=Projection.Binding! with {ContainerId=listNavigation?.CurrentId};
        if(action==0){hierarchyTypes?.Dispose();hierarchyTypes=LauncherFolderUi.Types(language,dark,()=>ActSingleAdd(),async()=>await FolderEdit(null,binding),async()=>await MultiEdit(null,binding));hierarchyTypes.Show(actions[0],new Point(0,actions[0].Height));return;}
        if(selected?.Multi is {} multi)
        {
            if(action==1)_=MultiEdit(multi,binding);else if(action==2)_=MultiRemove(multi,binding);else {int index=list.SelectedIndex;binding.Context.ObserveUiOperation(binding.Context.MoveTreeAsync(binding.WidgetId,binding.Version,listNavigation!.CurrentId,selected.Id,listNavigation.CurrentId,index+(action==3?-1:2)),language);}return;
        }
        if(selected?.Folder is not {} folder)return;
        if(action==1)_=FolderEdit(folder,binding);
        else if(action==2)_=FolderRemove(folder,binding);
        else {int index=list.SelectedIndex;int target=index+(action==3?-1:2);if(target>=0&&target<=list.Items.Count)binding.Context.ObserveUiOperation(binding.Context.MoveTreeAsync(binding.WidgetId,binding.Version,listNavigation!.CurrentId,selected.Id,listNavigation.CurrentId,target),language);}
    }
    private async Task MultiEdit(MultiLauncherItem? multi,LauncherUiBinding binding){pendingAction=true;UpdateButtons();try{var result=await LauncherMultiUi.EditAsync(binding,multi,language,style,dark,FindForm()??(IWin32Window)this);if(result!=null)OnHierarchyUi(()=>{binding.Report(result,language);RefreshEntries();});}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{OnHierarchyUi(()=>{pendingAction=false;UpdateButtons();});}}
    private async Task MultiRemove(MultiLauncherItem multi,LauncherUiBinding binding){pendingAction=true;UpdateButtons();try{var result=await LauncherMultiUi.RemoveAsync(binding,multi,language,FindForm()??(IWin32Window)this);if(result!=null)OnHierarchyUi(()=>{binding.Report(result,language);RefreshEntries();});}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{OnHierarchyUi(()=>{pendingAction=false;UpdateButtons();});}}
    private async Task FolderEdit(FolderLauncherItem? folder,LauncherUiBinding binding){pendingAction=true;UpdateButtons();try{var result=await LauncherFolderUi.EditAsync(binding,folder,language,style,dark,(IWin32Window?)FindForm()??this);if(result!=null)OnHierarchyUi(()=>{binding.Report(result,language);RefreshEntries();});}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{OnHierarchyUi(()=>{pendingAction=false;UpdateButtons();});}}
    private async Task FolderRemove(FolderLauncherItem folder,LauncherUiBinding binding){pendingAction=true;UpdateButtons();try{var result=await LauncherFolderUi.RemoveAsync(binding,folder,language,(IWin32Window?)FindForm()??this,style:style,dark:dark);if(result!=null)OnHierarchyUi(()=>{binding.Report(result,language);RefreshEntries();});}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{OnHierarchyUi(()=>{pendingAction=false;UpdateButtons();});}}
    private async void ActSingleAdd(){if(pendingAction||Projection.Binding is not {} binding)return;binding=binding with {ContainerId=listNavigation?.CurrentId};pendingAction=true;UpdateButtons();try{using var dialog=new LauncherEntryForm(null,language,style,dark,cachedEntries:HierarchyEntries(),draftSession:binding.Context.CreateDraft());activeDialog=dialog;if(LauncherDialogs.Show(dialog,FindForm(),Projection.Binding)!=DialogResult.OK||dialog.Result==null)return;var result=await binding.AddAsync(dialog.Result);OnHierarchyUi(()=>{binding.Report(result,language);RefreshEntries();});}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{activeDialog=null;OnHierarchyUi(()=>{pendingAction=false;UpdateButtons();});}}
}
