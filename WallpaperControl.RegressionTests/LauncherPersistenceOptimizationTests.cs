extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;

internal static class LauncherPersistenceOptimizationTests
{
    private static LauncherRecoveryTests.Profile Seed(bool migrated)
    {
        var f=new LauncherRecoveryTests.Profile(migrated);
        Directory.CreateDirectory(Path.Combine(f.Root,"Icons"));
        string icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");
        File.WriteAllBytes(icon,Enumerable.Range(0,2048).Select(i=>(byte)i).ToArray());
        using(var repo=f.Repository())
        {
            var result=repo.Commit(repo.Load().Version!,d=> {
                d.Widgets[0].Root.Items=[new App.SingleLauncherItem{Id=Guid.NewGuid(),Name="Synthetic",CustomIcon=icon,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid"}}];
                d.Widgets[0].Root.Items.Add(new App.SingleLauncherItem{Id=Guid.NewGuid(),Name="Shared immutable icon",CustomIcon=icon,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/shared"}});
                return App.LauncherOperationDecision.Applied;
            });
            if(!result.Confirmed)throw new IOException("Fixture seed failed");
        }
        App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);
        new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);
        if(!f.Change("First confirmed").Confirmed)throw new IOException("Fixture commit failed");
        return f;
    }
    private static void Damage(string path)
    {
        var bytes=File.ReadAllBytes(path);bytes[0]^=0x40;File.WriteAllBytes(path,bytes);
    }
    internal static void Run(Action<bool,string> check)
    {
        foreach(bool migrated in new[]{false,true})
        {
            foreach(string kind in new[]{"CurrentDocument","ReserveAsset","BackupAsset","BackupRaw","Guard","Origin","Journal","LiveIcon","UnexpectedCatalogFile"})
            {
                using var f=Seed(migrated);using var repo=f.Repository();
                var before=repo.Load();string raw=f.Store.Read()!.Raw;
                var basis=new App.LauncherRecoveryBasis(f.Root,f.Binding);var head=basis.Current();
                string home=Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder);
                string asset=Directory.GetDirectories(Path.Combine(f.Root,"Backups")).SelectMany(d=>Directory.GetFiles(d,"*.png")).First();
                switch(kind)
                {
                    case "CurrentDocument":Damage(Path.Combine(home,head.Id.ToString("N"),"document.raw"));break;
                    case "ReserveAsset":Damage(Directory.GetFiles(Path.Combine(home,head.Reserve.ToString("N")),"*.png").Single());break;
                    case "BackupAsset":Damage(asset);break;
                    case "BackupRaw":Damage(Path.Combine(Path.GetDirectoryName(asset)!,"document.json"));break;
                    case "Guard":Damage(Path.Combine(f.Root,"Backups","recovery-format2.guard"));break;
                    case "Origin":
                        if(migrated)Damage(Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Select(d=>Path.Combine(d,"plan.json")).Single(File.Exists));
                        else Damage(Path.Combine(f.Root,App.LauncherNativeProfile.OriginFile));
                        break;
                    case "Journal":Damage(Directory.GetFiles(basis.ActiveDirectory,"*.complete.json").First());break;
                    case "LiveIcon":Damage(Directory.GetFiles(Path.Combine(f.Root,"Icons"),"*.png").Single());break;
                    case "UnexpectedCatalogFile":File.WriteAllText(Path.Combine(f.Root,"Backups","foreign.txt"),"synthetic");break;
                }
                bool refused=false;
                try{refused=!repo.Commit(before.Version!,d=>{d.Widgets[0].Name="Must not persist";return App.LauncherOperationDecision.Applied;}).Confirmed;}
                catch(IOException){refused=true;}
                check(refused&&f.Store.Read()!.Raw==raw,$"Fresh validation rejects {kind} after previous success ({migrated}) without writing");
            }
            using(var f=Seed(migrated))
            {
                string asset=Directory.GetDirectories(Path.Combine(f.Root,"Backups")).SelectMany(p=>Directory.GetFiles(p,"*.png")).First();
                string package=Path.GetDirectoryName(asset)!;Guid id=Guid.ParseExact(Path.GetFileName(package),"N");
                long bytes=Directory.GetFiles(package).Sum(p=>new FileInfo(p).Length);
                var exact=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets,new(20,bytes));
                check(exact.Read(id).Files.Count>0,"Exact backup byte budget remains readable");
                bool refused=false;
                try{new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets,new(20,bytes-1)).Read(id);}catch(IOException){refused=true;}
                check(refused,"Single-open asset reads enforce the full package byte budget");
            }
            using(var f=Seed(migrated))using(var repo=f.Repository())
            {
                var before=repo.Load();string raw=f.Store.Read()!.Raw;
                var result=repo.Commit(before.Version!,d=> {
                    string asset=Directory.GetDirectories(Path.Combine(f.Root,"Backups")).SelectMany(p=>Directory.GetFiles(p,"*.png")).First();
                    Damage(asset);d.Widgets[0].Name="Must not persist";return App.LauncherOperationDecision.Applied;
                });
                check(!result.Confirmed&&f.Store.Read()!.Raw==raw,"Second pre-write recovery validation still catches changes during mutation callback");
            }
        }
    }
}
