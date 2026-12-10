namespace WallpaperControl;
internal sealed partial class LauncherWidgetForm
{
    internal const string InternalDragFormat="WallpaperControl.Launcher.Internal.v2";
    private static LauncherWidgetForm? activeDragSource;
    private LauncherWidgetForm? oleTarget;
    private bool copyDrag,oleDragging,dragRunningBlocked;
    private bool? dragKeyOverride;
    private Guid dragSession;
    private string DragToken=>dragSession.ToString("N");
    private Guid? hoverFolder;private LauncherWidgetForm? hoverSurface;private long hoverSince;
    private string dragFingerprint="",dragLabel="";
    private LauncherWidgetForm? AcrossSurfaceAt(Point screen)=>Application.OpenForms.OfType<LauncherWidgetForm>().Reverse().FirstOrDefault(f=>!f.disposed&&f.Visible&&!f.suspended&&!f.powerSuspended&&f.ScopedBinding?.Editable==true&&ReferenceEquals(f.settings.Binding?.Context,settings.Binding?.Context)&&!LauncherDialogs.IsActive(f)&&f.RectangleToScreen(f.ClientRectangle).Contains(screen));
    private void ClearGlobalDrag()
    {
        if(!ReferenceEquals(activeDragSource,this))return;activeDragSource=null;oleTarget=null;hoverFolder=null;hoverSurface=null;dragRunningBlocked=false;dragKeyOverride=null;Cursor=Cursors.Default;
        foreach(var f in Application.OpenForms.OfType<LauncherWidgetForm>().ToArray()){f.FamilyRoot.dragSource=null;f.FamilyRoot.dragTarget=null;f.FamilyRoot.escapeWasDown=(GetAsyncKeyState(0x1B)&0x8000)!=0;if(!f.disposed)f.Render();}
    }
    private void StartInternalOle()
    {
        if(itemPointer?.Dragging!=true)return;oleDragging=true;Capture=false;
        var data=new DataObject();data.SetData(InternalDragFormat,false,dragSession.ToString("N"));
        QueryContinueDragEventHandler query=(_,e)=>{if(e.EscapePressed||itemPointer==null){e.Action=DragAction.Cancel;CancelInternalPointer();}};
        QueryContinueDrag+=query;
        try{DoDragDrop(data,DragDropEffects.Copy|DragDropEffects.Move);}finally{QueryContinueDrag-=query;oleDragging=false;CancelInternalPointer();}
    }
    private bool HandleInternalOle(DragEventArgs e,bool drop)
    {
        bool offered=false;try{offered=e.Data?.GetDataPresent(InternalDragFormat,false)==true;}catch{}
        if(!offered)return false;
        e.Effect=DragDropEffects.None;var source=activeDragSource;
        string? token=null;try{token=e.Data?.GetData(InternalDragFormat,false) as string;}catch{}
        if(source?.itemPointer==null||token!=source.DragToken||ScopedBinding?.Editable!=true||!ReferenceEquals(source.settings.Binding?.Context,settings.Binding?.Context)||suspended||powerSuspended||LauncherDialogs.IsActive(this))return true;
        FinishMiniOpening();source.oleTarget=this;source.dragKeyOverride=(e.KeyState&8)!=0;
        source.MoveInternalPointer(source.FromScreenPoint(new(e.X,e.Y)));
        var kind=source.itemPointer?.Target.Kind;
        bool valid=kind is LauncherDropKind.Reorder or LauncherDropKind.IntoFolder or LauncherDropKind.ToParent or LauncherDropKind.Combine;
        if(valid){var effect=source.copyDrag?DragDropEffects.Copy:DragDropEffects.Move;if((e.AllowedEffect&effect)!=0)e.Effect=effect;}
        if(drop){if(e.Effect!=DragDropEffects.None)source.EndInternalPointer();else source.CancelInternalPointer();}
        return true;
    }
    private void LeaveInternalOle()
    {
        var source=activeDragSource;if(source==null||!ReferenceEquals(source.oleTarget,this))return;source.oleTarget=null;source.FamilyRoot.dragTarget=null;FamilyRoot.dragTarget=null;Render();
    }
    private void DrawDragBadge(Graphics g,Color accent)
    {
        var source=activeDragSource;if(source?.itemPointer==null)return;
        var p=FromScreenPoint(source.pointerScreen);float x=Math.Clamp(p.X+12,0,Math.Max(0,renderWidth-180)),y=Math.Clamp(p.Y+16,0,Math.Max(0,viewport.LogicalHeight-48));
        string key=source.itemPointer.Target.Kind is LauncherDropKind.Invalid or LauncherDropKind.None?"LauncherDragInvalid":source.copyDrag?"LauncherDragCopy":"LauncherDragMove";
        using var back=new SolidBrush(dark?Color.FromArgb(240,25,38,48):Color.FromArgb(245,245,245));using var ink=new SolidBrush(accent);using var font=new Font("Segoe UI",11,FontStyle.Bold,GraphicsUnit.Pixel);
        g.FillRectangle(back,x,y,178,44);g.DrawString((source.copyDrag?"+ ":"↗ ")+Localization.Get(key,language),font,ink,x+5,y+5);using var format=new StringFormat{Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap};g.DrawString(source.dragLabel,font,ink,new RectangleF(x+5,y+23,168,18),format);
    }
}
