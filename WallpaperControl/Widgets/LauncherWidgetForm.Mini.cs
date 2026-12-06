namespace WallpaperControl;
internal static class LauncherMiniLayout
{
    internal static int Width(LauncherSettings settings,int cells,int workWidth,int dpi)
    {
        float scale=Math.Clamp(dpi,48,768)/96f;int columns=Math.Min(Math.Max(1,cells),Math.Clamp(settings.Columns,2,6));
        return Math.Max(1,Math.Min(columns*LauncherAppearance.CellWidth(settings)+44,(int)(workWidth/scale)));
    }
    internal static Rectangle Available(Rectangle owner,Rectangle workArea)
    {
        var above=new Rectangle(workArea.Left,workArea.Top,workArea.Width,Math.Max(0,owner.Top-workArea.Top-6));
        var below=new Rectangle(workArea.Left,Math.Min(workArea.Bottom,owner.Bottom+6),workArea.Width,Math.Max(0,workArea.Bottom-owner.Bottom-6));
        if(above.Height>=120)return above;if(below.Height>=120)return below;
        var left=new Rectangle(workArea.Left,workArea.Top,Math.Max(0,owner.Left-workArea.Left-6),workArea.Height);
        var right=new Rectangle(Math.Min(workArea.Right,owner.Right+6),workArea.Top,Math.Max(0,workArea.Right-owner.Right-6),workArea.Height);
        if(Math.Max(left.Width,right.Width)>=140)return left.Width>right.Width?left:right;return Rectangle.Empty;
    }
    internal static Point Position(Rectangle anchor,Size size,Rectangle workArea)
    {
        int x=Math.Clamp(anchor.Left+(anchor.Width-size.Width)/2,workArea.Left,Math.Max(workArea.Left,workArea.Right-size.Width));
        int above=anchor.Top-size.Height-6,below=anchor.Bottom+6;
        int y=above>=workArea.Top?above:below+size.Height<=workArea.Bottom?below:Math.Clamp(above,workArea.Top,Math.Max(workArea.Top,workArea.Bottom-size.Height));
        return new(x,Math.Clamp(y,workArea.Top,Math.Max(workArea.Top,workArea.Bottom-size.Height)));
    }
}
internal sealed partial class LauncherWidgetForm
{
    private readonly LauncherWidgetForm? popupOwner;
    private readonly Guid? miniAnchor;
    private LauncherWidgetForm? mini;
    private LauncherWidgetForm? dragSource,dragTarget;
    private bool structuralPending,refreshingFamily;
    private readonly System.Windows.Forms.Timer miniGuard=new(){Interval=40};
    private IntPtr foregroundAtOpen;
    private bool pointerWasDown;
    private Guid? requestedManagerContainer;
    private bool IsMini=>popupOwner!=null;
    private LauncherWidgetForm FamilyRoot=>popupOwner??this;
    private bool CanNavigateBack=>navigation!=null&&(IsMini?navigation.CurrentId!=miniAnchor:!navigation.IsRoot);
    internal LauncherWidgetForm? MiniForChecks=>mini;
    internal Guid? ManagerContainerId=>requestedManagerContainer??CurrentContainerId;
    private void ConnectPopupLifetime()
    {
        if(!IsMini&&settings.Binding is {} binding)binding.Context.Changed+=FamilyChanged;
        miniGuard.Tick+=(_,_)=>CheckMiniDismissal(Cursor.Position,(Control.MouseButtons&(MouseButtons.Left|MouseButtons.Right))!=0,(GetAsyncKeyState(0x1B)&0x8000)!=0,Foreground());
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    private static IntPtr Foreground()=>GetForegroundWindow();
    private void FamilyChanged(LauncherContextNotice notice)
    {
        if(disposed||!IsHandleCreated)return;
        try{BeginInvoke((Action)(()=>{if(disposed||settings.Binding is not {} binding)return;var current=binding.Context.ProjectWidget(binding.WidgetId);if(!current.Enabled||current.Binding?.Editable!=true)CloseMini();else if(!refreshingFamily){refreshingFamily=true;try{Apply(current,language);}finally{refreshingFamily=false;}}}));}catch(InvalidOperationException){}
    }
    private Rectangle CellScreenBounds(Guid folder)
    {
        var rect=cells.FirstOrDefault(c=>c.Entry?.Id==folder).Bounds;if(rect==RectangleF.Empty)return new(Location,new Size(1,1));
        var top=ToScreenPoint(new(rect.Left,rect.Top));return new(top,new Size((int)Math.Ceiling(rect.Width*viewport.Scale),(int)Math.Ceiling(rect.Height*viewport.Scale)));
    }
    private Point ToScreenPoint(PointF logical)=>PointToScreen(new((int)Math.Round(logical.X*viewport.Scale),(int)Math.Round(logical.Y*viewport.Scale)));
    private PointF FromScreenPoint(Point screen){var physical=PointToClient(screen);return new(physical.X/viewport.Scale,physical.Y/viewport.Scale);}
    private LauncherWidgetForm? SurfaceAt(Point screen)
    {
        if(mini is {IsDisposed:false,Visible:true} popup&&popup.RectangleToScreen(popup.ClientRectangle).Contains(screen))return popup;
        return !disposed&&RectangleToScreen(ClientRectangle).Contains(screen)?this:null;
    }
    private void OpenMini(Guid id)
    {
        if(IsMini||navigation?.Current?.Items.OfType<FolderLauncherItem>().Any(f=>f.Id==id)!=true||structuralPending)return;
        if(mini?.miniAnchor==id){CloseMini();return;}CloseMini();var anchor=CellScreenBounds(id);if(LauncherMiniLayout.Available(RectangleToScreen(ClientRectangle),Screen.FromRectangle(anchor).WorkingArea).IsEmpty){tooltip.Show(Localization.Get("LauncherMiniNoSpace",language),this,10,10,4000);return;}var projected=ScopedBinding!.Context.ProjectWidget(ScopedBinding.WidgetId);
        var popup=new LauncherWidgetForm(projected,language,_=>{},_=>throw new InvalidOperationException("Popup uses central container operations"),()=>{if(mini==null)return;requestedManagerContainer=mini.CurrentContainerId;structuralPending=true;try{manage();}finally{structuralPending=false;requestedManagerContainer=null;}},popupOwner:this,popupFolder:id);
        popup.FolderEditorForChecks=FolderEditorForChecks;popup.FolderRemovalForChecks=FolderRemovalForChecks;popup.EntryEditorForChecks=EntryEditorForChecks;
        mini=popup;popup.TopMost=true;popup.ApplyTheme(dark);popup.Show();popup.PositionMini();foregroundAtOpen=Foreground();pointerWasDown=(Control.MouseButtons&(MouseButtons.Left|MouseButtons.Right))!=0;miniGuard.Start();
    }
    private void PositionMini(){if(!IsMini||miniAnchor is not Guid anchor||disposed||FamilyRoot.dragSource!=null)return;var rect=FamilyRoot.CellScreenBounds(anchor);var area=LauncherMiniLayout.Available(FamilyRoot.RectangleToScreen(FamilyRoot.ClientRectangle),Screen.FromRectangle(rect).WorkingArea);if(area.IsEmpty){FamilyRoot.CloseMini();return;}Location=LauncherMiniLayout.Position(rect,Size,area);}
    private Rectangle MiniAvailableArea(){var rect=FamilyRoot.CellScreenBounds(miniAnchor??Guid.Empty);return LauncherMiniLayout.Available(FamilyRoot.RectangleToScreen(FamilyRoot.ClientRectangle),Screen.FromRectangle(rect).WorkingArea);}
    private void SyncMini()
    {
        if(IsMini||mini is not {} popup||popup.disposed)return;
        var binding=ScopedBinding;var widget=binding?.Context.Widgets.FirstOrDefault(w=>w.Id==binding.WidgetId);
        if(disposed||widget==null||!widget.Enabled||popup.miniAnchor is not Guid anchor||LauncherOperations.Locate(widget,anchor)?.Item is not FolderLauncherItem){CloseMini();return;}
        popup.Apply(binding!.Context.ProjectWidget(binding.WidgetId),language);popup.ApplyTheme(dark);
    }
    private void CheckMiniDismissal(Point screen,bool down,bool escape,IntPtr foreground)
    {
        if(mini==null)return;bool click=down&&!pointerWasDown;pointerWasDown=down;
        if(structuralPending||dragSource!=null||entryActionPending||mini.entryActionPending||menu.Visible||mini.menu.Visible||newTypes?.Visible==true||mini.newTypes?.Visible==true)return;
        if(escape||click&&SurfaceAt(screen)==null||foreground!=foregroundAtOpen&&foreground!=Handle&&foreground!=mini.Handle)CloseMini();
    }
    private void CloseMini()
    {
        if(IsMini){FamilyRoot.CloseMini();return;}var popup=mini;mini=null;miniGuard.Stop();if(popup==null)return;
        if(dragSource!=null)dragSource.CancelInternalPointer();popup.Close();popup.Dispose();
    }
    private void DisposePopupLifetime()
    {
        if(!IsMini&&settings.Binding is {} binding)binding.Context.Changed-=FamilyChanged;
        if(IsMini){if(ReferenceEquals(FamilyRoot.mini,this)){FamilyRoot.mini=null;FamilyRoot.miniGuard.Stop();}}
        else CloseMini();miniGuard.Dispose();
    }
}
