extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using static LauncherPhase03DTests;

internal static partial class LauncherRecoveryTests
{
    internal static void Ui(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        foreach(string language in new[]{"de","en","fr","es","ja"})foreach(bool dark in new[]{false,true})
        {
            using(var f=new Profile())
            {
                f.Change("Offen",point:p=>{if(p=="RecoveryPrepared")throw new IOException();});string raw=f.Store.Read()!.Raw;var before=App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root));using var form=new App.LauncherRecoveryForm(f.Service(),language,dark);form.Show();Application.DoEvents();
                check(form.Text==App.Localization.Get("RecoveryTitle",language)&&Field<TabControl>(form,"steps").TabPages.Count==5,"Actual recovery wizard has five localized steps in both themes");
                if(language=="de"){Capture(form,dark?"01-diagnosis-dark.png":"02-diagnosis-light.png");Field<TabControl>(form,"steps").SelectedIndex=1;Capture(form,dark?"03-continuation-dark.png":"04-continuation-light.png");}
                Field<TabControl>(form,"steps").SelectedIndex=3;check(!Field<Button>(form,"execute").Enabled,"Recovery cannot execute without explicit preview confirmation");Field<CheckBox>(form,"confirmation").Checked=true;check(Field<Button>(form,"execute").Enabled&&form.CancelButton!=null,"Confirmation and keyboard cancel are available before writing");form.Close();check(f.Store.Read()!.Raw==raw&&App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root))==before,"Cancel closes actual wizard without creating files or changing data");
            }
            using(var f=new Profile())
            {
                f.Change("Sicherung");f.Change("Später");f.Store.Write("{broken");using var form=new App.LauncherRecoveryForm(f.Service(),language,dark);form.Show();Application.DoEvents();Field<TabControl>(form,"steps").SelectedIndex=2;
                check(Field<ListBox>(form,"backups").Items.Count>0,"Actual backup selector offers only verified V2 choices");if(language=="de")Capture(form,dark?"05-backup-dark.png":"06-backup-light.png");Field<TabControl>(form,"steps").SelectedIndex=3;check(Field<Label>(form,"preview").Text.Contains(App.Localization.Get("RecoveryLaterLoss",language))&&Field<Label>(form,"preview").Text.Contains(App.Localization.Get("RecoveryUnknown",language)),"Preview warns about later loss and unknown differences for corrupt data");
                if(language=="de")Capture(form,dark?"07-preview-dark.png":"08-preview-light.png");Field<CheckBox>(form,"confirmation").Checked=true;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());Pump((Task)Invoke(form,"ExecuteAsync")!);check(form.Recovered&&f.Starts(),"Actual wizard execution ends only after fully verified recovery and normal restart");var normal=Field<Button>(form,"normal");check(normal.Visible&&normal.Enabled&&normal.IsHandleCreated&&GetWindowThreadProcessId(normal.Handle,out _)==GetCurrentThreadId()&&form.AcceptButton==normal&&form.ClientRectangle.Contains(form.RectangleToClient(normal.RectangleToScreen(normal.ClientRectangle))),"Verified result exposes a visible enabled keyboard-accessible normal-start button");if(language=="de")Capture(form,dark?"09-success-dark.png":"10-success-light.png");form.Close();
            }
        }
        foreach(bool dark in new[]{false,true})using(var f=new Profile())
        {
            f.Change("Sicherung");f.Change("Später");f.Store.Write("{broken");var failed=f.Service(p=>{if(p=="RecoveryActionPrepared")throw new IOException("Isolated interruption");});var before=failed.Diagnose();try{failed.Execute(before,before.Backups.First().Id);}catch(IOException){}using var form=new App.LauncherRecoveryForm(f.Service(),"de",dark);form.Show();Application.DoEvents();Field<TabControl>(form,"steps").SelectedIndex=3;check(Field<Label>(form,"preview").Text.Contains(App.Localization.Get("RecoveryLaterLoss","de"))&&Field<Label>(form,"preview").Text.Contains(App.Localization.Get("RecoverySelected","de")),"Resumed restore still previews its frozen target and warns about possible data loss");check(Field<ListBox>(form,"backups").Items.Count==1&&!Field<Button>(form,"execute").Enabled,"Resumed restore exposes its verified frozen package and requires fresh explicit confirmation");form.Close();
        }
        foreach(bool dark in new[]{false,true})foreach(int dpi in new[]{96,120,144,192})using(var f=new Profile()){f.Change("Vorher");File.WriteAllText(Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json")[0],"{broken");using var form=new App.LauncherRecoveryForm(f.Service(),"de",dark);form.Scale(new SizeF(dpi/96f,dpi/96f));form.Show();Application.DoEvents();check(Field<ListBox>(form,"options").Items.Count==0&&!Field<Button>(form,"execute").Enabled,"Unresolvable evidence offers no writes at synthetic DPI "+dpi);if(dpi==96)Capture(form,dark?"11-unresolved-dark.png":"12-unresolved-light.png");form.Close();}
        }catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(240000))throw new TimeoutException("Recovery UI suite");if(error!=null)throw new Exception("Recovery UI",error);
    }
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
    [DllImport("user32.dll", SetLastError=true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PrintWindow(IntPtr window,IntPtr device,uint flags);
    private static void Capture(Form form,string name){form.PerformLayout();form.Refresh();Application.DoEvents();string root="docs/validation/quicklauncher-07ab";Directory.CreateDirectory(root);using var bitmap=new Bitmap(form.Width,form.Height);using(var graphics=Graphics.FromImage(bitmap)){var device=graphics.GetHdc();try{if(!PrintWindow(form.Handle,device,2))throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());}finally{graphics.ReleaseHdc(device);}}bitmap.Save(Path.Combine(root,name));}
    internal static void Preview()
    {
        App.Localization.RefreshAvailableLanguages();using var host=new Form{Text="Synthetische Recovery-Prüfung – isolierte Wegwerfdaten",ClientSize=new(580,170),StartPosition=FormStartPosition.CenterScreen};var scenarios=new ComboBox{Left=18,Top=20,Width=540,DropDownStyle=ComboBoxStyle.DropDownList};scenarios.Items.AddRange(["Offener alter Stand","Offener neuer Stand","Beschädigtes Dokument mit Sicherungen","Nicht auflösbare Belege","Gesunder Stand","Unterbrochene Wiederherstellung"]);scenarios.SelectedIndex=0;var dark=new CheckBox{Left=18,Top=65,Text="Dunkles Design",Checked=true,AutoSize=true};var open=new Button{Left=18,Top=105,Text="Assistent mit neuem Testprofil öffnen",AutoSize=true};host.Controls.AddRange([scenarios,dark,open]);
        open.Click+=(_,_)=>{using var f=new Profile();f.Change("Synthetische Sicherung");if(scenarios.SelectedIndex==0)f.Change("Offen",point:p=>{if(p=="RecoveryPrepared")throw new IOException();});if(scenarios.SelectedIndex==1)f.Change("Offen",point:p=>{if(p=="BeforeReadback")throw new IOException();});if(scenarios.SelectedIndex==2){f.Change("Später");f.Store.Write("{broken");}if(scenarios.SelectedIndex==3)File.WriteAllText(Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json")[0],"{broken");if(scenarios.SelectedIndex==5){f.Change("Später");f.Store.Write("{broken");var interrupted=f.Service(p=>{if(p=="RecoveryActionPrepared")throw new IOException("Synthetic interruption");});var ticket=interrupted.Diagnose();try{interrupted.Execute(ticket,ticket.Backups.First().Id);}catch(IOException){}}using var form=new App.LauncherRecoveryForm(f.Service(),"de",dark.Checked);App.LauncherDialogs.Show(form,host);};Application.Run(host);
    }
}
