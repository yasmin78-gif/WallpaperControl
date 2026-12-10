namespace WallpaperControl;
internal static class LauncherMiniLayout
{
    internal static int Width(LauncherSettings settings,int cells,int workWidth,int dpi)
    {
        float scale=Math.Clamp(dpi,48,768)/96f;int columns=Math.Min(Math.Max(1,cells),Math.Clamp(settings.Columns,2,6));
        return Math.Max(1,Math.Min(columns*LauncherAppearance.CellWidth(settings)+44,(int)(workWidth/scale)));
    }
    internal static Rectangle Available(Rectangle owner,Rectangle workArea,int dpi=96)
    {
        float scale=Math.Clamp(dpi,48,768)/96f;int gap=(int)Math.Ceiling(6*scale),minWidth=(int)Math.Ceiling(140*scale),minHeight=(int)Math.Ceiling(120*scale);
        var above=new Rectangle(workArea.Left,workArea.Top,workArea.Width,Math.Max(0,owner.Top-workArea.Top-gap));
        var below=new Rectangle(workArea.Left,Math.Min(workArea.Bottom,owner.Bottom+gap),workArea.Width,Math.Max(0,workArea.Bottom-owner.Bottom-gap));
        bool Fits(Rectangle r)=>r.Width>=minWidth&&r.Height>=minHeight;
        if(Fits(above))return above;if(Fits(below))return below;
        var left=new Rectangle(workArea.Left,workArea.Top,Math.Max(0,owner.Left-workArea.Left-gap),workArea.Height);
        var right=new Rectangle(Math.Min(workArea.Right,owner.Right+gap),workArea.Top,Math.Max(0,workArea.Right-owner.Right-gap),workArea.Height);
        if(Fits(left)&&(!Fits(right)||left.Width>right.Width))return left;return Fits(right)?right:Rectangle.Empty;
    }
    internal static Rectangle CascadeArea(Rectangle parent,IReadOnlyList<Rectangle> ancestors,Rectangle workArea,int dpi)
    {
        int gap=(int)Math.Ceiling(6*Math.Clamp(dpi,48,768)/96f),minWidth=(int)Math.Ceiling(140*dpi/96f),minHeight=(int)Math.Ceiling(120*dpi/96f);
        var free=new List<Rectangle>{workArea};
        foreach(var occupied in ancestors)
        {
            var block=occupied;block.Inflate(gap,gap);var next=new List<Rectangle>();
            foreach(var region in free)
            {
                var hit=Rectangle.Intersect(region,block);if(hit.IsEmpty){next.Add(region);continue;}
                if(hit.Left>region.Left)next.Add(Rectangle.FromLTRB(region.Left,region.Top,hit.Left,region.Bottom));
                if(hit.Right<region.Right)next.Add(Rectangle.FromLTRB(hit.Right,region.Top,region.Right,region.Bottom));
                if(hit.Top>region.Top)next.Add(Rectangle.FromLTRB(hit.Left,region.Top,hit.Right,hit.Top));
                if(hit.Bottom<region.Bottom)next.Add(Rectangle.FromLTRB(hit.Left,hit.Bottom,hit.Right,region.Bottom));
            }
            free=next;
        }
        var valid=free.Where(r=>r.Width>=minWidth&&r.Height>=minHeight).ToArray();
        int Priority(Rectangle r)=>r.Left>=parent.Right+gap?0:r.Right<=parent.Left-gap?1:2;
        if(valid.Length>0)return valid.OrderBy(Priority).ThenBy(r=>Math.Abs(Math.Clamp(parent.Top,r.Top,Math.Max(r.Top,r.Bottom-minHeight))-parent.Top)).ThenByDescending(r=>(long)r.Width*r.Height).First();
        // Crowded desktop: keep the root visible; overlap minis only as a last resort.
        return Available(ancestors[^1],workArea,dpi);
    }
    internal static Point CascadePosition(Rectangle anchor,Size size,Rectangle area)
        =>new(Math.Clamp(anchor.Right+6,area.Left,Math.Max(area.Left,area.Right-size.Width)),Math.Clamp(anchor.Top-54,area.Top,Math.Max(area.Top,area.Bottom-size.Height)));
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
    // Each surface owns exactly its next branch; only the root owns family guards.
    private readonly LauncherWidgetForm? popupOwner;
    private readonly Guid? miniAnchor;
    private LauncherWidgetForm? mini;
    private LauncherWidgetForm? dragSource,dragTarget;
    private bool structuralPending,refreshingFamily;
    private readonly System.Windows.Forms.Timer miniGuard=new(){Interval=40};
    private readonly System.Windows.Forms.Timer miniSwitchTimer=new(){Interval=16};
    private Guid? pendingMiniOpen,pendingMiniContainer;
    private IntPtr foregroundAtOpen;
    private bool pointerWasDown,escapeWasDown;
    private Guid? requestedManagerContainer;
    private Point? blankPress;
    private Point blankOwnerLocation;
    private bool blankMoved,suppressBlankMove;
    private bool IsMini=>popupOwner!=null;
    private LauncherWidgetForm FamilyRoot=>popupOwner?.FamilyRoot??this;
    private bool CanNavigateBack=>IsMini?popupOwner!.IsMini:navigation?.IsRoot==false;
    internal LauncherWidgetForm? MiniForChecks=>mini;
    internal Guid? ManagerContainerId=>requestedManagerContainer??CurrentContainerId;
    internal IEnumerable<LauncherWidgetForm> FamilySurfaces { get {for(LauncherWidgetForm? f=FamilyRoot;f!=null;f=f.mini)yield return f;} }
    internal bool MatchesDialogBinding(LauncherUiBinding binding)=>settings.Binding is {} own&&ReferenceEquals(own.Context,binding.Context)&&own.WidgetId==binding.WidgetId;
    internal void DialogCompleted()
    {
        var root=FamilySurfaces.First();root.foregroundAtOpen=Foreground();root.pointerWasDown=(Control.MouseButtons&(MouseButtons.Left|MouseButtons.Right))!=0;root.escapeWasDown=(GetAsyncKeyState(0x1B)&0x8000)!=0;
    }
    private void ConnectPopupLifetime()
    {
        miniSwitchTimer.Tick+=(_,_)=>TryOpenPendingMini();
        if(!IsMini&&settings.Binding is {} binding){binding.Context.Changed+=FamilyChanged;binding.Context.MultiRunner.Changed+=MultiChanged;}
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
    private LauncherWidgetForm? SurfaceAt(Point screen)=>FamilyRoot.FamilySurfaces.Reverse().FirstOrDefault(f=>!f.disposed&&f.Visible&&f.RectangleToScreen(f.ClientRectangle).Contains(screen));
    private void OpenMini(Guid id)
    {
        var root=FamilyRoot;
        if(disposed||suspended||powerSuspended||LauncherDialogs.IsActive(root)||navigation?.Current?.Items.OfType<FolderLauncherItem>().Any(f=>f.Id==id)!=true||root.structuralPending||ScopedBinding is not {} binding)return;
        if(pendingMiniOpen==id){CancelPendingMiniOpen();return;}
        if(mini?.miniAnchor==id){CloseMini();return;}CloseMini();
        if(root.closingMiniAnimations.Count>0&&activeDragSource==null&&root.dragSource==null)
        {
            pendingMiniOpen=id;pendingMiniContainer=CurrentContainerId;miniSwitchTimer.Start();
            root.foregroundAtOpen=Foreground();root.pointerWasDown=(Control.MouseButtons&(MouseButtons.Left|MouseButtons.Right))!=0;root.escapeWasDown=(GetAsyncKeyState(0x1B)&0x8000)!=0;root.miniGuard.Start();
            return;
        }
        if(AreaForChild(id).IsEmpty){tooltip.Show(Localization.Get("LauncherMiniNoSpace",language),this,10,10,4000);return;}
        var popup=new LauncherWidgetForm(binding.Context.ProjectWidget(binding.WidgetId),language,_=>{},_=>throw new InvalidOperationException("Popup uses central container operations"),()=>{if(mini==null)return;root.requestedManagerContainer=mini.CurrentContainerId;root.structuralPending=true;try{root.manage();}finally{root.structuralPending=false;root.requestedManagerContainer=null;}},popupOwner:this,popupFolder:id);
        popup.FolderEditorForChecks=FolderEditorForChecks;popup.FolderRemovalForChecks=FolderRemovalForChecks;popup.EntryEditorForChecks=EntryEditorForChecks;popup.MiniRemovalForChecks=MiniRemovalForChecks;popup.MultiEditorForChecks=MultiEditorForChecks;popup.MultiRemovalForChecks=MultiRemovalForChecks;
        FinishMiniOpening();mini=popup;popup.PrepareMiniOpening();popup.TopMost=true;popup.ApplyTheme(dark);using(var focus=new LauncherMiniFocusScope(popup)){popup.Show();popup.PositionMini();}
        root.foregroundAtOpen=Foreground();root.pointerWasDown=(Control.MouseButtons&(MouseButtons.Left|MouseButtons.Right))!=0;root.escapeWasDown=(GetAsyncKeyState(0x1B)&0x8000)!=0;root.miniGuard.Start();
    }
    private void CancelPendingMiniOpen()
    {
        pendingMiniOpen=null;pendingMiniContainer=null;miniSwitchTimer.Stop();
        if(FamilyRoot.mini==null&&FamilyRoot.pendingMiniOpen==null)FamilyRoot.miniGuard.Stop();
    }
    private void TryOpenPendingMini()
    {
        if(pendingMiniOpen is not Guid id)return;
        var root=FamilyRoot;var binding=ScopedBinding;
        if(disposed||!Visible||suspended||powerSuspended||root.disposed||!root.Visible||root.suspended||root.powerSuspended||pendingMiniContainer!=CurrentContainerId||binding?.Editable!=true||binding.Context.Widgets.FirstOrDefault(w=>w.Id==binding.WidgetId)?.Enabled!=true||navigation?.Current?.Items.OfType<FolderLauncherItem>().Any(f=>f.Id==id)!=true||LauncherDialogs.IsActive(root)||root.structuralPending)
        {CancelPendingMiniOpen();return;}
        if(root.closingMiniAnimations.Count!=0)return;
        CancelPendingMiniOpen();OpenMini(id);
    }
    private Rectangle AreaForChild(Guid anchor)
    {
        var work=Screen.FromRectangle(CellScreenBounds(anchor)).WorkingArea;
        if(!IsMini)return LauncherMiniLayout.Available(RectangleToScreen(ClientRectangle),work,DeviceDpi);
        var ancestors=new List<Rectangle>();for(LauncherWidgetForm? f=this;f!=null;f=f.popupOwner)ancestors.Add(f.RectangleToScreen(f.ClientRectangle));
        return LauncherMiniLayout.CascadeArea(RectangleToScreen(ClientRectangle),ancestors,work,DeviceDpi);
    }
    private void PositionMini()
    {
        if(!IsMini||miniAnchor is not Guid anchor||disposed||activeDragSource!=null)return;
        var area=popupOwner!.AreaForChild(anchor);if(area.IsEmpty){CloseBranch();return;}
        Location=popupOwner.IsMini?LauncherMiniLayout.CascadePosition(popupOwner.CellScreenBounds(anchor),Size,area):LauncherMiniLayout.Position(popupOwner.CellScreenBounds(anchor),Size,area);
    }
    private Rectangle MiniAvailableArea()=>popupOwner?.AreaForChild(miniAnchor??Guid.Empty)??Rectangle.Empty;
    private void SyncMini()
    {
        if(mini is not {} popup||popup.disposed)return;
        var binding=ScopedBinding;var widget=binding?.Context.Widgets.FirstOrDefault(w=>w.Id==binding.WidgetId);
        if(disposed||widget==null||!widget.Enabled||popup.miniAnchor is not Guid anchor||LauncherOperations.Container(widget,navigation!.CurrentId)?.Items.OfType<FolderLauncherItem>().Any(f=>f.Id==anchor)!=true){CloseMini();return;}
        popup.Apply(binding!.Context.ProjectWidget(binding.WidgetId),language);popup.ApplyTheme(dark);
    }
    private void CheckMiniDismissal(Point screen,bool down,bool escape,IntPtr foreground)
    {
        if(mini==null&&pendingMiniOpen==null)return;bool click=down&&!pointerWasDown,escapePressed=escape&&!escapeWasDown;pointerWasDown=down;escapeWasDown=escape;
        var surfaces=FamilySurfaces.ToArray();
        if(LauncherDialogs.IsActive(this)||structuralPending||activeDragSource!=null||dragSource!=null||surfaces.Any(f=>f.entryActionPending||f.resizing||f.thumbDragging||f.blankPress!=null||f.menu.Visible||f.newTypes?.Visible==true))return;
        if(escapePressed){CloseDeepestMini();return;}
        if(click&&SurfaceAt(screen)==null||foreground!=foregroundAtOpen&&!surfaces.Any(f=>f.Handle==foreground))CloseMini();
    }
    private void CloseDeepestMini(){var pending=FamilySurfaces.LastOrDefault(f=>f.pendingMiniOpen!=null);if(pending!=null){pending.CancelPendingMiniOpen();return;}var deepest=FamilySurfaces.Last();if(deepest.IsMini)deepest.CloseBranch();}
    private void CloseBranch()=>popupOwner?.CloseMini();
    private void CloseMini()
    {
        CancelPendingMiniOpen();var root=FamilyRoot;var popup=mini;mini=null;if(popup==null)return;
        if(root.dragSource!=null)root.dragSource.CancelInternalPointer();
        if(!disposed)for(var surface=popup;surface!=null;surface=surface.mini)surface.ShowMiniClosingAnimation(root);
        popup.Close();popup.Dispose();
        if(root.mini==null&&root.pendingMiniOpen==null)root.miniGuard.Stop();
    }
    private bool IsBlankPoint(PointF p)
    {
        if(p.Y<HeaderHeight&&p.X>=renderWidth-40)return false;
        if(resized!=null&&!settings.Locked&&p.X>=renderWidth-24&&p.Y>=viewport.LogicalHeight-24)return false;
        var track=viewport.Track;track.Inflate(7,0);if(viewport.CanScroll&&track.Contains(p))return false;
        return !viewport.ContentBounds.Contains(p)||!cells.Any(c=>c.Bounds.Contains(p));
    }
    private void DisposePopupLifetime()
    {
        if(ReferenceEquals(activeDragSource,this)||ReferenceEquals(activeDragSource?.FamilyRoot.dragTarget,this))activeDragSource?.CancelInternalPointer();
        if(!IsMini&&settings.Binding is {} binding){binding.Context.Changed-=FamilyChanged;binding.Context.MultiRunner.Changed-=MultiChanged;}
        CancelPendingMiniOpen();DisposeMiniAnimations();CloseMini();miniSwitchTimer.Dispose();
        if(IsMini&&ReferenceEquals(popupOwner!.mini,this))popupOwner.mini=null;
        if(FamilyRoot.mini==null)FamilyRoot.miniGuard.Stop();miniGuard.Dispose();
    }
}
