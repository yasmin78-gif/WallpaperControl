using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
namespace WallpaperControl;
internal sealed partial class LauncherWidgetForm : Form
{
    private LauncherSettings settings;
    private readonly List<LauncherEntryForm> activeEditors=[];
    private bool entryActionPending;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<LauncherEntry?,string?,LauncherEntry?>? EntryEditorForChecks { get; set; }
    internal Task AddForChecksAsync(string? target=null)=>AddV2Async(target);
    private string language;
    private bool dark=NotesDialogStyle.ResolveDarkMode(),suspended,powerSuspended,disposed,thumbDragging;
    private readonly WidgetDragHandler drag;
    private readonly ToolTip tooltip=new();
    private readonly ContextMenuStrip menu=new();
    private readonly Action<List<LauncherEntry>> saveEntries;
    private readonly Action manage;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Action? DuplicateWidget {get;set;}
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Action? RemoveWidget {get;set;}
    private CalendarViewport viewport;
    private readonly List<(RectangleF Bounds,LauncherEntry? Entry)> cells=[];
    private readonly Dictionary<string,Bitmap> icons=new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,int> iconResolutions=new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> pending=new(StringComparer.OrdinalIgnoreCase);
    private readonly System.Windows.Forms.Timer iconTimer=new() { Interval=100 };
    private readonly System.Collections.Concurrent.ConcurrentQueue<(string Target,Bitmap? Icon,int Pixels)> completed=new();
    private readonly HashSet<string> failedIcons=new(StringComparer.OrdinalIgnoreCase);
    private static string? IconKey(LauncherEntry entry)=>entry.Folder!=null||entry.Multi!=null?entry.CustomIcon:entry.CustomIcon??(LauncherTargets.IsWebsite(entry.Target)?entry.WebsiteIcon:entry.Target);
    private string? hover;
    private float thumbGrab;
    private readonly Action<Size,Size,bool>? resized;
    private bool resizing,resizeHover;
    private Point resizeOrigin;
    private Size resizeStart,resizeBaseline;
    private bool resizeWasLegacy;
    private int renderWidth;
    private int requestedIconPixels=32;
    internal LauncherWidgetForm(LauncherSettings settings,string language,Action<Point> moved,Action<List<LauncherEntry>> saveEntries,Action manage,Action<Size,Size,bool>? resized=null,LauncherWidgetForm? popupOwner=null,Guid? popupFolder=null)
    {
        this.popupOwner=popupOwner;miniAnchor=popupFolder;
        this.resized=resized; this.settings=settings.Clone(); this.language=language; this.saveEntries=saveEntries; this.manage=manage; viewport=new(LogicalWidth);
        FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; StartPosition=FormStartPosition.Manual; AutoScaleMode=AutoScaleMode.None; ClientSize=new(LogicalWidth,160); AllowDrop=true;
        navigation=settings.Binding is {} binding?new(binding.Context,binding.WidgetId):null;if(popupFolder is Guid folder)navigation?.Select(folder);
        ConnectPopupLifetime();
        drag=new(this,()=>IsMini||this.settings.Locked||itemPointer!=null,()=>{Render();SyncMini();},point=>{if(!suppressBlankMove)moved(point);});
        iconTimer.Tick+=(_,_)=>DrainIcons();
        DragEnter+=(_,e)=> { if(HandleInternalOle(e,false))return; LogDrop("Enter",e); e.Effect=DropEffect(e.AllowedEffect,CanDrop(e.Data)); AppLogger.Info($"Launcher drag decision: effect={e.Effect}"); };
        DragOver+=(_,e)=>{if(!HandleInternalOle(e,false))e.Effect=DropEffect(e.AllowedEffect,CanDrop(e.Data));};
        MouseLeave+=(_,_)=> {if(resizeHover) {resizeHover=false;Cursor=Cursors.Default;Render();}};
        DragLeave+=(_,_)=>{LeaveInternalOle();AppLogger.Info("Launcher drag Leave");};
        DragDrop+=(_,e)=>HandleDrop(e);
    }
    private int CellWidth=>LauncherAppearance.CellWidth(settings);
    private int LogicalWidth=>LauncherAppearance.Width(settings);
    private int CellHeight=>LauncherAppearance.CellHeight(settings);
    protected override bool ShowWithoutActivation=>true;
    protected override CreateParams CreateParams { get { var cp=base.CreateParams; cp.ExStyle|=0x80000|0x80|0x08000000; return cp; } }
    internal void Apply(LauncherSettings value,string lang)
    { settings=value.Clone(); language=lang; RefreshTree(); AllowDrop=!suspended&&!powerSuspended; PruneIcons(); Render();SyncMini(); }
    internal void ApplyTheme(bool value) { dark=value; Render();mini?.ApplyTheme(value); }
    internal void SetActivitySuspended(bool value) { suspended=value; UpdateSuspension(); }
    internal void SetPowerSuspended(bool value) { powerSuspended=value; UpdateSuspension(); }
    private void UpdateSuspension() {if(suspended||powerSuspended){FamilyRoot.CloseMini();foreach(var animation in FamilyRoot.closingMiniAnimations.ToArray())animation.Dispose();} AllowDrop=!suspended&&!powerSuspended; StopDrag(); tooltip.Hide(this); if(!suspended&&!powerSuspended) { DrainIcons(); Render(); } }
    protected override void OnShown(EventArgs e) { base.OnShown(e); AppLogger.Info($"Launcher drop target ready: allowDrop={AllowDrop} enabled={Enabled} positionLocked={settings.Locked}"); Render(); if(miniOpening)miniAnimationTimer.Start(); }
    protected override void OnDpiChanged(DpiChangedEventArgs e) { base.OnDpiChanged(e); Render(); }
    protected override void WndProc(ref Message m)
    { if(DesktopWidgetNative.HandleMouseActivation(ref m))return; if(m.Msg==0x020A&&!suspended&&!powerSuspended) { viewport.Wheel((short)(m.WParam.ToInt64()>>16),SystemInformation.MouseWheelScrollLines); Render(); m.Result=0; return; } base.WndProc(ref m); }
    private void Render()
    {
        if(disposed||suspended||powerSuspended||!IsHandleCreated)return;
        using var bitmap=RenderBitmap(Screen.FromControl(this).WorkingArea.Height,DeviceDpi,Screen.FromControl(this).WorkingArea.Width); RequestIcons(); ClientSize=bitmap.Size; if(!IsMini&&!settings.LegacyLayout&&!resizing)Location=LauncherAppearance.VisibleLocation(Location,Size,Screen.FromControl(this).WorkingArea); if(IsMini)PositionMini();if(disposed)return;PresentMiniBitmap(bitmap);
    }
    internal Bitmap RenderBitmap(int workHeight=2000,int dpi=96,int workWidth=10000)
    {
        RefreshTree();
        if(IsMini){var area=MiniAvailableArea();if(!area.IsEmpty){workWidth=Math.Min(workWidth,area.Width);workHeight=Math.Min(workHeight,area.Height);}}
        int width=IsMini?LauncherMiniLayout.Width(settings,settings.Entries.Count+1,workWidth,dpi):Math.Min(LogicalWidth,Math.Max(180,(int)(Math.Min(4096,workWidth)/(Math.Clamp(dpi,48,768)/96f)))),columns=LauncherAppearance.EffectiveColumns(settings,width); renderWidth=width; int count=settings.Entries.Count+1; int iconSize=settings.IconSize,header=HeaderHeight;
        int pixels=(int)Math.Ceiling(iconSize*Math.Clamp(dpi,48,768)/96f);if(requestedIconPixels!=pixels) {requestedIconPixels=pixels;failedIcons.Clear();}
        viewport.Update(((count+columns-1)/columns)*CellHeight,settings.MaximumHeight,workHeight,dpi,width,header,IsMini?null:settings.LegacyLayout?null:LauncherAppearance.NormalizeSize(settings.LogicalSize).Height);
        if(navigationRestoreOffset is float offset){viewport.SetOffset(offset);navigationRestoreOffset=null;}
        Bitmap bitmap=new((int)Math.Ceiling(width*viewport.Scale),viewport.PhysicalHeight,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using var g=Graphics.FromImage(bitmap); g.Clear(Color.Transparent); g.ScaleTransform(viewport.Scale,viewport.Scale); g.SmoothingMode=SmoothingMode.AntiAlias;
        var palette=WidgetDrawing.GetPalette(settings.Style);
        using var path=WidgetDrawing.RoundedRectangle(new(1,1,width-2,viewport.LogicalHeight-2),12);
        using var panel=new SolidBrush(dark?palette.panel:Color.FromArgb(235,AppTheme.WindowBackground(false)));
        using var text=new SolidBrush(dark?palette.text:AppTheme.TextPrimary(false)); using var accent=new SolidBrush(dark?palette.accent:Color.FromArgb(29,105,184));
        using var border=new Pen(accent.Color,settings.Style==SystemWidgetStyle.Glow?2:1); using var font=new Font("Segoe UI",12,FontStyle.Regular,GraphicsUnit.Pixel); using var bold=new Font("Segoe UI",13,FontStyle.Bold,GraphicsUnit.Pixel);
        using var format=new StringFormat { Alignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap };
        g.FillPath(panel,path); g.DrawPath(border,path);
        if(IsMini||navigation?.IsRoot==false){if(CanNavigateBack)g.DrawString("←",bold,accent,12,14);g.DrawString(navigation!.Title,bold,text,new RectangleF(CanNavigateBack?42:16,14,width-(CanNavigateBack?112:86),26),format);}
        else if(settings.ShowTitle)WidgetHeader.Draw(g,settings.DisplayTitle??Localization.Get("LauncherTitle",language),language,settings.Style,width,48,text.Color,accent.Color,fontFamily:settings.DisplayTitle?.Any(char.IsSurrogate)==true?"Segoe UI Emoji":"Segoe UI Semibold");
        g.DrawString("⋮",bold,accent,width-(IsMini?56:30),IsMini||settings.ShowTitle||navigation?.IsRoot==false?14:3);if(IsMini)g.DrawString("×",bold,text,width-28,14);
        var state=g.Save(); g.SetClip(viewport.ContentBounds); cells.Clear();
        for(int i=0;i<count;i++)
        {
            var entry=i<settings.Entries.Count?settings.Entries[i]:null;
            var bounds=new RectangleF(12+(i%columns)*CellWidth,header+(i/columns)*CellHeight-viewport.ScrollOffset,CellWidth,CellHeight); cells.Add((bounds,entry)); if(!bounds.IntersectsWith(viewport.ContentBounds))continue;
            if(entry?.Multi is {} multi)LauncherMultiIcons.Draw(g,multi,new(bounds.X+(CellWidth-iconSize)/2f,bounds.Y+6,iconSize,iconSize),CachedIcon);
            else if(entry?.Folder is {} folder)DrawFolder(g,folder,bounds,iconSize,accent.Color);
            else if(entry!=null&&IconKey(entry) is string key&&icons.TryGetValue(key,out var websiteIcon))g.DrawImage(websiteIcon,new RectangleF(bounds.X+(CellWidth-iconSize)/2f,bounds.Y+5,iconSize,iconSize));
            else if(entry!=null&&LauncherTargets.IsWebsite(entry.Target))
            {
                using var globe=new Pen(accent.Color,1.5f); var circle=new RectangleF(bounds.X+(CellWidth-(iconSize-2))/2f,bounds.Y+7,iconSize-2,iconSize-2); g.DrawEllipse(globe,circle); g.DrawEllipse(globe,circle.X+(float)Math.Round((iconSize-2)*.27f),circle.Y,(float)Math.Round((iconSize-2)*.46f),iconSize-2); g.DrawLine(globe,circle.Left,circle.Y+(iconSize-2)/2f,circle.Right,circle.Y+(iconSize-2)/2f);
            }
            else if(entry!=null&&IconKey(entry) is string source&&icons.TryGetValue(source,out var icon))g.DrawImage(icon,new RectangleF(bounds.X+(CellWidth-iconSize)/2f,bounds.Y+5,iconSize,iconSize));
            else { using var large=new Font("Segoe UI Symbol",Math.Max(20,iconSize-4),FontStyle.Regular,GraphicsUnit.Pixel); g.DrawString(entry==null?"+":"▣",large,accent,bounds.X+(CellWidth-(iconSize-2))/2f,bounds.Y+2); }
            if(entry?.Multi!=null&&settings.Binding?.Context.MultiRunner.Status(entry.Id) is {Running:true} progress)
            {
                using var running=new SolidBrush(accent.Color);using var pill=WidgetDrawing.RoundedRectangle(new(bounds.Right-35,bounds.Top+3,31,16),5);g.FillPath(running,pill);using var small=new Font("Segoe UI",9,FontStyle.Bold,GraphicsUnit.Pixel);using var contrast=new SolidBrush(Color.FromArgb(15,35,45));g.DrawString(progress.Completed+"/"+progress.Total,small,contrast,new RectangleF(bounds.Right-35,bounds.Top+4,31,15),format);
            }
            if(entry!=null&&LauncherTargets.IsWebsite(entry.Target))
            {
                // Match the lower-left placement of the shell shortcut badge, without modifying the cached icon.
                var badge=new RectangleF(bounds.X+(CellWidth-iconSize)/2f,bounds.Y+iconSize-8,14,14);
                using var background=new SolidBrush(Color.FromArgb(250,245,248,250));
                using var rim=new Pen(Color.FromArgb(190,35,62,76),0.8f);
                using var globe=new Pen(Color.FromArgb(20,90,120),1f);
                g.FillEllipse(background,badge); g.DrawEllipse(rim,badge);
                var circle=new RectangleF(badge.X+2,badge.Y+2,10,10);
                g.DrawEllipse(globe,circle); g.DrawEllipse(globe,circle.X+3,circle.Y,4,10);
                g.DrawLine(globe,circle.Left,circle.Y+5,circle.Right,circle.Y+5);
            }
            if(settings.ShowNames)g.DrawString(entry?.Name??Localization.Get("LauncherNew",language),font,text,new RectangleF(bounds.X+2,bounds.Y+iconSize+10,CellWidth-4,24),format);
        }
        g.Restore(state); DrawInternalFeedback(g,accent.Color); WidgetScrollbar.Draw(g,viewport,dark); if(resized!=null&&!settings.Locked&&(!settings.LegacyLayout||resizeHover)) { using var grip=new Pen(accent.Color,1);g.DrawLine(grip,width-18,viewport.LogicalHeight-7,width-7,viewport.LogicalHeight-18);g.DrawLine(grip,width-12,viewport.LogicalHeight-7,width-7,viewport.LogicalHeight-12); } return bitmap;
    }
    private void RequestIcons()
    {
        int resolution=requestedIconPixels;
        var entries=IconEntries().Where(e=>IconKey(e) is string key&&(!icons.ContainsKey(key)||iconResolutions.TryGetValue(key,out int cached)&&cached<requestedIconPixels)&&!failedIcons.Contains(key)&&pending.Add(key)).ToArray(); if(entries.Length==0)return;
        iconTimer.Start(); _=Task.Run(()=>
        {
            foreach(var entry in entries)
            {
                lock(completed) { if(disposed)break; }
                Bitmap? icon; string key=IconKey(entry)!; try { icon=entry.CustomIcon!=null||LauncherTargets.IsWebsite(entry.Target)?LauncherWebsiteIcons.Read(key):LauncherIcons.Load(entry,resolution); } catch(Exception ex) when(ex is ArgumentException or IOException or System.ComponentModel.Win32Exception or ExternalException or NotSupportedException or System.Security.SecurityException) { icon=LauncherTargets.IsWebsite(entry.Target)?null:SystemIcons.Application.ToBitmap(); }
                lock(completed) { if(disposed)icon?.Dispose(); else completed.Enqueue((key,icon,resolution)); }
            }
        });
    }
    private void DrainIcons()
    {
        bool changed=false;
        while(completed.TryDequeue(out var value)) { pending.Remove(value.Target); if(!disposed&&value.Pixels==requestedIconPixels&&IconEntries().Any(e=>string.Equals(IconKey(e),value.Target,StringComparison.OrdinalIgnoreCase))) { if(value.Icon==null)failedIcons.Add(value.Target); else { if(icons.Remove(value.Target,out var old))old.Dispose(); icons[value.Target]=value.Icon;iconResolutions[value.Target]=value.Pixels; } changed=true; } else {value.Icon?.Dispose();changed=true;} }
        if(pending.Count==0)iconTimer.Stop(); if(changed)Render();
    }
    private void PruneIcons() { failedIcons.Clear(); foreach(var key in icons.Keys.Where(key=>!IconEntries().Any(e=>string.Equals(IconKey(e),key,StringComparison.OrdinalIgnoreCase))).ToArray()) { icons[key].Dispose(); icons.Remove(key);iconResolutions.Remove(key); } }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if(suspended||powerSuspended)return; FinishMiniOpening(); LauncherDialogs.Remember(this,settings.Binding); RefreshTree(); var p=new PointF(e.X/viewport.Scale,e.Y/viewport.Scale);
        if(e.Button==MouseButtons.Left&&resized!=null&&!settings.Locked&&p.X>=renderWidth-24&&p.Y>=viewport.LogicalHeight-24) {resizeBaseline=settings.LogicalSize;resizeWasLegacy=settings.LegacyLayout;resizing=true;resizeOrigin=Cursor.Position;resizeStart=new(renderWidth,(int)viewport.LogicalHeight);Capture=true;return;}
        if(IsMini&&e.Button==MouseButtons.Left&&p.Y<54&&p.X>=renderWidth-32){CloseBranch();return;}
        if(e.Button==MouseButtons.Left&&CanNavigateBack&&p.Y<54&&p.X<42) {NavigateBack();return;}
        if(p.Y<HeaderHeight&&p.X>=renderWidth-(IsMini?68:40)) { ShowMenu(null); return; }
        var cell=viewport.ContentBounds.Contains(p)?cells.FirstOrDefault(c=>c.Bounds.Contains(p)):default;
        if(e.Button==MouseButtons.Right) { ShowMenu(cell.Entry); return; }
        if(e.Button!=MouseButtons.Left)return;
        var track=viewport.Track; track.Inflate(7,0);
        if(viewport.CanScroll&&track.Contains(p)) { if(viewport.Thumb.Contains(p)) { thumbDragging=true; thumbGrab=p.Y-viewport.Thumb.Top; Capture=true; } else { viewport.SetOffset(viewport.ScrollOffset+(p.Y<viewport.Thumb.Top?-1:1)*viewport.ViewportHeight); Render(); } return; }
        if(cell.Bounds!=RectangleF.Empty) { if(cell.Entry==null)ShowNewTypes(); else if(settings.Binding!=null)BeginInternalPointer(cell.Entry,p); else Start(cell.Entry); return; } if(!IsMini&&IsBlankPoint(p)){blankPress=PointToScreen(e.Location);blankOwnerLocation=Location;blankMoved=false;} base.OnMouseDown(e);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if(blankPress is Point press&&(Location!=blankOwnerLocation||Math.Abs(PointToScreen(e.Location).X-press.X)>=6*viewport.Scale||Math.Abs(PointToScreen(e.Location).Y-press.Y)>=6*viewport.Scale))blankMoved=true;
        if(itemPointer!=null){MoveInternalPointer(new(e.X/viewport.Scale,e.Y/viewport.Scale));if(itemPointer?.Dragging==true&&!oleDragging&&(Control.MouseButtons&MouseButtons.Left)!=0)StartInternalOle();return;}
        if(resizing) {var delta=new Size(Cursor.Position.X-resizeOrigin.X,Cursor.Position.Y-resizeOrigin.Y);settings.LegacyLayout=false;settings.LogicalSize=LauncherAppearance.NormalizeSize(new(resizeStart.Width+(int)(delta.Width/viewport.Scale),resizeStart.Height+(int)(delta.Height/viewport.Scale)));Render();return;}
        if(thumbDragging) { viewport.DragThumb(e.Y/viewport.Scale,thumbGrab); Render(); return; }
        var p=new PointF(e.X/viewport.Scale,e.Y/viewport.Scale);bool near=resized!=null&&!settings.Locked&&p.X>=renderWidth-24&&p.Y>=viewport.LogicalHeight-24;if(near!=resizeHover) {resizeHover=near;Cursor=near?Cursors.SizeNWSE:Cursors.Default;Render();} var entry=viewport.ContentBounds.Contains(p)?cells.FirstOrDefault(c=>c.Bounds.Contains(p)).Entry:null;
        string? next=MultiTooltip(entry)??(navigation?.IsRoot==false&&p.Y<54?navigation.Title:settings.ShowTitle&&p.Y<54?settings.DisplayTitle:null); if(next!=hover) { hover=next; tooltip.SetToolTip(this,next); } base.OnMouseMove(e);
    }
    protected override void OnMouseUp(MouseEventArgs e) { if(itemPointer!=null&&e.Button==MouseButtons.Left){MoveInternalPointer(new(e.X/viewport.Scale,e.Y/viewport.Scale));EndInternalPointer();return;} if(resizing) {resizing=false;Capture=false;resized?.Invoke(settings.LogicalSize,resizeBaseline,resizeWasLegacy);return;} if(thumbDragging) { StopDrag(); return; } bool closeBlank=e.Button==MouseButtons.Left&&blankPress!=null&&!blankMoved&&Location==blankOwnerLocation&&IsBlankPoint(new(e.X/viewport.Scale,e.Y/viewport.Scale));blankPress=null;suppressBlankMove=closeBlank;try{base.OnMouseUp(e);}finally{suppressBlankMove=false;}if(closeBlank)CloseMini(); }
    protected override void OnMouseCaptureChanged(EventArgs e) { if(!Capture&&!oleDragging) {blankPress=null;CancelInternalPointer();thumbDragging=false;if(resizing) {settings.LogicalSize=resizeBaseline;settings.LegacyLayout=resizeWasLegacy;resizing=false;Render();}} base.OnMouseCaptureChanged(e); }
    private void StopDrag() { CancelInternalPointer();thumbDragging=false; if(resizing) {settings.LogicalSize=resizeBaseline;settings.LegacyLayout=resizeWasLegacy;resizing=false;} if(Capture)Capture=false; }
    private void Start(LauncherEntry entry,bool parent=false)
    {
        try { if(entry.Multi!=null&&settings.Binding!=null){var started=settings.Binding.Context.StartMulti(entry.Id);if(started.Started){if(IsMini)FamilyRoot.CloseMini();}else tooltip.Show(Localization.Get("LauncherMultiAlreadyRunning",language),this,12,12,2500);return;} if(settings.Binding!=null)settings.Binding.Context.Start(entry.Id,parent); else LauncherTargets.Start(entry,parent);if(IsMini&&!parent)FamilyRoot.CloseMini(); }
        catch(Exception ex) when(ex is IOException or ArgumentException or System.ComponentModel.Win32Exception or InvalidOperationException or NotSupportedException or System.Security.SecurityException)
        { AppLogger.Info($"Launcher start failed: type={ex.GetType().Name}"); LauncherDialogs.Message(this,Localization.Get("LauncherStartFailed",language),entry.Name,MessageBoxButtons.OK,MessageBoxIcon.Warning); }
    }
    private void ShowMenu(LauncherEntry? entry)
    { PopulateMenu(entry); menu.Show(Cursor.Position); }
    private void PopulateMenu(LauncherEntry? entry)
    {
        foreach(ToolStripItem item in menu.Items.Cast<ToolStripItem>().ToArray())item.Dispose(); menu.Items.Clear();
        if(entry==null&&!IsMini&&DuplicateWidget!=null)menu.Items.Add(Localization.Get("LauncherDuplicate",language),null,(_,_)=>DuplicateWidget()); string L(string key)=>Localization.Get(key,language);
        if(entry?.Multi is {} multi)
        {
            menu.Items.Add(L("LauncherOpen"),null,(_,_)=>Start(entry));menu.Items.Add(L("LauncherEdit"),null,async(_,_)=>await EditMultiAsync(multi));
            menu.Items.Add(L("LauncherDuplicate"),null,(_,_)=>{if(ScopedBinding is {} binding)binding.Context.ObserveUiOperation(binding.Context.DuplicateMultiAsync(binding.WidgetId,binding.Version,multi),language);});
            menu.Items.Add(L("LauncherDelete"),null,async(_,_)=>await RemoveMultiAsync(multi));if(settings.Binding?.Context.MultiRunner.Status(entry.Id)!=null)menu.Items.Add(L("LauncherMultiShowResult"),null,(_,_)=>ShowMultiSummary(entry.Id));menu.Items.Add(new ToolStripSeparator());
        }
        else if(entry?.Folder is {} folder)
        {
            menu.Items.Add(L("LauncherOpen"),null,(_,_)=>NavigateFolder(folder.Id));menu.Items.Add(L("LauncherDuplicate"),null,async(_,_)=>await DuplicateFolderAsync(folder));menu.Items.Add(L("LauncherEdit"),null,async(_,_)=>await EditFolderAsync(folder));menu.Items.Add(L("LauncherDelete"),null,async(_,_)=>await RemoveFolderAsync(folder));AddFolderConversion(folder);menu.Items.Add(new ToolStripSeparator());
        }
        else if(entry!=null)
        {
            menu.Items.Add(L("LauncherOpen"),null,(_,_)=>Start(entry));
            if(LauncherTargets.IsWebsite(entry.Target))menu.Items.Add(L("LauncherCopyAddress"),null,(_,_)=> { try { Clipboard.SetText(entry.Target); } catch(ExternalException) { LauncherDialogs.Message(this,L("ClipboardBusy")); } });
            else if(LauncherTargets.Kind(entry.Target)!=LauncherTargetKind.Folder)menu.Items.Add(L("LauncherOpenFolder"),null,(_,_)=>Start(entry,true));
            if(IsMini)menu.Items.Add(L("LauncherDuplicate"),null,(_,_)=>{if(ScopedBinding is {} current)current.Context.ObserveUiOperation(current.Context.DuplicateSingleAsync(current.WidgetId,current.Version,entry),language);});
            menu.Items.Add(L("LauncherEdit"),null,(_,_)=>Edit(entry));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(L("LauncherDelete"),null,async (_,_)=>
            {
                if(settings.Binding is { } binding) { var result=await binding.RemoveAsync(entry); if(!disposed)binding.Report(result,language); }
                else saveEntries(settings.Entries.Where(e=>e.Id!=entry.Id).ToList());
            });
            menu.Items.Add(new ToolStripSeparator());
        }
        if(entry==null){if(!IsMini)AddWidgetConversion();else if(ScopedBinding is {} current&&LauncherOperations.Locate(current.Context.Widgets.Single(w=>w.Id==current.WidgetId),CurrentContainerId??Guid.Empty)?.Item is FolderLauncherItem ownFolder)AddFolderConversion(ownFolder);}
        menu.Items.Add(L("LauncherAdd"),null,(_,_)=>ShowNewTypes()); menu.Items.Add(L("LauncherManage"),null,(_,_)=>manage()); if(entry==null&&!IsMini&&RemoveWidget!=null) {menu.Items.Add(new ToolStripSeparator());menu.Items.Add(L("LauncherDelete"),null,(_,_)=>RemoveWidget());} if(entry==null&&IsMini){menu.Items.Add(new ToolStripSeparator());menu.Items.Add(L("LauncherDelete"),null,async(_,_)=>await RemoveMiniFolderAsync());} ContextMenuTheme.Apply(menu,dark);
    }
    private async void Edit(LauncherEntry entry)
    {
        if(settings.Binding!=null) { await EditV2Async(entry); return; }
        using var dialog=new LauncherEntryForm(entry,language,settings.Style,dark,cachedEntries:settings.Entries); if(LauncherDialogs.Show(dialog,this,settings.Binding)!=DialogResult.OK||dialog.Result==null)return; var entries=settings.Entries.Select(e=>e.Id==entry.Id?dialog.Result:e).ToList(); saveEntries(entries); }
    private async void Add(string? target)
    {
        if(settings.Binding!=null) { await AddV2Async(target); return; }
        if(settings.Entries.Count>=LauncherSettings.MaximumEntries)return; using var dialog=new LauncherEntryForm(null,language,settings.Style,dark,target,cachedEntries:settings.Entries); if(LauncherDialogs.Show(dialog,this,settings.Binding)!=DialogResult.OK||dialog.Result==null)return; var entries=settings.Entries.ToList(); entries.Add(dialog.Result); saveEntries(entries); }
    internal bool CanDrop(IDataObject? data)=>!suspended&&!powerSuspended&&data!=null&&settings.Entries.Count<settings.EntryLimit&&(settings.Binding==null||settings.Binding.Editable)&&(DropTargets(data,settings.EntryLimit).Any()||LauncherShellDrop.Offered(data));
    private void HandleDrop(DragEventArgs e)
    {
        if(HandleInternalOle(e,true))return; LogDrop("Drop",e); e.Effect=DropEffect(e.AllowedEffect,CanDrop(e.Data)); if(e.Effect==DragDropEffects.None||e.Data==null)return;
        var staging=Path.Combine(settings.Binding?.Context.Root??Path.GetTempPath(),"WallpaperControl.LauncherDrop-"+Guid.NewGuid().ToString("N"));
        bool deferred=false;
        try
        {
            var paths=DropTargets(e.Data,settings.EntryLimit);
            if(paths.Length==0||paths.Any(path=>!LauncherTargets.IsWebsite(path)&&!System.IO.File.Exists(path)&&!Directory.Exists(path)))
                paths=LauncherShellDrop.Materialize(e.Data,staging).ToArray();
            AppLogger.Info($"Launcher drop resolved: targets={paths.Length}");
            // Copy/materialize OLE data now; never retain IDataObject past this callback.
            var resolved=paths.ToArray();
            if(settings.Binding is { } binding)
            {
                var targetBinding=ScopedBinding;
                deferred=LauncherDropDispatch.TryPostAsync(this,async ()=> { foreach(var path in resolved) { if(disposed)break; await AddV2Async(path,targetBinding); } },()=>CleanupDropStaging(staging),out var completion);
                binding.Context.TrackUiWork(completion);
            }
            else deferred=LauncherDropDispatch.TryPost(this,()=>AddDroppedTargets(resolved),()=>CleanupDropStaging(staging));
            AppLogger.Info($"Launcher drop dialogs queued: accepted={deferred}; targets={resolved.Length}");
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or COMException or NotSupportedException)
        { AppLogger.Info($"Launcher shell drop failed: type={ex.GetType().Name}"); LauncherDialogs.Message(this,Localization.Get("LauncherShortcutFailed",language)); }
        finally { if(!deferred)CleanupDropStaging(staging); }
    }
    private void AddDroppedTargets(string[] paths)
    {
        if(disposed)return;
        AppLogger.Info($"Launcher deferred drop dialogs begin: targets={paths.Length}");
        try {
            foreach(var target in paths) {
                if(disposed||settings.Entries.Count>=LauncherSettings.MaximumEntries)break;
                Add(target);
            }
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or COMException or NotSupportedException)
        { AppLogger.Info($"Launcher deferred drop failed: type={ex.GetType().Name}"); LauncherDialogs.Message(this,Localization.Get("LauncherShortcutFailed",language)); }
        finally { AppLogger.Info("Launcher deferred drop dialogs complete"); }
    }
    private static void CleanupDropStaging(string staging)
    {
        // Only delete shortcuts created in this unique staging directory, never source paths.
        if(!Directory.Exists(staging))return;
        try { foreach(var file in Directory.GetFiles(staging,"*.lnk",SearchOption.TopDirectoryOnly))System.IO.File.Delete(file); Directory.Delete(staging,false); }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or System.Security.SecurityException) { AppLogger.Info($"Launcher drop staging cleanup failed: type={ex.GetType().Name}"); }
    }
    internal static DragDropEffects DropEffect(DragDropEffects allowed,bool supported)
    {
        if(!supported)return DragDropEffects.None;
        if((allowed&DragDropEffects.Copy)!=0)return DragDropEffects.Copy;
        if((allowed&DragDropEffects.Link)!=0)return DragDropEffects.Link;
        // Never report Move: the launcher leaves the source item in place.
        return DragDropEffects.None;
    }
    private void LogDrop(string stage,DragEventArgs e) => AppLogger.Info($"Launcher drag {stage}: {DropFormatSummary(e.Data)} allowedEffects={e.AllowedEffect} currentEffect={e.Effect} keyState={e.KeyState} allowDrop={AllowDrop} enabled={Enabled} positionLocked={settings.Locked} activitySuspended={suspended} powerSuspended={powerSuspended} entries={settings.Entries.Count}");
    internal static string DropFormatSummary(IDataObject? data)
    {
        if(data==null)return "formats=none";
        try
        {
            var formats=data.GetFormats(false);
            // Only known standard names are safe to log: custom format names may themselves contain private data.
            string[] standard=["FileDrop","UnicodeText","Text","OEMText","Shell IDList Array","FileGroupDescriptor","FileGroupDescriptorW","FileContents","Preferred DropEffect","Performed DropEffect","Logical Performed DropEffect","DragImageBits","DragContext","IsShowingLayered","IsShowingText","DropDescription","UniformResourceLocator","UniformResourceLocatorW","HTML Format","Rich Text Format","Shell Object Offsets","DataObjectAttributes","DataObjectAttributesRequiringElevation"];
            var known=formats.Where(name=>standard.Contains(name,StringComparer.Ordinal)).Distinct(StringComparer.Ordinal).ToArray();
            return $"formats=[{string.Join(",",known)}] otherFormatCount={formats.Count(name=>!standard.Contains(name,StringComparer.Ordinal))}";
        }
        catch(Exception ex) { return $"formats=unavailable errorType={ex.GetType().Name}"; }
    }
    internal static string[] DropTargets(IDataObject? data,int maximum=LauncherSettings.MaximumEntries)
    { if(data?.GetData(DataFormats.FileDrop) is string[] paths)return paths.Take(maximum).ToArray(); if(data?.GetData(DataFormats.UnicodeText) is string text&&LauncherTargets.IsWebsite(text.Trim()))return [text.Trim()]; return []; }
    private async Task AddV2Async(string? target,LauncherUiBinding? targetBinding=null)
    {
        if(entryActionPending||settings.Binding?.Editable!=true)return; entryActionPending=true;
        var binding=(targetBinding??ScopedBinding)!; var cached=settings.Entries.ToArray();
        try
        {
            if(EntryEditorForChecks!=null)
            {
                var result=EntryEditorForChecks(null,target); if(result!=null) { var saved=await binding.AddAsync(result); if(!disposed)binding.Report(saved,language); } return;
            }
            using var dialog=new LauncherEntryForm(null,language,settings.Style,dark,target,cachedEntries:cached,draftSession:binding.Context.CreateDraft());
            activeEditors.Add(dialog);
            if(LauncherDialogs.Show(dialog,this,settings.Binding)!=DialogResult.OK||dialog.Result==null)return;
            var committed=await binding.AddAsync(dialog.Result); if(!disposed)binding.Report(committed,language);
        }
        catch(OperationCanceledException) { }
        catch(ObjectDisposedException) { }
        finally { activeEditors.RemoveAll(d=>d.IsDisposed); entryActionPending=false; }
    }
    private async Task EditV2Async(LauncherEntry entry)
    {
        if(entryActionPending||settings.Binding?.Editable!=true)return; entryActionPending=true; var binding=settings.Binding;
        try
        {
            using var dialog=new LauncherEntryForm(entry,language,settings.Style,dark,cachedEntries:settings.Entries,draftSession:binding.Context.CreateDraft());
            activeEditors.Add(dialog);
            if(LauncherDialogs.Show(dialog,this,settings.Binding)!=DialogResult.OK||dialog.Result==null)return;
            var committed=await binding.EditAsync(entry,dialog.Result,dialog.IconIntent); if(!disposed)binding.Report(committed,language);
        }
        catch(OperationCanceledException) { }
        catch(ObjectDisposedException) { }
        finally { activeEditors.RemoveAll(d=>d.IsDisposed); entryActionPending=false; }
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)foreach(var editor in activeEditors.ToArray())if(!editor.IsDisposed)editor.Close();
        if(disposing&&!disposed) { internalTimer.Dispose();newTypes?.Dispose(); lock(completed)disposed=true;DisposePopupLifetime(); iconTimer.Dispose(); drag.Dispose(); tooltip.Dispose(); menu.Dispose(); foreach(var icon in icons.Values)icon.Dispose(); icons.Clear(); while(completed.TryDequeue(out var value))value.Icon?.Dispose(); cells.Clear(); }
        base.Dispose(disposing);
    }
}
