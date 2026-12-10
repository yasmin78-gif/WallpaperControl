using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
namespace WallpaperControl;
internal sealed partial class LauncherWidgetForm
{
    private readonly LauncherNavigation? navigation;
    private ContextMenuStrip? newTypes;
    private LauncherInternalDrag? itemPointer;
    private PointF pointerPoint;
    private Point pointerScreen;
    private float? navigationRestoreOffset;
    private readonly System.Windows.Forms.Timer internalTimer=new(){Interval=LauncherInternalDrag.TickMilliseconds};
    private int HeaderHeight=>IsMini||navigation?.IsRoot==false?54:LauncherAppearance.HeaderHeight(settings);
    private LauncherUiBinding? ScopedBinding=>settings.Binding is {} binding?binding.Context.ProjectWidget(binding.WidgetId).Binding is {} current?current with {ContainerId=navigation?.CurrentId??binding.WidgetId}:null:null;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<FolderLauncherItem?,FolderLauncherItem?>? FolderEditorForChecks {get;set;}
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<FolderLauncherItem,bool>? FolderRemovalForChecks {get;set;}
    internal Guid? CurrentContainerId=>navigation?.CurrentId;
    internal void SelectContainer(Guid id){if(navigation?.Select(id)==true){RefreshTree();Render();}}
    private void RefreshTree(){if(navigation==null)return;var before=navigation.CurrentId;navigation.Repair();if(before!=navigation.CurrentId)navigationRestoreOffset=navigation.Offset;settings.Entries=navigation.Entries;}
    private void NavigateFolder(Guid id){if(navigation==null)return;OpenMini(id);}
    private void NavigateBack(){if(navigation==null||!CanNavigateBack)return;if(IsMini){CloseBranch();return;}navigation.SaveOffset(viewport.ScrollOffset);if(navigation.Back()){navigationRestoreOffset=navigation.Offset;RefreshTree();Render();}}
    private void ShowNewTypes(){if(ScopedBinding==null){Add(null);return;}newTypes?.Dispose();newTypes=LauncherFolderUi.Types(language,dark,()=>Add(null),async()=>await EditFolderAsync(null),async()=>await EditMultiAsync(null));newTypes.Show(Cursor.Position);}
    private async Task EditFolderAsync(FolderLauncherItem? folder){var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;entryActionPending=true;try{var result=await LauncherFolderUi.EditAsync(binding,folder,language,settings.Style,dark,this,FolderEditorForChecks);if(result!=null)CompleteTreeOperation(binding,result);}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{entryActionPending=false;}}
    private async Task DuplicateFolderAsync(FolderLauncherItem folder){var binding=ScopedBinding;if(binding?.Editable!=true||FamilyRoot.structuralPending)return;FamilyRoot.structuralPending=true;try{var result=await binding.Context.DuplicateFolderAsync(binding.WidgetId,binding.Version,folder);CompleteTreeOperation(binding,result);}finally{FamilyRoot.structuralPending=false;}}
    private async Task RemoveFolderAsync(FolderLauncherItem folder){var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;entryActionPending=true;try{var result=await LauncherFolderUi.RemoveAsync(binding,folder,language,this,FolderRemovalForChecks,MiniRemovalForChecks,settings.Style,dark);if(result!=null)CompleteTreeOperation(binding,result);}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{entryActionPending=false;}}
    private void CompleteTreeOperation(LauncherUiBinding binding,LauncherCommitResult result)
    {
        void Complete(){if(disposed)return;binding.Report(result,language);RefreshTree();Render();}
        if(disposed)return;if(InvokeRequired){try{BeginInvoke((Action)Complete);}catch(InvalidOperationException){}}else Complete();
    }
    private IEnumerable<LauncherEntry> IconEntries()
    {
        IEnumerable<LauncherEntry> Jobs(MultiLauncherItem multi)=>multi.Jobs.Take(4).Select(j=>new LauncherEntry(j.Id,j.Name??"",j.LaunchTarget.Target,CustomIcon:j.LaunchTarget.CustomIcon,Favicon:j.LaunchTarget.Favicon,FaviconFor:j.LaunchTarget.FaviconFor));
        foreach(var entry in settings.Entries)
        {
            yield return entry;if(entry.Multi is {} multi)foreach(var job in Jobs(multi))yield return job;
            if(entry.Folder is {} folder)foreach(var child in folder.Content.Items.Take(4)){if(child is SingleLauncherItem single)yield return LauncherAggregateContext.ToEntry(single);else if(child is MultiLauncherItem nested){if(nested.CustomIcon!=null)yield return new(nested.Id,nested.Name,"",CustomIcon:nested.CustomIcon);foreach(var job in Jobs(nested))yield return job;}}
        }
    }
    private void DrawFolder(Graphics g,FolderLauncherItem folder,RectangleF bounds,int size,Color accent)
    {
        float x=bounds.X+(CellWidth-size)/2f,y=bounds.Y+6;using var gold=new SolidBrush(Color.FromArgb(240,207,158,51));using var rim=new Pen(accent,1);
        g.FillRectangle(gold,x,y+size*.22f,size,size*.72f);g.FillRectangle(gold,x,y,size*.45f,size*.3f);g.DrawRectangle(rim,x,y+size*.22f,size,size*.72f);
        if(folder.CustomIcon is {} own&&icons.TryGetValue(own,out var image))g.DrawImage(image,x+size*.15f,y+size*.25f,size*.72f,size*.65f);
        else {int n=0;foreach(var child in folder.Content.Items.Take(4)){float tx=x+size*.12f+(n%2)*size*.4f,ty=y+size*.28f+(n/2)*size*.3f;float small=size*.28f;if(child is MultiLauncherItem multi)LauncherMultiIcons.Draw(g,multi,new(tx,ty,small,small),CachedIcon);else if(child is SingleLauncherItem single&&IconKey(LauncherAggregateContext.ToEntry(single)) is {} key&&icons.TryGetValue(key,out var icon))g.DrawImage(icon,tx,ty,small,small);else {using var brush=new SolidBrush(child is FolderLauncherItem?Color.Khaki:accent);g.FillRectangle(brush,tx,ty,small,small);}n++;}}
    }
    private void BeginInternalPointer(LauncherEntry entry,PointF p)
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending||FamilyRoot.structuralPending)return;if(activeDragSource!=null)activeDragSource.CancelInternalPointer();itemPointer=new(entry.Id,navigation!.CurrentId,binding.Version!,p);activeDragSource=this;dragLabel=entry.Name;dragFingerprint=LauncherOperations.Fingerprint(LauncherOperations.Locate(navigation.Widget!,entry.Id)!.Value.Item);dragSession=Guid.NewGuid();FamilyRoot.dragSource=this;FamilyRoot.dragTarget=this;pointerPoint=p;pointerScreen=ToScreenPoint(p);Capture=true;internalTimer.Tick-=InternalTick;internalTimer.Tick+=InternalTick;internalTimer.Start();
    }
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    private void InternalTick(object? sender,EventArgs e){if(itemPointer==null)return;if(oleDragging)pointerScreen=Cursor.Position;if((GetAsyncKeyState(0x1B)&0x8000)!=0){CancelInternalPointer();return;}if(itemPointer.Dragging&&FamilyRoot.dragTarget is {} target){var targetPoint=target.FromScreenPoint(pointerScreen);int scroll=LauncherInternalDrag.ScrollDelta(targetPoint,target.viewport.ContentBounds,target.viewport.CanScroll);if(scroll!=0&&target.viewport.SetOffset(target.viewport.ScrollOffset+scroll))target.Render();}MoveInternalPointer(FromScreenPoint(pointerScreen));}
    private void MoveInternalPointer(PointF p)
    {
        if(itemPointer==null||navigation?.Widget is not {} w)return;pointerPoint=p;if(navigation.CurrentId!=itemPointer.ContainerId||LauncherOperations.Locate(w,itemPointer.SourceId) is not {} found||LauncherOperations.Fingerprint(found.Item)!=dragFingerprint){CancelInternalPointer();return;}
        var screen=ToScreenPoint(p);pointerScreen=screen;var previousTarget=FamilyRoot.dragTarget;var target=oleTarget??AcrossSurfaceAt(screen);FamilyRoot.dragTarget=target;if(previousTarget!=null&&!ReferenceEquals(previousTarget,target)&&!previousTarget.disposed)previousTarget.Render();if(target!=null){target.FamilyRoot.dragSource=this;target.FamilyRoot.dragTarget=target;}copyDrag=dragKeyOverride??((ModifierKeys&Keys.Control)!=0);
        if(target==null){itemPointer.Update(new(-100,-100),Environment.TickCount64,w,[],RectangleF.Empty,null);}
        else {var local=target.FromScreenPoint(screen);itemPointer.Update(local,Environment.TickCount64,target.navigation!.Widget!,target.cells,target.viewport.ContentBounds,target.CanNavigateBack?target.navigation?.ParentId:null,target.navigation?.CurrentId,target.navigation?.Widget==null?null:w);}
        dragRunningBlocked=false;
        if(target!=null&&itemPointer.Dragging){
            if(target.navigation?.Widget is {} tw&&w.Id==tw.Id&&LauncherOperations.Locate(w,itemPointer.SourceId)?.Item is FolderLauncherItem&&LauncherOperations.PathTo(tw,itemPointer.Target.ContainerId).Contains(itemPointer.SourceId))itemPointer.Invalidate();
            if(!copyDrag&&target.settings.Binding?.WidgetId!=settings.Binding?.WidgetId&&settings.Binding!.Context.MultiRunner.OwnerBusy(w.Id)){dragRunningBlocked=true;itemPointer.Invalidate();}
            if(itemPointer.Target.Kind==LauncherDropKind.IntoFolder&&itemPointer.Target.TargetId is {} folder){if(hoverFolder!=folder||!ReferenceEquals(hoverSurface,target)){hoverFolder=folder;hoverSurface=target;hoverSince=Environment.TickCount64;}else if(Environment.TickCount64-hoverSince>=LauncherInternalDrag.DwellMilliseconds&&target.mini==null)target.OpenMini(folder);}else{hoverFolder=null;hoverSurface=null;}
        }
        if(itemPointer.Dragging){tooltip.Hide(this);Cursor=target==null||itemPointer.Target.Kind is LauncherDropKind.Invalid or LauncherDropKind.None?Cursors.No:copyDrag?Cursors.Cross:Cursors.SizeAll;}Render();if(target!=null&&!ReferenceEquals(target,this))target.Render();if(dragRunningBlocked)tooltip.Show(Localization.Get("LauncherDragRunning",language),this,12,12,4000);
    }

    private void CancelInternalPointer(){ClearGlobalDrag();if(disposed){itemPointer=null;return;}itemPointer=null;internalTimer.Stop();FamilyRoot.dragSource=null;FamilyRoot.dragTarget=null;if(Capture)Capture=false;hover=null;tooltip.Hide(this);if(!disposed)Render();if(!FamilyRoot.disposed)FamilyRoot.SyncMini();}
    private void EndInternalPointer()
    {
        var pointer=itemPointer;if(pointer==null)return;var destination=FamilyRoot.dragTarget;var destinationRoot=destination?.FamilyRoot;bool copy=copyDrag;var session=dragSession;var fingerprint=dragFingerprint;var binding=ScopedBinding;var hit=cells.FirstOrDefault(c=>c.Bounds.Contains(pointerPoint));ResetPointerAfterModal();
        if(binding==null)return;if(!pointer.Dragging){if(hit.Entry?.Id==pointer.SourceId){if(hit.Entry.Folder!=null)NavigateFolder(hit.Entry.Id);else Start(hit.Entry);}return;}
        var target=pointer.Target;
        LauncherTreeDrop Request(string? folderName)
        {
            var cell=destination?.cells.FirstOrDefault(c=>c.Entry?.Id==target.TargetId);bool after=cell.HasValue&&target.Kind==LauncherDropKind.Reorder&&target.Bounds.Left>=cell.Value.Bounds.Right-1;
            return new(session,binding.WidgetId,pointer.ContainerId,pointer.SourceId,fingerprint,destination?.settings.Binding?.WidgetId??binding.WidgetId,target.ContainerId,target.Kind==LauncherDropKind.Reorder||target.Kind==LauncherDropKind.Combine?target.TargetId:null,after,copy,folderName!=null,folderName??"");
        }
        async Task<LauncherCommitResult> Drop()
        {
            FamilyRoot.structuralPending=true;if(destinationRoot!=null)destinationRoot.structuralPending=true;
            using var targetDialogScope=target.Kind==LauncherDropKind.Combine&&destinationRoot!=null?LauncherDialogs.Begin(null,destinationRoot.ScopedBinding):null;
            try
            {
                LauncherCommitResult result;
                if(target.Kind==LauncherDropKind.Combine){FolderLauncherItem? folder;if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&FolderEditorForChecks!=null)folder=FolderEditorForChecks(null);else {using var dialog=new LauncherFolderForm(null,binding.Context.CreateDraft(),language,settings.Style,dark);folder=LauncherDialogs.Show(dialog,this,binding)==DialogResult.OK?dialog.Result:null;}if(folder==null)return new(LauncherCommitStatus.Unchanged);result=await binding.Context.DropTreeAsync(Request(folder.Name));}
                else result=await binding.Context.DropTreeAsync(Request(null));
                return result;
            }
            finally {if(destinationRoot!=null)destinationRoot.structuralPending=false;void Complete(){FamilyRoot.structuralPending=false;ResetPointerAfterModal();if(!FamilyRoot.disposed&&FamilyRoot.settings.Binding is {} current)FamilyRoot.Apply(current.Context.ProjectWidget(current.WidgetId),language);}var host=FamilyRoot;if(host.disposed){host.structuralPending=false;}else if(host.InvokeRequired){try{host.BeginInvoke((Action)Complete);}catch(InvalidOperationException){host.structuralPending=false;}}else Complete();}
        }
        if(target.Kind is LauncherDropKind.Combine or LauncherDropKind.Reorder or LauncherDropKind.IntoFolder or LauncherDropKind.ToParent)binding.Context.ObserveUiOperation(Drop(),language);
    }
    private void ResetPointerAfterModal(){ClearGlobalDrag();if(disposed){FamilyRoot.dragSource=null;FamilyRoot.dragTarget=null;return;}itemPointer=null;internalTimer.Stop();FamilyRoot.dragSource=null;FamilyRoot.dragTarget=null;thumbDragging=false;hover=null;tooltip.Hide(this);if(Capture)Capture=false;if(!disposed)Render();if(!FamilyRoot.disposed)FamilyRoot.SyncMini();}

    protected override bool ProcessCmdKey(ref Message msg,Keys keyData){if(keyData==Keys.Escape&&activeDragSource is {} globalSource){globalSource.CancelInternalPointer();return true;}if(keyData==Keys.Escape){if((msg.LParam.ToInt64()&(1L<<30))!=0)return true;FamilyRoot.escapeWasDown=true;if(FamilyRoot.dragSource is {} source)source.CancelInternalPointer();else if(FamilyRoot.mini!=null||FamilyRoot.pendingMiniOpen!=null)FamilyRoot.CloseDeepestMini();else return base.ProcessCmdKey(ref msg,keyData);return true;}if((keyData==Keys.Back||keyData==(Keys.Alt|Keys.Left))&&CanNavigateBack){NavigateBack();return true;}return base.ProcessCmdKey(ref msg,keyData);}
    private void DrawInternalFeedback(Graphics g,Color accent)
    {
        var feedback=ReferenceEquals(activeDragSource?.FamilyRoot.dragTarget,this)?activeDragSource.itemPointer:null;if(feedback?.Dragging!=true)return;var target=feedback.Target;DrawDragBadge(g,accent);using var pen=new Pen(target.Kind==LauncherDropKind.Invalid?Color.IndianRed:accent,3);var source=cells.FirstOrDefault(c=>c.Entry?.Id==feedback.SourceId);var clipped=g.Save();g.SetClip(viewport.ContentBounds);if(source.Bounds!=RectangleF.Empty){using var shade=new SolidBrush(Color.FromArgb(100,accent));g.FillRectangle(shade,source.Bounds);}g.Restore(clipped);var targetClip=g.Save();if(target.Kind!=LauncherDropKind.ToParent)g.SetClip(viewport.ContentBounds);
        if(target.Kind==LauncherDropKind.Reorder)g.DrawLine(pen,target.Bounds.Left,target.Bounds.Top,target.Bounds.Left,target.Bounds.Bottom);
        else if(target.Kind!=LauncherDropKind.None){pen.DashStyle=target.Kind==LauncherDropKind.WaitingForFolder?DashStyle.Dot:DashStyle.Solid;g.DrawRectangle(pen,target.Bounds.X+2,target.Bounds.Y+2,Math.Max(1,target.Bounds.Width-4),Math.Max(1,target.Bounds.Height-4));if(target.Kind==LauncherDropKind.Combine){using var font=new Font("Segoe UI",16,FontStyle.Bold,GraphicsUnit.Pixel);using var brush=new SolidBrush(accent);g.DrawString("+",font,brush,target.Bounds.Left+3,target.Bounds.Top+3);}}g.Restore(targetClip);
    }
}
