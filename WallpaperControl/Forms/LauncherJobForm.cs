namespace WallpaperControl;
internal sealed class LauncherJobForm:Form
{
    private readonly TextBox name=new(){Dock=DockStyle.Fill},working=new(){Dock=DockStyle.Fill};
    private readonly NumericUpDown delay=new(){Maximum=int.MaxValue,Dock=DockStyle.Fill};
    private readonly CheckBox skip=new(){AutoSize=true,Checked=true};
    private readonly Label targetLabel=new(){AutoSize=true,MaximumSize=new(580,0),UseMnemonic=false};
    private readonly LauncherLaunchJob? original;
    private LauncherLaunchTarget? target;
    private readonly LauncherAggregateContext context;
    private readonly string language;
    private readonly SystemWidgetStyle style;
    private readonly bool dark;
    internal LauncherLaunchJob? Result {get;private set;}
    internal LauncherJobForm(LauncherLaunchJob? original,LauncherAggregateContext context,string language,SystemWidgetStyle style,bool dark)
    {
        this.original=original;this.context=context;this.language=language;this.style=style;this.dark=dark;
        if(original!=null){var copy=LauncherMultiRunner.Copy(new(){Id=Guid.NewGuid(),Name="job",Jobs=[original]}).Jobs[0];target=copy.LaunchTarget;name.Text=copy.Name;delay.Value=copy.DelayAfterMs;skip.Checked=copy.SkipIfRunning;working.Text=copy.LaunchTarget.WorkingDirectory;}
        string L(string key)=>Localization.Get(key,language);
        Text=L("LauncherMultiJob");AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new(96,96);ClientSize=new(640,480);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new(18),ColumnCount=1,RowCount=10};layout.ColumnStyles.Add(new(SizeType.Percent,100));Controls.Add(layout);
        void Add(Control control){control.Margin=new(3,3,3,7);layout.Controls.Add(control);}
        Add(new Label{Text=L("LauncherName"),AutoSize=true});Add(name);Add(targetLabel);
        var edit=new Button{Text=L("LauncherMultiTargetEdit"),AutoSize=true};edit.Click+=(_,_)=>EditTarget();Add(edit);
        Add(new Label{Text=L("LauncherWorkingDirectory"),AutoSize=true});Add(working);
        Add(new Label{Text=L("LauncherMultiDelay"),AutoSize=true});Add(delay);skip.Text=L("LauncherMultiSkip");Add(skip);
        var hint=new Label{Text=L("LauncherMultiProbeHint"),AutoSize=true,MaximumSize=new(590,0)};Add(hint);
        var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=46,Padding=new(16,3,0,0)};var save=new Button{Text=L("LauncherSave"),AutoSize=true};var cancel=new Button{Text=L("LauncherCancel"),AutoSize=true,DialogResult=DialogResult.Cancel};footer.Controls.AddRange([save,cancel]);Controls.Add(footer);AcceptButton=save;CancelButton=cancel;
        save.Click+=(_,_)=>
        {
            try
            {
                if(target==null)throw new ArgumentException();
                var checkedTarget=LauncherMultiTargets.FromEntry(new(Guid.NewGuid(),name.Text,target.Target,target.Arguments),target.Kind==LauncherLaunchTargetKind.Program?working.Text:null);
                target.WorkingDirectory=checkedTarget.WorkingDirectory;
                var value=original==null?new LauncherLaunchJob{Id=Guid.NewGuid()}:LauncherMultiRunner.Copy(new(){Id=Guid.NewGuid(),Name="job",Jobs=[original]}).Jobs[0];
                value.Name=string.IsNullOrWhiteSpace(name.Text)?null:name.Text.Trim();value.LaunchTarget=target;value.DelayAfterMs=(int)delay.Value;value.SkipIfRunning=skip.Checked;
                Result=value;DialogResult=DialogResult.OK;
            }
            catch(Exception ex) when(ex is ArgumentException or IOException or NotSupportedException or System.Security.SecurityException){LauncherDialogs.Message(this,L("LauncherMultiInvalidJob"),Text);}
        };
        NotesDialogStyle.Apply(this,style,dark);RefreshTarget();
    }
    private void EditTarget()
    {
        var entry=target==null?null:new LauncherEntry(Guid.NewGuid(),name.Text,target.Target,target.Arguments,CustomIcon:target.CustomIcon,Favicon:target.Favicon,FaviconFor:target.FaviconFor);
        using var editor=new LauncherEntryForm(entry,language,style,dark,draftSession:context.CreateDraft(),programOptionsOnly:true);
        if(LauncherDialogs.Show(editor,this)!=DialogResult.OK||editor.Result==null)return;
        target=LauncherMultiTargets.FromEntry(editor.Result);if(string.IsNullOrWhiteSpace(name.Text))name.Text=editor.Result.Name;RefreshTarget();
    }
    private void RefreshTarget(){working.Enabled=target?.Kind==LauncherLaunchTargetKind.Program;if(!working.Enabled)working.Text="";skip.Enabled=target?.Kind is LauncherLaunchTargetKind.Program or LauncherLaunchTargetKind.ShellShortcut;targetLabel.Text=target==null?Localization.Get("LauncherMultiChooseTarget",language):Localization.Get("LauncherTarget",language)+": "+target.Target;}
}
