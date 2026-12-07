namespace WallpaperControl;
// One-time consent; constructing this form never changes a profile.
internal sealed class LauncherRecoveryTransitionForm:Form
{
    private readonly CheckBox confirmation=new(){AutoSize=true};
    private readonly Button execute=new(){AutoSize=true,Enabled=false},cancel=new(){AutoSize=true,DialogResult=DialogResult.Cancel};
    internal LauncherRecoveryTransitionForm(string language,bool dark)
    {
        string L(string key)=>Localization.Get(key,language);
        Text=L("RecoveryBasisTransitionTitle");ClientSize=new(620,300);MinimumSize=new(540,300);AutoScaleDimensions=new(96,96);AutoScaleMode=AutoScaleMode.Dpi;StartPosition=FormStartPosition.CenterParent;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new(20),ColumnCount=1,RowCount=3};layout.RowStyles.Add(new(SizeType.Percent,100));layout.RowStyles.Add(new(SizeType.AutoSize));layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.Controls.Add(new Label{Text=L("RecoveryBasisTransitionBody"),Dock=DockStyle.Fill,AutoSize=false},0,0);confirmation.Text=L("RecoveryBasisTransitionConfirm");confirmation.Margin=new(0,12,0,12);layout.Controls.Add(confirmation,0,1);
        var buttons=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};execute.Text=L("RecoveryBasisTransitionExecute");cancel.Text=L("RecoveryExit");buttons.Controls.AddRange([execute,cancel]);layout.Controls.Add(buttons,0,2);Controls.Add(layout);
        confirmation.CheckedChanged+=(_,_)=>execute.Enabled=confirmation.Checked;execute.Click+=(_,_)=>{if(confirmation.Checked)DialogResult=DialogResult.OK;};AcceptButton=execute;CancelButton=cancel;NotesDialogStyle.Apply(this,SystemWidgetStyle.Glow,dark);
    }
}
