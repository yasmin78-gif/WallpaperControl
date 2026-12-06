using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
namespace WallpaperControl;
internal sealed partial class LauncherWidgetForm
{
    private readonly LauncherNavigation? navigation;
    private ContextMenuStrip? newTypes;
    private LauncherInternalDrag? itemPointer;
    private PointF pointerPoint;
    private float? navigationRestoreOffset;
    private readonly System.Windows.Forms.Timer internalTimer=new(){Interval=LauncherInternalDrag.TickMilliseconds};
    private int HeaderHeight=>navigation?.IsRoot==false?54:LauncherAppearance.HeaderHeight(settings);
    private LauncherUiBinding? ScopedBinding=>settings.Binding is {} binding?binding with {ContainerId=navigation?.CurrentId??binding.WidgetId}:null;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<FolderLauncherItem?,FolderLauncherItem?>? FolderEditorForChecks {get;set;}
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<FolderLauncherItem,bool>? FolderRemovalForChecks {get;set;}
    internal Guid? CurrentContainerId=>navigation?.CurrentId;
    internal void SelectContainer(Guid id){if(navigation?.Select(id)==true){RefreshTree();Render();}}
    private void RefreshTree(){if(navigation==null)return;var before=navigation.CurrentId;navigation.Repair();if(before!=navigation.CurrentId)navigationRestoreOffset=navigation.Offset;settings.Entries=navigation.Entries;}
    private void NavigateFolder(Guid id){if(navigation==null)return;navigation.SaveOffset(viewport.ScrollOffset);if(navigation.Open(id)){navigationRestoreOffset=navigation.Offset;RefreshTree();Render();}}
    private void NavigateBack(){if(navigation==null)return;navigation.SaveOffset(viewport.ScrollOffset);if(navigation.Back()){navigationRestoreOffset=navigation.Offset;RefreshTree();Render();}}
    private void ShowNewTypes(){if(ScopedBinding==null){Add(null);return;}newTypes?.Dispose();newTypes=LauncherFolderUi.Types(language,dark,()=>Add(null),async()=>await EditFolderAsync(null));newTypes.Show(Cursor.Position);}
    private async Task EditFolderAsync(FolderLauncherItem? folder){var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;entryActionPending=true;try{var result=await LauncherFolderUi.EditAsync(binding,folder,language,settings.Style,dark,this,FolderEditorForChecks);if(result!=null)CompleteTreeOperation(binding,result);}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{entryActionPending=false;}}
    private async Task RemoveFolderAsync(FolderLauncherItem folder){var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;entryActionPending=true;try{var result=await LauncherFolderUi.RemoveAsync(binding,folder,language,this,FolderRemovalForChecks);if(result!=null)CompleteTreeOperation(binding,result);}catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{entryActionPending=false;}}
    private void CompleteTreeOperation(LauncherUiBinding binding,LauncherCommitResult result)
    {
        void Complete(){if(disposed)return;binding.Report(result,language);RefreshTree();Render();}
        if(disposed)return;if(InvokeRequired){try{BeginInvoke((Action)Complete);}catch(InvalidOperationException){}}else Complete();
    }
    private IEnumerable<LauncherEntry> IconEntries()=>settings.Entries.Concat(settings.Entries.Where(e=>e.Folder!=null).SelectMany(e=>e.Folder!.Content.Items.Take(4).OfType<SingleLauncherItem>().Select(LauncherAggregateContext.ToEntry)));
    private void DrawFolder(Graphics g,FolderLauncherItem folder,RectangleF bounds,int size,Color accent)
    {
        float x=bounds.X+(CellWidth-size)/2f,y=bounds.Y+6;using var gold=new SolidBrush(Color.FromArgb(240,207,158,51));using var rim=new Pen(accent,1);
        g.FillRectangle(gold,x,y+size*.22f,size,size*.72f);g.FillRectangle(gold,x,y,size*.45f,size*.3f);g.DrawRectangle(rim,x,y+size*.22f,size,size*.72f);
        if(folder.CustomIcon is {} own&&icons.TryGetValue(own,out var image))g.DrawImage(image,x+size*.15f,y+size*.25f,size*.72f,size*.65f);
        else {int n=0;foreach(var child in folder.Content.Items.Take(4)){float tx=x+size*.12f+(n%2)*size*.4f,ty=y+size*.28f+(n/2)*size*.3f;float small=size*.28f;if(child is SingleLauncherItem single&&IconKey(LauncherAggregateContext.ToEntry(single)) is {} key&&icons.TryGetValue(key,out var icon))g.DrawImage(icon,tx,ty,small,small);else {using var brush=new SolidBrush(child is FolderLauncherItem?Color.Khaki:accent);g.FillRectangle(brush,tx,ty,small,small);}n++;}}
    }
    private void BeginInternalPointer(LauncherEntry entry,PointF p)
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;itemPointer=new(entry.Id,navigation!.CurrentId,binding.Version!,p);pointerPoint=p;Capture=true;internalTimer.Tick-=InternalTick;internalTimer.Tick+=InternalTick;internalTimer.Start();
    }
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    private void InternalTick(object? sender,EventArgs e){if(itemPointer==null)return;if((GetAsyncKeyState(0x1B)&0x8000)!=0){CancelInternalPointer();return;}if(itemPointer.Dragging){int scroll=LauncherInternalDrag.ScrollDelta(pointerPoint,viewport.ContentBounds,viewport.CanScroll);if(scroll!=0&&viewport.SetOffset(viewport.ScrollOffset+scroll))Render();}MoveInternalPointer(pointerPoint);}
    private void MoveInternalPointer(PointF p)
    {
        if(itemPointer==null||navigation?.Widget is not {} w)return;pointerPoint=p;if(settings.Binding!.Context.State.Version!=itemPointer.Version||navigation.CurrentId!=itemPointer.ContainerId||LauncherOperations.Locate(w,itemPointer.SourceId)==null){CancelInternalPointer();return;}
        itemPointer.Update(p,Environment.TickCount64,w,cells,viewport.ContentBounds,navigation.ParentId);if(itemPointer.Dragging)tooltip.Hide(this);Render();
    }
    private void CancelInternalPointer(){itemPointer=null;internalTimer.Stop();if(Capture)Capture=false;if(!disposed)Render();}
    private void EndInternalPointer()
    {
        var pointer=itemPointer;if(pointer==null)return;var binding=ScopedBinding;var hit=cells.FirstOrDefault(c=>c.Bounds.Contains(pointerPoint));itemPointer=null;internalTimer.Stop();Capture=false;Render();
        if(binding==null)return;if(!pointer.Dragging){if(hit.Entry?.Id==pointer.SourceId){if(hit.Entry.Folder!=null)NavigateFolder(hit.Entry.Id);else Start(hit.Entry);}return;}
        var target=pointer.Target;
        async Task<LauncherCommitResult> Drop()
        {
            if(target.Kind==LauncherDropKind.Combine){FolderLauncherItem? folder;if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&FolderEditorForChecks!=null)folder=FolderEditorForChecks(null);else {using var dialog=new LauncherFolderForm(null,binding.Context.CreateDraft(),language,settings.Style,dark);folder=dialog.ShowDialog(this)==DialogResult.OK?dialog.Result:null;}if(folder==null)return new(LauncherCommitStatus.Unchanged);return await binding.Context.CombineAsync(binding.WidgetId,pointer.Version,pointer.ContainerId,pointer.SourceId,target.TargetId!.Value,folder);}
            return await binding.Context.MoveTreeAsync(binding.WidgetId,pointer.Version,pointer.ContainerId,pointer.SourceId,target.ContainerId,target.Index);
        }
        if(target.Kind is LauncherDropKind.Combine or LauncherDropKind.Reorder or LauncherDropKind.IntoFolder or LauncherDropKind.ToParent)binding.Context.ObserveUiOperation(Drop(),language);
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keyData){if(keyData==Keys.Escape&&itemPointer!=null){CancelInternalPointer();return true;}if((keyData==Keys.Back||keyData==(Keys.Alt|Keys.Left))&&navigation?.IsRoot==false){NavigateBack();return true;}return base.ProcessCmdKey(ref msg,keyData);}
    private void DrawInternalFeedback(Graphics g,Color accent)
    {
        if(itemPointer?.Dragging!=true)return;var target=itemPointer.Target;using var pen=new Pen(target.Kind==LauncherDropKind.Invalid?Color.IndianRed:accent,3);var source=cells.FirstOrDefault(c=>c.Entry?.Id==itemPointer.SourceId);var clipped=g.Save();g.SetClip(viewport.ContentBounds);if(source.Bounds!=RectangleF.Empty){using var shade=new SolidBrush(Color.FromArgb(100,accent));g.FillRectangle(shade,source.Bounds);}g.Restore(clipped);var targetClip=g.Save();if(target.Kind!=LauncherDropKind.ToParent)g.SetClip(viewport.ContentBounds);
        if(target.Kind==LauncherDropKind.Reorder)g.DrawLine(pen,target.Bounds.Left,target.Bounds.Top,target.Bounds.Left,target.Bounds.Bottom);
        else if(target.Kind!=LauncherDropKind.None){pen.DashStyle=target.Kind==LauncherDropKind.WaitingForFolder?DashStyle.Dot:DashStyle.Solid;g.DrawRectangle(pen,target.Bounds.X+2,target.Bounds.Y+2,Math.Max(1,target.Bounds.Width-4),Math.Max(1,target.Bounds.Height-4));if(target.Kind==LauncherDropKind.Combine){using var font=new Font("Segoe UI",16,FontStyle.Bold,GraphicsUnit.Pixel);using var brush=new SolidBrush(accent);g.DrawString("+",font,brush,target.Bounds.Left+3,target.Bounds.Top+3);}}g.Restore(targetClip);
    }
}
