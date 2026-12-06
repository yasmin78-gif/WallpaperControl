extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static partial class LauncherConversionTests
{
    static readonly Rectangle Area=new(-1600,0,1600,1000);
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());RoundTrips(check);Metadata(check);Rejections(check);Runs(check);Ambiguous(check);Ui(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(240000))throw new TimeoutException("Conversion suite");if(error!=null)throw new Exception("Phase05 conversion",error);
    }
    static App.FolderLauncherItem Folder(App.LauncherAggregateContext c,Guid owner,Guid id)=>(App.FolderLauncherItem)App.LauncherOperations.Locate(c.Widgets.Single(w=>w.Id==owner),id)!.Value.Item;
    static string Json<T>(T value)=>JsonSerializer.Serialize(value);
    static App.SingleLauncherItem Single(string name)=>new(){Id=Guid.NewGuid(),Name=name,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/fixture"}};
    static Fixture Example(int count=3,int depth=0,string language="de")
    {
        var f=Seed(language);var multi=LauncherPhase04Tests.Multi(f,3);var sourceItems=new List<App.LauncherItem>();
        if(count>0)sourceItems.Add(Single("Einzelstarter"));
        if(count>1)sourceItems.Add(new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Unterbaum",Content=new(){Items=[Single("Tiefer Eintrag")]}});
        if(count>2)sourceItems.Add(multi);
        string icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");File.Copy(Path.Combine(f.Root,"Icons","synthetic.png"),icon);
        f.External(d=> {
            var source=d.Widgets[0];source.Name="Quellwidget";source.Presentation.IconSize=48;source.Presentation.Style=App.SystemWidgetStyle.Minimal;source.Presentation.ShowTitle=false;source.Geometry.Width=390;source.Geometry.Height=330;source.AdditionalData=new(){["FutureWidgetProperty"]=JsonSerializer.SerializeToElement("retained")};
            var folder=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Umwandlung",CustomIcon=icon,AdditionalData=new(){["FutureFolderProperty"]=JsonSerializer.SerializeToElement(17)},Content=new(){Items=sourceItems}};
            source.Root.Items=[folder,Single("Bleibt in Quelle")];
            for(int i=0;i<depth;i++)source.Root.Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Ebene "+i,Content=new(){Items=source.Root.Items}}];
            var target=d.Widgets[1];target.Name="Zielwidget";target.Enabled=true;target.Presentation.IconSize=24;target.Presentation.Style=App.SystemWidgetStyle.Glow;target.Root.Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Zielordner",Content=new(){Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Tiefes Ziel"}]}}];
            d.Widgets.Add(new(){Id=Guid.NewGuid(),Name="Unbeteiligt",Enabled=false});
        });return f;
    }
    static App.FolderLauncherItem Selected(Fixture f)=>(App.FolderLauncherItem)All(f.Context.Widgets[0].Root.Items).Single(i=>i.Name=="Umwandlung");
    static void RoundTrips(Action<bool,string> check)
    {
        foreach(int count in new[]{0,1,3})foreach(int depth in new[]{0,4,30})using(var f=Example(count,depth))
        {
            var c=f.Context;var source=c.Widgets[0];var selected=Selected(f);var folderId=selected.Id;string tree=Json(selected.Content),sourcePresentation=Json(source.Presentation),sourceGeometry=Json(source.Geometry),other=Json(c.Widgets[2]);var originalCustom=selected.CustomIcon;
            var preview=c.ProjectWidget(source.Id);preview.IconSize=64;c.Preview(preview);
            Guid newWidget=Guid.NewGuid();var result=Wait(c.FolderToWidgetAsync(source.Id,c.State.Version,selected,newWidget,Area,144));
            check(result.Confirmed&&result.CreatedWidgetId==newWidget&&c.Widgets.Count==4,"Folder-to-widget commits atomically for empty/single/mixed tree at depth "+depth);
            var widget=c.Widgets.Single(w=>w.Id==newWidget);
            check(Json(widget.Root)==tree&&App.LauncherOperations.Locate(c.Widgets.Single(w=>w.Id==source.Id),folderId)==null,"Extraction moves exact complete tree with all item/job IDs and order");
            check(All(c.Widgets.Single(w=>w.Id==source.Id).Root.Items).OfType<App.FolderLauncherItem>().Count()==Math.Max(0,depth-1),"Extraction dissolves only the directly reduced 2-to-1 ancestor and preserves higher singleton wrappers");
            check(widget.Name==selected.Name&&widget.Enabled&&Json(widget.Presentation)==sourcePresentation,"Extraction uses confirmed D11 appearance, not an open preview");
            check(Area.Contains(new Point((int)widget.Geometry.X,(int)widget.Geometry.Y))&&widget.Geometry.Width==source.Geometry.Width&&widget.Geometry.Height==source.Geometry.Height,"New activated widget retains logical size and is visible on negative-coordinate monitor area");
            check(widget.Conversion?.FolderIcon==originalCustom&&widget.Conversion!.FolderProperties!.AdditionalData!.ContainsKey("FutureFolderProperty"),"Folder icon and extension metadata survive while represented by a widget");
            check(Wait(c.InspectResourcesAsync()).RetainedPaths.Contains(originalCustom!),"Conversion provenance icon remains resource-protected");
            var target=c.Widgets.Single(w=>w.Name=="Zielwidget");bool expectedLock=widget.Locked;Guid destination=((App.FolderLauncherItem)((App.FolderLauncherItem)target.Root.Items[0]).Content.Items[0]).Id;string targetAppearance=Json(new{target.Presentation,target.Geometry,target.Enabled,target.Locked,target.AdditionalData});
            for(int round=0;round<3;round++)
            {
                Guid newFolder=Guid.NewGuid();var expected=App.LauncherAggregateContext.WidgetFingerprint(widget);result=Wait(c.WidgetToFolderAsync(widget.Id,c.State.Version,expected,target.Id,destination,newFolder,"Zurückgewandelt"));
                check(result.Confirmed&&c.Widgets.All(w=>w.Id!=widget.Id),"Widget-to-folder removes source only in confirmed aggregate");
                var stored=Folder(c,target.Id,newFolder);
                check(Json(stored.Content)==tree&&stored.Content.Items.Count==count&&stored.CustomIcon==originalCustom,"Reverse conversion preserves singleton/empty folder, order, full jobs and icon");
                check(Json(stored.OriginPresentation)==sourcePresentation&&stored.OriginGeometry!.Width==390&&stored.Conversion?.PreviousWidgetId==widget.Id&&stored.Conversion.PreviousLocked==widget.Locked,"D11 origin stores appearance, size and original widget metadata");
                target=c.Widgets.Single(w=>w.Id==target.Id);check(Json(new{target.Presentation,target.Geometry,target.Enabled,target.Locked,target.AdditionalData})==targetAppearance&&Json(c.Widgets.Single(w=>w.Name=="Unbeteiligt"))==other,"Target appearance and unrelated widget remain byte-equivalent");
                Guid extracted=Guid.NewGuid();check(Wait(c.FolderToWidgetAsync(target.Id,c.State.Version,stored,extracted,Area,192)).Confirmed,"Repeated extraction remains supported");widget=c.Widgets.Single(w=>w.Id==extracted);
                check(Json(widget.Root)==tree&&Json(widget.Presentation)==sourcePresentation&&widget.Locked==expectedLock,"Repeated D11 roundtrip restores source settings rather than destination style");
            }
            string raw=f.Storage.Read()!.Raw;Pump(c.StopAsync());using var restarted=f.Open();check(Wait(restarted.InitializeAsync()).Stored!.Raw==raw,"Restart preserves converted structure and optional Schema2 metadata exactly");Pump(restarted.StopAsync());
            check(f.Starts==0,"Conversions never dispatch a user program or multistarter");
        }
    }
    static void Metadata(Action<bool,string> check)
    {
        using(var f=Example())
        {
            f.External(d=>{d.Widgets[0].Locked=true;d.Widgets[0].Root.AdditionalData=new(){["FutureContainerProperty"]=JsonSerializer.SerializeToElement("kept")};});
            var c=f.Context;var source=c.Widgets[0];var target=c.Widgets[1];string tree=Json(source.Root),properties=Json(source.AdditionalData),other=Json(target);Guid folderId=Guid.NewGuid();
            check(Wait(c.WidgetToFolderAsync(source.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(source),target.Id,target.Id,folderId,"Metadaten")).Confirmed,"Original independent widget converts with all provenance metadata");
            var folder=Folder(c,target.Id,folderId);
            check(folder.Conversion?.PreviousWidgetId==source.Id&&folder.Conversion.PreviousWidgetName==source.Name&&folder.Conversion.PreviousEnabled==source.Enabled&&folder.Conversion.PreviousLocked==true&&Json(folder.Content)==tree,"Widget provenance and unknown container properties survive conversion");
            Guid restored=Guid.NewGuid();check(Wait(c.FolderToWidgetAsync(target.Id,c.State.Version,folder,restored,Area)).Confirmed,"Independent widget can be restored from its D11 provenance");
            var widget=c.Widgets.Single(w=>w.Id==restored);
            check(widget.Locked&&widget.Enabled&&Json(widget.AdditionalData)==properties&&Json(widget.Root)==tree,"Re-extraction restores lock and unknown widget properties without nesting provenance");
            check(Json(c.Widgets.Single(w=>w.Id==target.Id))==other,"Original destination returns to its exact pre-conversion state");
        }
        using(var f=Example())
        {
            var c=f.Context;var selected=Selected(f);Guid widgetId=Guid.NewGuid();check(Wait(c.FolderToWidgetAsync(c.Widgets[0].Id,c.State.Version,selected,widgetId,Area)).Confirmed,"Prepare icon held only in widget conversion metadata");
            Pump(c.StopAsync());var catalog=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets);Guid backup=catalog.Create(f.Storage.Read()!);File.Delete(selected.CustomIcon!);
            using var repo=f.Repository();var result=repo.Restore(backup,repo.Load().Stored!.Hash);
            var widget=repo.Load().GetDocument()!.Widgets.Single(w=>w.Id==widgetId);
            check(result.Confirmed&&File.Exists(widget.Conversion!.FolderIcon),"Explicit isolated restore imports and rewrites metadata-only folder icon");
        }
    }
    static void Rejections(Action<bool,string> check)
    {
        using var f=Example();var c=f.Context;var source=c.Widgets[0];var folder=Selected(f);var version=c.State.Version;string raw=Raw(f);var target=c.Widgets[1];
        check(!Wait(c.WidgetToFolderAsync(source.Id,version,App.LauncherAggregateContext.WidgetFingerprint(source),source.Id,source.Id,Guid.NewGuid(),"Verboten")).Confirmed&&Raw(f)==raw,"Self conversion cannot create a recursive container");
        check(!Wait(c.WidgetToFolderAsync(source.Id,version,App.LauncherAggregateContext.WidgetFingerprint(source),target.Id,Guid.NewGuid(),Guid.NewGuid(),"Fehlt")).Confirmed&&Raw(f)==raw,"Missing nested target leaves both widgets unchanged");
        check(!Wait(c.FolderToWidgetAsync(source.Id,version,folder,folder.Content.Items.OfType<App.MultiLauncherItem>().Single().Jobs[0].Id,Area)).Confirmed&&Raw(f)==raw,"New identity cannot collide with any nested multistarter job");
        check(!Wait(c.WidgetToFolderAsync(source.Id,version,App.LauncherAggregateContext.WidgetFingerprint(source),target.Id,target.Id,source.Id,"Neu")).Confirmed&&Raw(f)==raw,"New folder cannot reuse removed source widget identity");
        check(!Wait(c.WidgetToFolderAsync(source.Id,version,App.LauncherAggregateContext.WidgetFingerprint(source),target.Id,target.Id,Guid.NewGuid()," ")).Confirmed&&Raw(f)==raw,"Empty conversion name is rejected without partial changes");
        f.Storage.Fail=true;var failed=Wait(c.FolderToWidgetAsync(source.Id,version,folder,Guid.NewGuid(),Area));f.Storage.Fail=false;
        check(!failed.Confirmed&&Raw(f)==raw&&c.Widgets.Count==3,"Definite storage failure preserves source and all target identities");
        f.External(d=>d.Widgets[2].Name="Geändert");raw=Raw(f);
        check(!Wait(c.FolderToWidgetAsync(source.Id,version,folder,Guid.NewGuid(),Area)).Confirmed&&Raw(f)==raw,"Stale selection does not rebase a whole conversion onto a new document");
        var copy=(App.FolderLauncherItem)App.LauncherDocumentJson.DeepCopy(new(){Widgets=[new(){Id=source.Id,Name="Kopie",Root=new(){Items=[folder]}}]}).Widgets[0].Root.Items[0];copy.Name="Nicht bestätigt";
        check(!Wait(c.FolderToWidgetAsync(source.Id,c.State.Version,copy,Guid.NewGuid(),Area)).Confirmed&&Raw(f)==raw,"Changed folder fingerprint cannot remove another confirmed subtree");
        var sourceNow=c.Widgets[0];Guid id=Guid.NewGuid();check(Wait(c.FolderToWidgetAsync(sourceNow.Id,c.State.Version,Selected(f),id,new(-50,-40,70,60))).Confirmed,"Small positive working area is handled without out-of-monitor fallback");var created=c.Widgets.Single(w=>w.Id==id);check(new Rectangle(-50,-40,70,60).Contains(new Point((int)created.Geometry.X,(int)created.Geometry.Y)),"Tiny monitor keeps placement anchor inside actual working area");
        var bad=App.LauncherDocumentJson.Write(c.State.GetDocument()!).Replace("\"FormatVersion\":1","\"FormatVersion\":99");check(App.LauncherDocumentJson.Read(bad).Issues.Any(i=>i.Code=="UnsupportedConversionMetadata"),"Future conversion metadata is blocked and raw JSON remains available");
    }
    static void Runs(Action<bool,string> check)
    {
        using var f=Example();var c=f.Context;var clock=new LauncherPhase04Tests.Clock();int starts=0;c.ConfigureMultiForChecks((_,_)=>{starts++;return Task.CompletedTask;},(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),clock.Delay);
        var folder=Selected(f);var multi=folder.Content.Items.OfType<App.MultiLauncherItem>().Single();var run=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);string raw=Raw(f);var source=c.Widgets[0];var target=c.Widgets[1];
        check(Wait(c.FolderToWidgetAsync(source.Id,c.State.Version,folder,Guid.NewGuid(),Area)).ErrorCode=="LauncherConversionRunning"&&Raw(f)==raw,"Active source snapshot blocks extraction without D08 cancellation");
        check(Wait(c.WidgetToFolderAsync(source.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(source),target.Id,target.Id,Guid.NewGuid(),"Wartet")).ErrorCode=="LauncherConversionRunning"&&Raw(f)==raw,"Active source snapshot blocks widget removal without stopping programs");
        check(!c.StartMulti(multi.Id).Started&&starts==1,"Multi ID guard remains active throughout rejected conversions");
        for(int i=0;i<multi.Jobs.Count-1;i++)clock.Next();check(!Wait(run.Completion).Canceled&&starts==3,"Rejected conversion leaves complete original sequence running");
        using(var reservation=c.MultiRunner.TryReserveConversion(source.Id)){bool blocked=false;try{c.StartMulti(multi.Id);}catch(InvalidOperationException){blocked=true;}check(reservation!=null&&blocked,"Atomic reservation prevents a new source run during transaction boundary");}
        Guid newWidget=Guid.NewGuid();check(Wait(c.FolderToWidgetAsync(source.Id,c.State.Version,Selected(f),newWidget,Area)).Confirmed,"Conversion succeeds after run fully finishes");
        var next=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);check(c.MultiRunner.Status(multi.Id)!.WidgetId==newWidget&&!c.StartMulti(multi.Id).Started,"Next run uses new owner with preserved multi ID and repeat guard");
        source=c.Widgets.Single(w=>w.Id==source.Id);
        check(Wait(c.WidgetToFolderAsync(source.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(source),newWidget,newWidget,Guid.NewGuid(),"Zusatz")).Confirmed&&c.MultiRunner.Status(multi.Id)!.WidgetId==newWidget,"Conversion into running destination retains its unchanged snapshot owner");
        for(int i=0;i<multi.Jobs.Count-1;i++)clock.Next();check(!Wait(next.Completion).Canceled,"Unchanged destination sequence completes without conversion cancellation");
    }
    sealed class UnclearStore(App.LauncherRegistryDocumentStore inner):App.ILauncherDocumentStore
    {
        internal bool Fail,Unreadable;
        public string Identity=>inner.Identity;public IDisposable Acquire()=>inner.Acquire();
        public App.LauncherStoredValue? Read()=>Unreadable?throw new IOException("Synthetic unreadable"):inner.Read();
        public void Write(string json){inner.Write(json);if(Fail){Unreadable=true;throw new IOException("Synthetic post-write failure");}}
    }
    static void Ambiguous(Action<bool,string> check)
    {
        string key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        try
        {
            var real=new App.LauncherRegistryDocumentStore(key);var legacy=new App.LauncherRegistryLegacySource(key);var identity=new App.LauncherStartupIdentity("fixture-sid",root,root,key);var session=App.LauncherRegularStartup.Prepare(identity,real,legacy,"de",_=>false);var assets=new App.LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));var store=new UnclearStore(real);
            using var repository=new App.LauncherRepository(store,new App.LauncherBackupStore(Path.Combine(root,"Backups"),assets),assets,recovery:new App.LauncherRecoveryJournal(root,session.Native!.RecoveryBinding,allowNativeLineage:true));
            var state=repository.Load();Guid folderId=Guid.NewGuid();var populate=repository.Commit(state.Version!,d=>{d.Widgets[0].Root.Items.Add(new App.FolderLauncherItem{Id=folderId,Name="Unklar",Content=new(){Items=[Single("Bleibt")]}});return App.LauncherOperationDecision.Applied;});check(populate.Confirmed,"Prepare actual native recovery profile for uncertain conversion");
            state=repository.Load();var source=state.GetDocument()!.Widgets[0];var selected=(App.FolderLauncherItem)source.Root.Items[0];Guid created=Guid.NewGuid();store.Fail=true;var result=repository.Commit(state.Version!,d=>App.LauncherConversions.FolderToWidget(d,source.Id,selected.Id,App.LauncherOperations.Fingerprint(selected),created,new(20,20)));
            check(result.Status==App.LauncherCommitStatus.Indeterminate&&repository.Snapshot!.Stored!.Hash==state.Stored!.Hash,"Unknown conversion outcome latches writer without pretending confirmation");
            var actual=App.LauncherRepositoryState.Decode(real.Read()).GetDocument()!;check(actual.Widgets.Any(w=>w.Id==created)&&App.LauncherOperations.Locate(actual.Widgets.Single(w=>w.Id==source.Id),folderId)==null&&actual.Widgets.Single(w=>w.Id==created).Root.Items.Count==1,"Even unknown write has whole old/new document, never a partial remove-before-add");
            store.Unreadable=false;check(repository.Commit(state.Version!,_=>App.LauncherOperationDecision.Applied).Status==App.LauncherCommitStatus.Blocked,"Indeterminate conversion does not retry or automatically roll back");
            bool blocked=false;try{App.LauncherRegularStartup.InspectExisting(identity,App.LauncherRepositoryState.Decode(real.Read()),null,assets,"de");}catch(App.LauncherRecoveryException){blocked=true;}check(blocked,"Normal restart detects unresolved native journal after uncertain conversion");
        }
        finally{Registry.CurrentUser.DeleteSubKeyTree(key,false);Directory.Delete(root,true);}
    }
}
