namespace WallpaperControl;
internal sealed class LauncherFolderForm:Form
{
    private readonly TextBox name=new(){Width=360,MaxLength=LauncherAppearance.MaximumTitleLength};
    private readonly PictureBox preview=new(){Size=new(48,48),SizeMode=PictureBoxSizeMode.Zoom};
    private readonly LauncherDraftSession draft;
    private readonly LauncherWebsiteIcons icons;
    private readonly CancellationTokenSource lifetime=new();
    private readonly Guid id;
    private bool resourcesDisposed;
    private readonly CancellationTokenRegistration stopping;
    private string? customIcon;
    internal FolderLauncherItem? Result {get;private set;}
    internal LauncherFolderForm(FolderLauncherItem? original,LauncherDraftSession draft,string language,SystemWidgetStyle style,bool dark)
    {
        this.draft=draft;stopping=draft.Context.StoppingToken.Register(()=>{if(IsHandleCreated&&!IsDisposed)try{BeginInvoke((Action)Close);}catch(InvalidOperationException){}});icons=draft.Context.CreateIconStore();id=original?.Id??Guid.NewGuid();customIcon=original?.CustomIcon;
        string L(string key)=>Localization.Get(key,language);
        AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new(96,96);Text=L("LauncherOrganizationalFolder");ClientSize=new(410,255);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;
        var layout=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new(18),FlowDirection=FlowDirection.TopDown,WrapContents=false};Controls.Add(layout);
        name.Text=original?.Name??L("LauncherNewFolder");layout.Controls.Add(new Label{Text=L("LauncherName"),AutoSize=true});layout.Controls.Add(name);
        preview.Paint+=(_,e)=>{if(preview.Image==null){using var brush=new SolidBrush(Color.Goldenrod);e.Graphics.FillRectangle(brush,4,14,40,28);e.Graphics.FillRectangle(brush,4,8,18,12);}};layout.Controls.Add(preview);
        var row=new FlowLayoutPanel{AutoSize=true};var choose=new Button{Text=L("LauncherChooseIcon"),AutoSize=true};var reset=new Button{Text=L("LauncherAutomaticFolderIcon"),AutoSize=true};row.Controls.AddRange([choose,reset]);layout.Controls.Add(row);
        var footer=new FlowLayoutPanel{AutoSize=true};var save=new Button{Text=L("LauncherSave"),AutoSize=true};var cancel=new Button{Text=L("LauncherCancel"),AutoSize=true,DialogResult=DialogResult.Cancel};footer.Controls.AddRange([save,cancel]);layout.Controls.Add(footer);
        choose.Click+=async(_,_)=>{using var picker=new OpenFileDialog{Filter=L("LauncherImageFilter"),CheckFileExists=true};if(LauncherDialogs.Pick(picker,this)!=DialogResult.OK)return;choose.Enabled=save.Enabled=false;try{await SelectIconAsync(picker.FileName);}catch(OperationCanceledException){}catch(Exception){if(!IsDisposed)LauncherDialogs.Message(this,L("LauncherInvalidIcon"),Text);}finally{if(!IsDisposed)choose.Enabled=save.Enabled=true;}};
        reset.Click+=(_,_)=>{customIcon=null;RefreshPreview();};save.Click+=(_,_)=>{if(!LauncherAppearance.ValidTitle(name.Text)){LauncherDialogs.Message(this,L("LauncherInvalidTitle"),Text);return;}Result=new(){Id=id,Name=name.Text,CustomIcon=customIcon};DialogResult=DialogResult.OK;};AcceptButton=save;CancelButton=cancel;NotesDialogStyle.Apply(this,style,dark);RefreshPreview();
    }
    internal async Task SelectIconAsync(string source){draft.Context.RequireSyntheticFile(source);string imported=await draft.WorkAsync(token=>icons.ImportAsync(source,token),lifetime.Token);draft.Track(imported);if(IsDisposed)return;customIcon=imported;RefreshPreview();}
    private void RefreshPreview(){preview.Image?.Dispose();preview.Image=LauncherWebsiteIcons.Read(customIcon);preview.Invalidate();}
    protected override void Dispose(bool disposing){if(disposing&&!resourcesDisposed){resourcesDisposed=true;stopping.Dispose();lifetime.Cancel();preview.Image?.Dispose();icons.Dispose();draft.Dispose();lifetime.Dispose();}base.Dispose(disposing);}
}
