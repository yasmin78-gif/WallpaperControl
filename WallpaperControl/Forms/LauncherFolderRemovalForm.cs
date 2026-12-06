namespace WallpaperControl;

internal enum LauncherFolderRemoval { Cancel, MoveEntries, DeleteContents }

internal sealed class LauncherFolderRemovalForm : Form
{
    internal LauncherFolderRemoval Choice { get; private set; }
    internal LauncherFolderRemovalForm(string folderName,int directEntries,string language,SystemWidgetStyle style,bool dark)
    {
        string L(string key)=>Localization.Get(key,language);
        Text=L("LauncherDelete");AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new(96,96);
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;ShowInTaskbar=false;
        StartPosition=FormStartPosition.CenterParent;ClientSize=new(460,directEntries>0?245:195);
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new(18),ColumnCount=1,RowCount=directEntries>0?4:3};
        layout.ColumnStyles.Add(new(SizeType.Percent,100));layout.RowStyles.Add(new(SizeType.Percent,100));Controls.Add(layout);
        layout.Controls.Add(new Label{AutoSize=false,Dock=DockStyle.Fill,Text=string.Format(L(directEntries>0?"LauncherMiniRemoveFilled":"LauncherMiniRemoveEmpty"),folderName,directEntries),UseMnemonic=false});
        Button Option(string key,string name,LauncherFolderRemoval choice)
        {
            var button=new Button{Text=L(key),Name=name,AutoSize=true,Dock=DockStyle.Fill,MinimumSize=new(0,34)};
            button.Click+=(_,_)=>{Choice=choice;DialogResult=choice==LauncherFolderRemoval.Cancel?DialogResult.Cancel:DialogResult.OK;};
            layout.RowStyles.Add(new(SizeType.AutoSize));layout.Controls.Add(button);return button;
        }
        Button? move=directEntries>0?Option("LauncherMiniMoveEntries","MoveEntries",LauncherFolderRemoval.MoveEntries):null;
        Option(directEntries>0?"LauncherMiniDeleteContents":"LauncherDelete","DeleteContents",LauncherFolderRemoval.DeleteContents);
        var cancel=Option("LauncherCancel","Cancel",LauncherFolderRemoval.Cancel);
        AcceptButton=move??cancel;CancelButton=cancel;ActiveControl=move??cancel;
        NotesDialogStyle.Apply(this,style,dark);
    }
}
