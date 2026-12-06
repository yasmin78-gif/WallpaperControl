extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Text.Json;
using static LauncherPhase03DTests;

internal static partial class LauncherConversionTests
{
    static void DragSafety(Action<bool,string> check)
    {
        foreach(bool copy in new[]{false,true})foreach(var kind in Enum.GetValues<App.LauncherLaunchTargetKind>())using(var f=Example())
        {
            var sample=LauncherPhase04Tests.Multi(f).Jobs[0].LaunchTarget;string path=Path.Combine(f.Root,"synthetic"+(kind==App.LauncherLaunchTargetKind.ShellShortcut?".lnk":".txt"));File.WriteAllText(path,"never launched");
            var item=Single("Vollständiges Ziel");item.LaunchTarget=kind==App.LauncherLaunchTargetKind.Program?sample:new(){Kind=kind,Target=kind==App.LauncherLaunchTargetKind.Website?"https://example.invalid/fixture":kind==App.LauncherLaunchTargetKind.Folder?f.Root:path};
            f.External(d=>d.Widgets[0].Root.Items=[item]);var c=f.Context;var request=Request(f,c.Widgets[0],c.Widgets[0].Id,item,c.Widgets[1],c.Widgets[1].Id,copy);check(Wait(c.DropTreeAsync(request)).Confirmed,"All five target types support both copy and move");
            var stored=c.Widgets[1].Root.Items.Last();check(Json(((App.SingleLauncherItem)stored).LaunchTarget)==Json(item.LaunchTarget),"Exact target/arguments/working-directory/options are retained");string raw=Raw(f);Pump(c.StopAsync());using var restarted=f.Open();check(Wait(restarted.InitializeAsync()).Stored!.Raw==raw,"Normal isolated reload retains complete drag result");Pump(restarted.StopAsync());
        }
        foreach(bool copy in new[]{false,true})using(var f=Example(2))
        {
            var c=f.Context;var source=c.Widgets[0];var folder=Selected(f);var keep=folder.Content.Items[1];check(Wait(c.DropTreeAsync(Request(f,source,folder.Id,folder.Content.Items[0],c.Widgets[1],c.Widgets[1].Id,copy))).Confirmed,"Two-entry source operation succeeds");
            check(copy?Folder(c,source.Id,folder.Id).Content.Items.Count==2:App.LauncherOperations.Locate(c.Widgets[0],folder.Id)==null&&App.LauncherOperations.Locate(c.Widgets[0],keep.Id)!=null,"Only actual removal dissolves reduced source wrapper; copy never does");
        }
        using(var f=Example())
        {
            f.External(d=>{var folder=(App.FolderLauncherItem)d.Widgets[0].Root.Items[0];folder.Conversion=new(){PreviousWidgetId=Guid.NewGuid(),PreviousWidgetName="Herkunft",PreviousEnabled=false,PreviousLocked=true,FolderIcon=folder.CustomIcon,WidgetProperties=new(){AdditionalData=new(){["FutureIconPolicy"]=JsonSerializer.SerializeToElement("retain")}}};folder.OriginPresentation=App.LauncherConversions.Copy(d.Widgets[0].Presentation);folder.OriginGeometry=App.LauncherConversions.Copy(d.Widgets[0].Geometry);});
            var c=f.Context;var original=Selected(f);check(Wait(c.DropTreeAsync(Request(f,c.Widgets[0],c.Widgets[0].Id,original,c.Widgets[1],c.Widgets[1].Id,true))).Confirmed,"D11 converted folder can be copied");var stored=(App.FolderLauncherItem)c.Widgets[1].Root.Items.Last();check(Json(stored.Conversion)==Json(original.Conversion)&&Json(stored.OriginPresentation)==Json(original.OriginPresentation)&&Json(stored.OriginGeometry)==Json(original.OriginGeometry),"D11 provenance and unknown metadata are preserved exactly");check(Wait(c.InspectResourcesAsync()).RetainedPaths.Contains(original.CustomIcon!),"Shared metadata icon stays resource-protected");
            var stale=Request(f,c.Widgets[0],c.Widgets[0].Id,original,c.Widgets[1],c.Widgets[1].Id,false);f.External(d=>d.Widgets[0].Root.Items[0].Name="Geänderte Quelle");string raw=Raw(f);check(!Wait(c.DropTreeAsync(stale)).Confirmed&&Raw(f)==raw,"Changed source fingerprint cannot move an obsolete snapshot");
        }
        foreach(bool copy in new[]{false,true})using(var f=Example(1,30))
        {
            f.External(d=>{var target=d.Widgets[1];for(int i=0;i<40;i++)target.Root.Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Zieltiefe",Content=new(){Items=target.Root.Items}}];});var c=f.Context;var source=c.Widgets[0];var target=c.Widgets[1];Guid deep=All(target.Root.Items).OfType<App.FolderLauncherItem>().Last().Id;string raw=Raw(f);var request=Request(f,source,source.Id,source.Root.Items[0],target,deep,copy);check(!Wait(c.DropTreeAsync(request)).Confirmed&&Raw(f)==raw,"Combined depth budget rejects whole transaction without truncation");
        }
        using(var f=Example())
        {
            var c=f.Context;var request=Request(f,c.Widgets[0],c.Widgets[0].Id,Selected(f),c.Widgets[1],c.Widgets[1].Id,false);
            using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.SetValue(App.LauncherRegistryDocumentStore.ValueName,"{invalid",RegistryValueKind.String);
            check(Wait(c.DropTreeAsync(request)).Status==App.LauncherCommitStatus.Blocked&&c.State.Status==App.LauncherLoadStatus.Corrupt&&c.Widgets.Count==0&&!c.ProjectWidget(request.SourceWidget).Binding!.Editable&&f.Storage.Read()!.Raw=="{invalid","Changed invalid storage publishes existing fail-closed state without overwriting raw evidence");
        }
        AmbiguousDrag(check);
    }
    static void AmbiguousDrag(Action<bool,string> check)
    {
        string key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        try
        {
            var real=new App.LauncherRegistryDocumentStore(key);var legacy=new App.LauncherRegistryLegacySource(key);var identity=new App.LauncherStartupIdentity("fixture-sid",root,root,key);var session=App.LauncherRegularStartup.Prepare(identity,real,legacy,"de",_=>false);var assets=new App.LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));var store=new UnclearStore(real);
            using var repo=new App.LauncherRepository(store,new App.LauncherBackupStore(Path.Combine(root,"Backups"),assets),assets,recovery:new App.LauncherRecoveryJournal(root,session.Native!.RecoveryBinding,allowNativeLineage:true));
            var state=repo.Load();repo.Commit(state.Version!,d=>{d.Widgets[0].Root.Items=[Single("Atomar")];d.Widgets.Add(new(){Id=Guid.NewGuid(),Name="Ziel",Enabled=true});return App.LauncherOperationDecision.Applied;});state=repo.Load();var d=state.GetDocument()!;var source=d.Widgets[0];var target=d.Widgets[1];var item=source.Root.Items[0];var request=new App.LauncherTreeDrop(Guid.NewGuid(),source.Id,source.Id,item.Id,App.LauncherOperations.Fingerprint(item),target.Id,target.Id,null,false,false);store.Fail=true;
            check(repo.Commit(state.Version!,doc=>App.LauncherDragOperations.Apply(doc,request)).Status==App.LauncherCommitStatus.Indeterminate,"Actual native journal latches uncertain cross-widget write");var actual=App.LauncherRepositoryState.Decode(real.Read()).GetDocument()!;check(actual.Widgets[0].Root.Items.Count==0&&actual.Widgets[1].Root.Items.Single().Id==item.Id,"Unclear outcome still has exactly one complete moved item, never partial loss/duplication");store.Unreadable=false;check(repo.Commit(state.Version!,_=>App.LauncherOperationDecision.Applied).Status==App.LauncherCommitStatus.Blocked,"Uncertain drag never retries or rolls back automatically");
            bool blocked=false;try{App.LauncherRegularStartup.InspectExisting(identity,App.LauncherRepositoryState.Decode(real.Read()),null,assets,"de");}catch(App.LauncherRecoveryException){blocked=true;}check(blocked,"Normal startup preserves existing unresolved-recovery gate after uncertain drag");
        }
        finally{Registry.CurrentUser.DeleteSubKeyTree(key,false);Directory.Delete(root,true);}
    }
}
