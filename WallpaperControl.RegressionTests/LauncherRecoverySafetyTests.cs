extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Nodes;
using static LauncherPhase03DTests;

internal static partial class LauncherRecoveryTests
{
    static void Matrix(Action<bool,string> check)
    {
        using(var f=new Profile())
        {
            f.Change("Sicherung");string binding=f.Origin.Binding(f.Root);var id=App.LauncherRecoverySafety.Capture(f.Root,binding,f.Store.Read());string extra=Path.Combine(App.LauncherRecoverySafety.Location(f.Root,id),"payload","unexpected.txt");File.WriteAllText(extra,"Unlisted evidence");bool blocked=false;try{App.LauncherRecoverySafety.Read(f.Root,id,binding);}catch(IOException){blocked=true;}check(blocked,"Protected recovery snapshot rejects additional unlisted payload files");
        }
        foreach(bool missing in new[]{false,true})using(var f=new Profile())
        {
            string original=f.Store.Read()!.Raw;File.Delete(Path.Combine(f.Root,App.LauncherNativeProfile.CompleteFile));if(missing)using(RegistryKey key=Registry.CurrentUser.CreateSubKey(f.Key))key.DeleteValue(App.LauncherRegistryDocumentStore.ValueName);
            var service=f.Service();var d=service.Diagnose();check(d.ContinueKind=="NativeInitialize"&&!d.Healthy&&d.FrozenCounts?.Widgets==1,"Native bootstrap offers only its existing proven initial document");check(service.Execute(d).Confirmed&&f.Store.Read()!.Raw==original&&f.Starts(),"Native bootstrap completion preserves exact original IDs without fabricating origin");
        }
        foreach(bool pending in new[]{false,true})using(var f=new Profile(true))
        {
            string original=f.Store.Read()!.Raw;var package=f.Origin.MigrationPackage!;using(RegistryKey key=Registry.CurrentUser.CreateSubKey(f.Key))key.DeleteValue(App.LauncherRegistryDocumentStore.ValueName);
            if(pending)Directory.Move(Path.Combine(f.Root,"Backups",package.Manifest.Id.ToString("N")),Path.Combine(f.Root,"Backups",".pending-"+package.Manifest.Id.ToString("N")));
            var service=f.Service();var d=service.Diagnose();check(d.ContinueKind=="MigrationInitialize"&&d.FrozenCounts?.Singles==1,"Interrupted legacy bootstrap uses only the existing protected exact plan");check(service.Execute(d).Confirmed&&f.Store.Read()!.Raw==original&&f.Starts(),"Explicit legacy-plan completion does not remigrate or regenerate identities");
        }
        foreach(bool migrated in new[]{false,true})using(var f=new Profile(migrated))
        {
            string icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");Directory.CreateDirectory(Path.GetDirectoryName(icon)!);using(var image=new Bitmap(24,24))image.Save(icon);using(var repo=f.Repository()){repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Root.Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Herkunft",CustomIcon=icon,Conversion=new(){PreviousWidgetId=Guid.NewGuid(),PreviousWidgetName="Ursprung",PreviousLocked=true,FolderIcon=icon},Content=new(){Items=[new App.MultiLauncherItem{Id=Guid.NewGuid(),Name="Aufträge",Jobs=[new(){Id=Guid.NewGuid(),DelayAfterMs=250,SkipIfRunning=true,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target="synthetic.exe",Arguments="secret-not-in-export",WorkingDirectory=f.Root}}]}]}}];return App.LauncherOperationDecision.Applied;});}
            string tree=App.LauncherOperations.Fingerprint(App.LauncherRepositoryState.Decode(f.Store.Read()).GetDocument()!.Widgets[0].Root.Items[0]);f.Change("Nach Sicherung");File.Delete(icon);f.Store.Write("{corrupt");var service=f.Service();var d=service.Diagnose();var selected=d.Backups.OrderByDescending(b=>b.Revision).First();check(selected.Resources>0&&selected.Counts.Multis==1,"Backup summary reports actual full nested D11/multi contents and resources");check(service.Execute(d,selected.Id).Confirmed&&f.Starts(),"Missing managed icon is restored to a new safe managed file");var restored=(App.FolderLauncherItem)App.LauncherRepositoryState.Decode(f.Store.Read()).GetDocument()!.Widgets[0].Root.Items[0];check(restored.Id==JsonDocument.Parse(tree).RootElement.GetProperty("Id").GetGuid()&&restored.Conversion!.PreviousLocked==true&&restored.Conversion.FolderIcon==restored.CustomIcon&&File.Exists(restored.CustomIcon),"Restore preserves active IDs and D11 provenance while rewriting all icon references");var multi=(App.MultiLauncherItem)restored.Content.Items[0];check(multi.Jobs[0].DelayAfterMs==250&&multi.Jobs[0].SkipIfRunning&&multi.Jobs[0].LaunchTarget.Arguments=="secret-not-in-export","Nested job identity/options/private arguments survive internally");check(!JsonSerializer.Serialize(service.Export(service.Diagnose())).Contains("secret-not-in-export"),"Private launch arguments are absent from diagnosis export");
        }
        foreach(string mutation in new[]{"foreign-binding","broken-intent","unknown-file","missing-origin","bad-native-completion","incompatible-backup","corrupt-backup"})using(var f=new Profile())
        {
            f.Change("Eins");f.Change("Zwei");string raw=f.Store.Read()!.Raw;
            if(mutation=="foreign-binding"){var file=Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json")[0];Rewrite(file,p=>p["Binding"]=new string('A',64));}
            if(mutation=="broken-intent")File.WriteAllText(Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json")[0],"{broken");
            if(mutation=="unknown-file")File.WriteAllText(Path.Combine(f.Root,"Recovery","unexpected.txt"),"unknown");
            if(mutation=="missing-origin")File.Delete(Path.Combine(f.Root,App.LauncherNativeProfile.OriginFile));
            if(mutation=="bad-native-completion")File.WriteAllText(Path.Combine(f.Root,App.LauncherNativeProfile.CompleteFile),"{broken");
            if(mutation is "incompatible-backup" or "corrupt-backup"){var path=Directory.GetDirectories(Path.Combine(f.Root,"Backups"))[0];File.WriteAllText(Path.Combine(path,"manifest.json"),"{broken");f.Store.Write("{broken");}
            var d=f.Service().Diagnose();check(mutation.Contains("backup")?d.Backups.Count<=1:d.ContinueKind==null&&!d.CanRestore,"Invalid or foreign evidence is never offered as safe continuation: "+mutation);check(mutation.Contains("backup")||f.Store.Read()!.Raw==raw,"Diagnosis preserves raw evidence for "+mutation);
        }
        using(var f=new Profile())
        {
            f.Change("Eins");f.Change("Zwei");var dirs=Directory.GetDirectories(Path.Combine(f.Root,"Backups"));File.WriteAllText(Path.Combine(dirs[0],"manifest.json"),"{broken");f.Store.Write("{broken");var service=f.Service();var d=service.Diagnose();check(d.CanRestore&&d.InvalidBackups==1,"Bad package is excluded while an independently proven backup remains selectable");check(service.Execute(d,d.Backups.First().Id).Confirmed&&f.Starts()&&Directory.GetDirectories(Path.Combine(f.Root,App.LauncherRecoverySafety.Folder),"quarantine",SearchOption.AllDirectories).Length==1,"Bad package is protected and quarantined, never deleted to fake validity");
        }
        using(var f=new Profile())
        {
            f.Change("Eins");f.Change("Zwei");var service=f.Service();var d=service.Diagnose();var diff=service.Compare(d,d.Backups.OrderBy(b=>b.Revision).First().Id);check(diff!=null&&diff.ChangedPresentation==1,"Readable preview computes concrete widget-setting differences");
            using var context=App.LauncherAggregateContext.CreateRegularFixture(f.Key,f.Root,"de",_=>false);bool blocked=false;try{service.Diagnose();}catch(IOException){blocked=true;}check(blocked,"Recovery refuses access while a normal aggregate owns the store");Pump(context.StopAsync());
        }
        using(var f=new Profile()){bool denied=false;try{new App.LauncherRecoveryService(f.Identity,f.Store,new App.LauncherRegistryLegacySource(f.Key+"x"),()=>{},"de");}catch(IOException){denied=true;}check(denied,"Foreign legacy adapter cannot be attached to a profile identity");}
        using(var f=new Profile())
        {f.Change("Eins");f.Change("Zwei");string raw=f.Store.Read()!.Raw;f.Change("Nicht angewandt",point:p=>{if(p=="BackupComplete")throw new IOException();});var service=f.Service();var d=service.Diagnose();check(d.ContinueKind==null&&d.Backups.Any(b=>b.Revision==2),"Backup-before-intent interruption offers current proven bytes without inventing a historical intent");check(service.Execute(d,d.Backups.Single(b=>b.Revision==2).Id).Confirmed&&App.LauncherRepositoryState.Decode(f.Store.Read()).GetDocument()!.Widgets[0].Name=="Zwei"&&f.Starts(),"Explicit checkpoint restore resolves an orphan prepared backup without reapplying a mutation");}
        using(var f=new Profile())using(var other=new Profile())
        {f.Change("Eigene Sicherung");other.Change("Fremde Sicherung");var source=Directory.GetDirectories(Path.Combine(other.Root,"Backups"))[0];var destination=Path.Combine(f.Root,"Backups",Path.GetFileName(source));Directory.CreateDirectory(destination);foreach(var file in Directory.GetFiles(source))File.Copy(file,Path.Combine(destination,Path.GetFileName(file)));var foreign=Guid.Parse(Path.GetFileName(source));check(f.Service().Diagnose().Backups.All(b=>b.Id!=foreign),"A valid native backup from a different profile is excluded without matching bound witnesses");}
    }
    static void Rewrite(string file,Action<JsonObject> patch)
    {
        var envelope=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(file))!;var payload=JsonNode.Parse(envelope["Payload"])!.AsObject();patch(payload);string text=payload.ToJsonString();File.WriteAllText(file,JsonSerializer.Serialize(new{Payload=text,Hash=App.LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes(text))}));
    }
}
