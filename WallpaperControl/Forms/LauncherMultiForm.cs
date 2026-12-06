namespace WallpaperControl;
internal sealed partial class LauncherMultiForm:Form
{
    private readonly TextBox name=new(){Width=540};
    private readonly ListBox list=new(){Dock=DockStyle.Fill,IntegralHeight=false,AllowDrop=true,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=30};
    private readonly PictureBox preview=new(){Size=new(64,64)};
    private readonly ComboBox policy=new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=540};
    private readonly LauncherDraftSession draft;
    private readonly LauncherWebsiteIcons icons;
    private readonly MultiLauncherItem value;
    private readonly string language;
    private readonly SystemWidgetStyle style;
    private readonly bool dark;
    private readonly CancellationTokenSource lifetime=new();
    private readonly CancellationTokenRegistration stopping;
    private readonly string dragSession=Guid.NewGuid().ToString("N");
    private Point down;
    private int downIndex=-1,insertIndex=-1;
    private bool released,iconPending;
    private readonly Button save=new(){AutoSize=true};
    internal MultiLauncherItem? Result {get;private set;}
    internal LauncherMultiForm(MultiLauncherItem? original,LauncherDraftSession draft,string language,SystemWidgetStyle style,bool dark)
    {
        this.draft=draft;icons=draft.Context.CreateIconStore();this.language=language;this.style=style;this.dark=dark;
        value=original==null?new(){Id=Guid.NewGuid(),Name=Localization.Get("LauncherMultiNew",language)}:LauncherMultiRunner.Copy(original);
        foreach(var resource in LauncherDocumentResources.Collect(new(){Widgets=[new(){Id=Guid.NewGuid(),Name="draft",Root=new(){Items=[value]}}]}).Select(r=>r.Path).Distinct(StringComparer.OrdinalIgnoreCase))draft.Track(resource);
        stopping=draft.Context.StoppingToken.Register(()=>{if(IsHandleCreated&&!IsDisposed)try{BeginInvoke((Action)Close);}catch(InvalidOperationException){}});
        string L(string key)=>Localization.Get(key,language);
        Text=L("LauncherMultiType");AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new(96,96);ClientSize=new(760,620);MinimumSize=new(650,520);ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;MaximizeBox=MinimizeBox=false;
        var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=220,Padding=new(16),FlowDirection=FlowDirection.TopDown,WrapContents=false};Controls.Add(top);
        top.Controls.Add(new Label{Text=L("LauncherName"),AutoSize=true});name.Text=value.Name;top.Controls.Add(name);
        var imageRow=new FlowLayoutPanel{AutoSize=true};var choose=new Button{Text=L("LauncherChooseIcon"),AutoSize=true};var automatic=new Button{Text=L("LauncherAutomaticFolderIcon"),AutoSize=true};imageRow.Controls.AddRange([preview,choose,automatic]);top.Controls.Add(imageRow);
        top.Controls.Add(new Label{Text=L("LauncherMultiErrorPolicy"),AutoSize=true});policy.Items.AddRange([L("LauncherMultiContinue"),L("LauncherMultiAbort")]);policy.SelectedIndex=value.ErrorPolicy==LauncherErrorPolicy.Abort?1:0;top.Controls.Add(policy);top.Controls.Add(new Label{Text=L("LauncherMultiDropHint"),AutoSize=true,MaximumSize=new(700,0)});
        choose.Click+=async(_,_)=>{if(iconPending)return;using var picker=new OpenFileDialog{Filter=L("LauncherImageFilter"),CheckFileExists=true};if(LauncherDialogs.Pick(picker,this)!=DialogResult.OK)return;choose.Enabled=automatic.Enabled=false;try{await SelectIconAsync(picker.FileName);}catch(OperationCanceledException){}catch(Exception){if(!IsDisposed)LauncherDialogs.Message(this,L("LauncherInvalidIcon"),Text);}finally{if(!IsDisposed)choose.Enabled=automatic.Enabled=true;}};
        automatic.Click+=(_,_)=>{value.CustomIcon=null;RefreshPreview();};
        var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new(16,5,0,0)};save.Text=L("LauncherSave");var cancel=new Button{Text=L("LauncherCancel"),AutoSize=true,DialogResult=DialogResult.Cancel};bottom.Controls.AddRange([save,cancel]);Controls.Add(bottom);AcceptButton=save;CancelButton=cancel;
        var actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=45,Padding=new(16,3,0,0)};Controls.Add(actions);
        void Action(string key,Action action){var button=new Button{Text=L(key),AutoSize=true};button.Click+=(_,_)=>action();actions.Controls.Add(button);}
        Action("LauncherAdd",()=>EditJob(-1));Action("LauncherEdit",()=>EditJob(list.SelectedIndex));Action("LauncherDuplicate",DuplicateJob);Action("LauncherDelete",()=>{int i=list.SelectedIndex;if(i>=0){value.Jobs.RemoveAt(i);RefreshJobs(i);}});Action("LauncherUp",()=>MoveJob(list.SelectedIndex,list.SelectedIndex-1));Action("LauncherDown",()=>MoveJob(list.SelectedIndex,list.SelectedIndex+2));
        var center=new Panel{Dock=DockStyle.Fill,Padding=new(18,8,18,4)};center.Controls.Add(list);Controls.Add(center);center.BringToFront();bottom.SendToBack();
        list.DrawItem+=(_,e)=>{e.DrawBackground();if(e.Index>=0&&e.Index<value.Jobs.Count){var job=value.Jobs[e.Index];using var brush=new SolidBrush(e.ForeColor);e.Graphics.DrawString(JobText(job,e.Index),e.Font??Font,brush,e.Bounds);if(insertIndex==e.Index){using var pen=new Pen(Color.DeepSkyBlue,2);e.Graphics.DrawLine(pen,e.Bounds.Left,e.Bounds.Top,e.Bounds.Right,e.Bounds.Top);}}e.DrawFocusRectangle();};
        list.DoubleClick+=(_,_)=>EditJob(list.SelectedIndex);
        list.MouseDown+=(_,e)=>{down=e.Location;downIndex=e.Button==MouseButtons.Left?list.IndexFromPoint(e.Location):-1;};
        list.MouseMove+=(_,e)=>{if(downIndex<0||e.Button!=MouseButtons.Left||Math.Max(Math.Abs(e.X-down.X),Math.Abs(e.Y-down.Y))<6)return;int index=downIndex;downIndex=-1;var data=new DataObject();data.SetData("WallpaperControl.Multi.JobOrder",false,dragSession+":"+value.Jobs[index].Id.ToString("N"));list.DoDragDrop(data,DragDropEffects.Move);};
        bool Valid(IDataObject? data,out Guid id){id=Guid.Empty;var text=data?.GetData("WallpaperControl.Multi.JobOrder",false) as string;return text!=null&&text.StartsWith(dragSession+":",StringComparison.Ordinal)&&Guid.TryParseExact(text[(dragSession.Length+1)..],"N",out id)&&value.Jobs.Select(j=>j.Id).Contains(id);}
        list.DragEnter+=(_,e)=>e.Effect=DropEffect(e.Data,e.AllowedEffect,Valid(e.Data,out var payloadId));
        list.DragOver+=(_,e)=>{e.Effect=DropEffect(e.Data,e.AllowedEffect,Valid(e.Data,out var payloadId));insertIndex=e.Effect==DragDropEffects.None?-1:DropInsertion(e.X,e.Y);list.Invalidate();};
        list.DragLeave+=(_,_)=>{insertIndex=-1;list.Invalidate();};
        list.DragDrop+=(_,e)=>{try{e.Effect=DropEffect(e.Data,e.AllowedEffect,Valid(e.Data,out var payloadId));if(e.Effect==DragDropEffects.None)return;int insertion=DropInsertion(e.X,e.Y);if(Valid(e.Data,out var id))MoveJob(value.Jobs.FindIndex(j=>j.Id==id),insertion);else {var paths=ResolveDropTargets(e.Data);if(paths.Length==0){e.Effect=DragDropEffects.None;return;}AddDroppedJobs(paths,insertion); }}catch(Exception ex) when(ex is IOException or ArgumentException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException or NotSupportedException){e.Effect=DragDropEffects.None;LauncherDialogs.Message(this,L("LauncherInvalidTarget"),Text);}finally{insertIndex=-1;list.Invalidate();}};
        save.Click+=(_,_)=>{if(iconPending)return;if(!LauncherAppearance.ValidTitle(name.Text)||value.Jobs.Count==0){LauncherDialogs.Message(this,L("LauncherMultiInvalid"),Text);return;}value.Name=name.Text.Trim();value.ErrorPolicy=policy.SelectedIndex==1?LauncherErrorPolicy.Abort:LauncherErrorPolicy.Continue;Result=LauncherMultiRunner.Copy(value);DialogResult=DialogResult.OK;};
        NotesDialogStyle.Apply(this,style,dark);RefreshJobs();
    }
    private string JobText(LauncherLaunchJob job,int index)=>$"{index+1}. {job.Name??Localization.Get("LauncherMultiJob",language)}  · {Localization.Get("LauncherTarget"+job.LaunchTarget.Kind,language)} · {job.DelayAfterMs} ms"+(job.SkipIfRunning&&job.LaunchTarget.Kind==LauncherLaunchTargetKind.Program?" · "+Localization.Get("LauncherMultiSkipShort",language):"");
    private void EditJob(int index)
    {
        if(index>=value.Jobs.Count)return;using var editor=new LauncherJobForm(index<0?null:value.Jobs[index],draft.Context,language,style,dark);
        if(LauncherDialogs.Show(editor,this)!=DialogResult.OK||editor.Result==null)return;
        if(index<0){value.Jobs.Add(editor.Result);index=value.Jobs.Count-1;}else value.Jobs[index]=editor.Result;RefreshJobs(index);
    }
    internal void MoveJob(int from,int insertion)
    {if(from<0||from>=value.Jobs.Count||insertion<0||insertion>value.Jobs.Count)return;var job=value.Jobs[from];value.Jobs.RemoveAt(from);if(insertion>from)insertion--;value.Jobs.Insert(insertion,job);RefreshJobs(insertion);}
    internal void DuplicateJob()
    {int i=list.SelectedIndex;if(i<0)return;var job=LauncherMultiRunner.Copy(value).Jobs[i];job.Id=Guid.NewGuid();job.Name=(job.Name??Localization.Get("LauncherMultiJob",language))+" ("+Localization.Get("LauncherCopyWord",language)+")";value.Jobs.Insert(i+1,job);RefreshJobs(i+1);}
    private void RefreshJobs(int selected=0){list.Items.Clear();for(int i=0;i<value.Jobs.Count;i++)list.Items.Add(JobText(value.Jobs[i],i));if(list.Items.Count>0)list.SelectedIndex=Math.Clamp(selected,0,list.Items.Count-1);RefreshPreview();}
    private void RefreshPreview(){preview.Image?.Dispose();preview.Image=LauncherMultiIcons.Bitmap(value,64);}
    internal async Task SelectIconAsync(string path)
    {
        if(iconPending)throw new InvalidOperationException("Icon import already pending");iconPending=true;save.Enabled=false;
        try{draft.Context.RequireSyntheticFile(path);var icon=await draft.WorkAsync(token=>icons.ImportAsync(path,token),lifetime.Token);draft.Track(icon);if(IsDisposed)return;value.CustomIcon=icon;RefreshPreview();}
        finally{iconPending=false;if(!IsDisposed)save.Enabled=true;}
    }
    protected override void Dispose(bool disposing){if(disposing&&!released){released=true;stopping.Dispose();lifetime.Cancel();ReleaseDropStaging();preview.Image?.Dispose();icons.Dispose();draft.Dispose();lifetime.Dispose();}base.Dispose(disposing);}
}
