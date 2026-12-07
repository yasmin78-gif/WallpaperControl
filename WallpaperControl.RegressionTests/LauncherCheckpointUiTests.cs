extern alias WallpaperApp;

using App=WallpaperApp::WallpaperControl;

using System.Reflection;

using System.Windows.Forms;

internal static partial class LauncherCheckpointTests

{

    private static void Sta(Action action){Exception? error=null;var thread=new Thread(()=>{try{action();}catch(Exception ex){error=ex;}});thread.SetApartmentState(ApartmentState.STA);thread.Start();thread.Join();if(error!=null)throw error;}

    internal static void Ui(Action<bool,string> check)=>Sta(()=>

    {

        foreach(string language in new[]{"de","en"})foreach(bool dark in new[]{false,true})

        {

            using var form=new App.LauncherRecoveryTransitionForm(language,dark);form.Show();Application.DoEvents();var confirmation=(CheckBox)typeof(App.LauncherRecoveryTransitionForm).GetField("confirmation",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(form)!;var execute=(Button)typeof(App.LauncherRecoveryTransitionForm).GetField("execute",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(form)!;

            check(!confirmation.Checked&&!execute.Enabled,"One-time transition cannot be accepted by default in "+language+" / dark="+dark);confirmation.Checked=true;check(execute.Enabled,"Explicit checked consent enables transition");confirmation.Checked=false;check(!execute.Enabled,"Removing consent disables transition again");form.Close();

        }

        using var f=new LauncherRecoveryTests.Profile();f.Change("UI seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);f.Change("UI later");check(f.Service().Diagnose().BasisStatus=="RecoveryCheckpointConfirmed"&&f.Service().Diagnose().ActiveTransactions==1,"Healthy new basis diagnosis explains confirmed generations and current journal count");f.Store.Write("{broken");using var recovery=new App.LauncherRecoveryForm(f.Service(),"de",true);recovery.Show();Application.DoEvents();check(!f.Service().Diagnose().Healthy&&f.Service().Diagnose().CanRestore,"Existing recovery wizard displays new independently attested basis without executing recovery");check(((Label)typeof(App.LauncherRecoveryForm).GetField("summary",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(recovery)!).Text.Contains(App.Localization.Get("RecoveryCheckpointReview","de")),"Recovery wizard explains unresolved new basis without claiming a confirmed checkpoint");recovery.Close();

    });

    internal static void Preview()=>Sta(()=>

    {

        using var host=new Form{Text="Synthetische Checkpoint-Abnahme – keine produktiven Daten",ClientSize=new(600,180),StartPosition=FormStartPosition.CenterScreen};var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new(20)};host.Controls.Add(buttons);var transition=new Button{Text="Altprofilübergang",AutoSize=true};var restore=new Button{Text="Wiederherstellung",AutoSize=true};buttons.Controls.AddRange([transition,restore]);

        transition.Click+=(_,_)=>{using var f=new LauncherRecoveryTests.Profile(true);f.Change("Synthetischer Altbestand");try{App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,host,"de",true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);}catch(OperationCanceledException){}};

        var scenarios=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=510};scenarios.Items.AddRange(["Beschädigtes synthetisches Dokument","Unterbrochene Transaktion – alter Stand","Unterbrochene Transaktion – neuer Stand","Unterbrochene Wiederherstellung","Fremde Profilbindung","Gesperrter Speicherzugriff"]);scenarios.SelectedIndex=0;buttons.Controls.Add(scenarios);

        restore.Click+=(_,_)=>

        {

            using var f=new LauncherRecoveryTests.Profile();Enable(f);f.Change("Synthetischer späterer Stand");FileStream? blocked=null;

            try

            {

                int choice=scenarios.SelectedIndex;

                if(choice is 0 or 3)f.Store.Write("{broken");

                if(choice is 1 or 2)f.Change("Nicht doppelt anwenden",point:p=>{if(p==(choice==1?"RecoveryPrepared":"BeforeReadback"))throw new IOException("Synthetic interrupted transaction");});

                if(choice==3){var interrupted=f.Service(p=>{if(p=="BasisRecoveryPrepared")throw new IOException("Synthetic interrupted restore");});var diagnosis=interrupted.Diagnose();try{interrupted.Execute(diagnosis,diagnosis.Backups.First().Id);}catch(IOException){}}

                if(choice==4){var head=new App.LauncherRecoveryBasis(f.Root,f.Binding).Current();File.WriteAllBytes(Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,"head0.json"),App.LauncherRecoveryCodec.Encode(head with{Binding="foreign-synthetic-profile"}));}

                if(choice==5)blocked=new FileStream(Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,"head0.json"),FileMode.Open,FileAccess.Read,FileShare.None);

                using var recovery=new App.LauncherRecoveryForm(f.Service(),"de",true);App.LauncherDialogs.Show(recovery,host);

            }

            finally{blocked?.Dispose();}

        };Application.Run(host);

    });

}

