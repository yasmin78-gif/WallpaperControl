using System.Text.Json;
namespace WallpaperControl;
internal sealed class LauncherRecoveryForm:Form
{
    private readonly LauncherRecoveryService service;private readonly string language;
    private LauncherRecoveryDiagnosis diagnosis;
    private readonly TabControl steps=new(){Dock=DockStyle.Fill};
    private readonly Label summary=new(){AutoSize=true},preview=new(){AutoSize=true},result=new(){AutoSize=true};
    private readonly ListBox options=new(){Dock=DockStyle.Fill,HorizontalScrollbar=true},backups=new(){Dock=DockStyle.Fill,HorizontalScrollbar=true};
    private readonly Label backupDetails=new(){Dock=DockStyle.Bottom,Height=130,Padding=new(4),AutoEllipsis=false};
    private readonly CheckBox confirmation=new(){AutoSize=true};private readonly Button execute=new(){AutoSize=true},next=new(){AutoSize=true},back=new(){AutoSize=true},exit=new(){AutoSize=true},normal=new(){AutoSize=true};
    private readonly ProgressBar progress=new(){Dock=DockStyle.Bottom,Height=16,Visible=false,Style=ProgressBarStyle.Marquee};
    private bool busy,recovered;
    private sealed record Choice(string Key,string Text){public override string ToString()=>Text;}
    private sealed record BackupChoice(LauncherRecoveryBackup Backup,string Text){public override string ToString()=>Text;}
    internal bool Recovered=>recovered;
    internal LauncherRecoveryForm(LauncherRecoveryService service,string language,bool dark)
    {
        this.service=service;this.language=language;diagnosis=service.Diagnose();Text=L("RecoveryTitle");ClientSize=new(780,610);MinimumSize=new(660,540);AutoScaleDimensions=new(96,96);AutoScaleMode=AutoScaleMode.Dpi;StartPosition=FormStartPosition.CenterScreen;ShowInTaskbar=true;MaximizeBox=false;
        var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new(16,8,16,8)};back.Text=L("RecoveryBack");next.Text=L("RecoveryNext");execute.Text=L("RecoveryExecute");exit.Text=L("RecoveryExit");normal.Text=L("RecoveryNormalStart");footer.Controls.AddRange([back,next,execute,normal,exit]);Controls.Add(steps);Controls.Add(progress);Controls.Add(footer);
        for(int i=1;i<=5;i++)steps.TabPages.Add(new TabPage(L("RecoveryStep"+i)){Padding=new(18)});
        var diagnosisLayout=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};diagnosisLayout.Controls.Add(summary);var recheck=new Button{Text=L("RecoveryRecheck"),AutoSize=true};var export=new Button{Text=L("RecoveryExport"),AutoSize=true};diagnosisLayout.Controls.AddRange([recheck,export]);steps.TabPages[0].Controls.Add(diagnosisLayout);steps.TabPages[1].Controls.Add(options);steps.TabPages[2].Controls.Add(backups);steps.TabPages[2].Controls.Add(backupDetails);
        var previewLayout=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};confirmation.Text=L("RecoveryConfirm");previewLayout.Controls.AddRange([preview,confirmation]);steps.TabPages[3].Controls.Add(previewLayout);steps.TabPages[4].Controls.Add(result);
        recheck.Click+=(_,_)=>{diagnosis=service.Diagnose();RefreshDiagnosis();};export.Click+=(_,_)=>{using var picker=new SaveFileDialog{Filter="JSON (*.json)|*.json",FileName="WallpaperControl-diagnosis.json"};if(LauncherDialogs.Pick(picker,this)==DialogResult.OK)try{File.WriteAllText(picker.FileName,JsonSerializer.Serialize(service.Export(diagnosis),new JsonSerializerOptions{WriteIndented=true}));}catch(IOException){LauncherDialogs.Message(this,L("RecoveryFailed"));}};
        back.Click+=(_,_)=>steps.SelectedIndex=Math.Max(0,steps.SelectedIndex-1);normal.Click+=(_,_)=>{if(!busy&&(diagnosis.Healthy||recovered))DialogResult=DialogResult.OK;};next.Click+=(_,_)=>steps.SelectedIndex=Math.Min(3,steps.SelectedIndex+1);exit.Click+=(_,_)=>{if(!busy){DialogResult=DialogResult.Cancel;Close();}};
        options.SelectedIndexChanged+=(_,_)=>{confirmation.Checked=false;RefreshPreview();};backups.SelectedIndexChanged+=(_,_)=>{confirmation.Checked=false;RefreshPreview();};confirmation.CheckedChanged+=(_,_)=>RefreshNavigation();steps.SelectedIndexChanged+=(_,_)=>{RefreshPreview();RefreshNavigation();};execute.Click+=async(_,_)=>await ExecuteAsync();Resize+=(_,_)=>UpdateWidths();
        NotesDialogStyle.Apply(this,SystemWidgetStyle.Glow,dark);FormClosing+=(_,e)=>{if(busy)e.Cancel=true;};RefreshDiagnosis();CancelButton=exit;AcceptButton=next;
    }
    private string L(string key)=>Localization.Get(key,language);
    private string Counts(LauncherRecoveryCounts? counts)=>counts==null?L("RecoveryUnknown"):string.Format(L("RecoveryCounts"),counts.Widgets,counts.Singles,counts.Folders,counts.Multis);
    private string? Selected=>options.SelectedItem is Choice choice?choice.Key:null;
    private void UpdateWidths(){int width=Math.Max(240,ClientSize.Width-84);summary.MaximumSize=preview.MaximumSize=result.MaximumSize=new(width,0);confirmation.MaximumSize=new(width,0);}
    private void RefreshDiagnosis()
    {
        options.Items.Clear();backups.Items.Clear();confirmation.Checked=false;
        summary.Text=L(diagnosis.Status)+"\n\n"+L(diagnosis.Readable?"RecoveryReadable":"RecoveryUnreadable")+"\n"+Counts(diagnosis.Counts)+"\n\n"+L(diagnosis.ResourcesComplete?"RecoveryResourcesOk":"RecoveryResourcesUnknown")+"\n"+string.Format(L("RecoveryExcluded"),diagnosis.Backups.Count,diagnosis.InvalidBackups);
        if(diagnosis.BasisStatus is {} basisStatus)summary.Text+="\n\n"+L(basisStatus);
        if(diagnosis.ActiveTransactions is {} transactions)summary.Text+="\n"+string.Format(L("RecoveryCheckpointJournalCount"),transactions);
        if(diagnosis.ContinueKind!=null)options.Items.Add(new Choice("Continue",L(diagnosis.PendingAction!=null?"RecoveryResume":"RecoveryContinue")));
        if(diagnosis.CanRestore)options.Items.Add(new Choice("Restore",L("RecoveryRestore")));
        if(options.Items.Count==0&&!diagnosis.Healthy)summary.Text+="\n\n"+L("RecoveryNoOptions");
        foreach(var backup in diagnosis.Backups)backups.Items.Add(new BackupChoice(backup,backup.Created.ToLocalTime().ToString("g")+" · "+string.Format(L("RecoveryBackupRevision"),backup.Revision)+" · "+backup.Id.ToString("N")[..8]));
        if(options.Items.Count>0)options.SelectedIndex=0;if(backups.Items.Count>0)backups.SelectedIndex=0;UpdateWidths();RefreshPreview();RefreshNavigation();
    }
    private void RefreshPreview()
    {
        if(backups.SelectedItem is BackupChoice detail)backupDetails.Text=Counts(detail.Backup.Counts)+"\n"+L("RecoveryValidated")+"\n"+string.Format(L("RecoveryResourceCount"),detail.Backup.Resources)+(detail.Backup.External?"\n"+L("RecoveryExternal"):"");else backupDetails.Text="";
        if(diagnosis.ResumingRestore)preview.Text=L("RecoveryPreviewRestore")+"\n\n"+L("RecoveryCurrent")+": "+Counts(diagnosis.Counts)+"\n"+L("RecoverySelected")+": "+Counts(diagnosis.FrozenCounts)+"\n\n"+L("RecoveryLaterLoss")+"\n"+L("RecoveryExternal")+"\n\n"+L("RecoveryRestart");
        else if(Selected=="Restore"&&backups.SelectedItem is BackupChoice selected){preview.Text=L("RecoveryPreviewRestore")+"\n\n"+L("RecoveryCurrent")+": "+Counts(diagnosis.Counts)+"\n"+L("RecoverySelected")+": "+Counts(selected.Backup.Counts)+"\n\n"+L("RecoveryLaterLoss")+"\n"+L("RecoveryExternal")+"\n\n"+L("RecoveryRestart");var differences=service.Compare(diagnosis,selected.Backup.Id);preview.Text+="\n\n"+(differences==null?L("RecoveryUnknown"):string.Format(L("RecoveryDifferences"),differences.RemovedWidgets,differences.AddedWidgets,differences.RemovedItems,differences.AddedItems,differences.ChangedItems,differences.ChangedPresentation));}
        else preview.Text=L("RecoveryPreviewContinue")+"\n\n"+Counts(diagnosis.FrozenCounts??diagnosis.Counts)+"\n\n"+L("RecoveryRestart");if(!diagnosis.Readable&&Selected!="Restore"&&!diagnosis.ResumingRestore)preview.Text+="\n\n"+L("RecoveryUnknown");RefreshNavigation();
    }
    private void RefreshNavigation()
    {
        steps.Enabled=!busy;back.Enabled=!busy&&steps.SelectedIndex>0&&steps.SelectedIndex<4;next.Enabled=!busy&&steps.SelectedIndex<3;next.Text=L("RecoveryNext");normal.Visible=diagnosis.Healthy||recovered;normal.Enabled=!busy;execute.Enabled=!busy&&!recovered&&steps.SelectedIndex==3&&confirmation.Checked&&Selected!=null&&(Selected!="Restore"||backups.SelectedItem!=null);execute.Visible=steps.SelectedIndex==3;exit.Enabled=!busy;confirmation.Enabled=!busy;options.Enabled=backups.Enabled=!busy;AcceptButton=busy?null:recovered?normal:steps.SelectedIndex==3?execute:next;
    }
    private async Task ExecuteAsync()
    {
        if(!execute.Enabled)return;busy=true;steps.SelectedIndex=4;progress.Visible=true;result.Text=L("RecoveryBusy");RefreshNavigation();AcceptButton=null;
        try{var selected=Selected=="Restore"&&backups.SelectedItem is BackupChoice item?(Guid?)item.Backup.Id:null;recovered=await Task.Run(()=>{var outcome=service.Execute(diagnosis,selected);return outcome.Confirmed&&service.Diagnose().Healthy;});result.Text=L(recovered?"RecoverySucceeded":"RecoveryFailed");}
        catch(Exception){result.Text=L("RecoveryFailed");}
        finally{busy=false;progress.Visible=false;RefreshNavigation();if(recovered){next.Visible=false;normal.Visible=true;normal.Enabled=true;AcceptButton=normal;}else{next.Visible=false;}}
    }
}
