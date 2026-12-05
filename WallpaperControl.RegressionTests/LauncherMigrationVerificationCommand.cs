extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using System.Security.Principal;

internal static class LauncherMigrationVerificationCommand
{
    internal static void Build(string dll)
    {
        using var stream=File.OpenRead(dll); using var pe=new PEReader(stream); var metadata=pe.GetMetadataReader();
        var names=metadata.TypeDefinitions.Select(t=>metadata.GetString(metadata.GetTypeDefinition(t).Name)).ToHashSet();
        foreach(var name in new[]{"LauncherAggregateContext","LauncherProductionApproval","LauncherProductionStore","LauncherActivationArguments","WindowsLauncherDesktopHost","LauncherMigrationCoordinator"})
            if(!names.Contains(name))throw new IOException("Required production host component missing: "+name);
        if(names.Contains("MarketingRenderSurface"))throw new IOException("Marketing render surface in product build.");
        foreach(var handle in metadata.GetAssemblyDefinition().GetCustomAttributes())
            if(Encoding.UTF8.GetString(metadata.GetBlobBytes(metadata.GetCustomAttribute(handle).Value)).Contains("MarketingExport",StringComparison.Ordinal))throw new IOException("Marketing assembly marker in product build.");
        Console.WriteLine("Normal product metadata verified: production context/approval/store/desktop/coordinator present; marketing type and marker absent.");
    }
    internal static void Verify(string audit)
    {
        string root=Path.GetFullPath(audit);
        string allowed=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex","private-audits")+Path.DirectorySeparatorChar;
        if(!root.StartsWith(allowed,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Private audit directory required.");
        using var approvalJson=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"activation-approved.json")));
        var approval=approvalJson.RootElement;
        using var identity=WindowsIdentity.GetCurrent(); if(approval.GetProperty("TargetSid").GetString()!=identity.User!.Value)throw new IOException("Approved SID mismatch.");
        var legacy=new App.LauncherRegistryLegacySource(App.WidgetSettings.RegistryPath).Read()??throw new IOException("Missing legacy source.");
        if(legacy.Hash!=approval.GetProperty("LegacyHash").GetString())throw new IOException("Legacy source changed.");
        var stored=new App.LauncherRegistryDocumentStore(App.WidgetSettings.RegistryPath).Read(); var state=App.LauncherRepositoryState.Decode(stored);
        var document=state.GetDocument()??throw new IOException("V2 not valid.");
        if(App.LauncherDocumentValidation.Validate(document).Count!=0)throw new IOException("V2 validation failed.");
        string resources=approval.GetProperty("ResourceRoot").GetString()!;
        var assets=new App.LauncherManagedAssets(Path.Combine(resources,"Shortcuts"),Path.Combine(resources,"Icons"));
        var plan=new App.LauncherLegacyMigrationReader(assets).Analyze(legacy,App.Localization.Get("LauncherTitle","de"));
        if(!plan.CanInitialize||plan.ImportedCount!=11||plan.RepairedCount!=0||plan.ArchivedCount!=0)throw new IOException("Unexpected source migration plan.");
        var expected=plan.GetCandidate()!; expected.Migration!.Status="Completed";
        if(document.Revision!=0||App.LauncherDocumentJson.Write(expected)!=stored!.Raw)throw new IOException("V2 differs from approved complete initial candidate.");
        var catalog=new App.LauncherBackupStore(Path.Combine(resources,"Backups"),assets);
        var package=catalog.Read(plan.MigrationId);
        if(package.Manifest.FormatVersion!=2||!package.Manifest.Protected||package.Manifest.NativeKind!="String"||package.Stored!=legacy||package.MigrationPlanJson!=plan.ToJson()||package.Files.Count!=8)throw new IOException("Protected original/plan/assets package mismatch.");
        foreach(var asset in package.Manifest.Assets)
        {
            if(asset.State!=App.LauncherBackupAssetState.Owned)throw new IOException("Missing original resource.");
            if(!assets.AllowsLegacy(asset.OriginalPath,asset.Kind))throw new IOException("Untrusted original resource.");
            using var directory=new App.LauncherSafeDirectory(Path.GetDirectoryName(asset.OriginalPath)!,false);
            var bytes=directory.Read(Path.GetFileName(asset.OriginalPath),64L*1024*1024);
            if(App.LauncherBackupStore.Hash(bytes)!=asset.Hash||bytes.LongLength!=asset.Length)throw new IOException("Original resource differs from archived bytes.");
        }
        var result=new { Status="Verified",document.Revision,EntryCount=document.Widgets.Sum(w=>w.Root.Items.Count),LegacyHash=legacy.Hash,V2Hash=stored.Hash,BackupId=package.Manifest.Id,package.Manifest.FormatVersion,package.Manifest.Protected,Assets=package.Files.Count,OriginalUtf16Equal=true,OriginalResourcesUnchanged=true,PlanExact=true,FullInitialCandidateExact=true };
        File.WriteAllText(Path.Combine(root,"writer-readback-verification.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions { WriteIndented=true }));
        Console.WriteLine(JsonSerializer.Serialize(result));
    }
    internal static void Render(string audit)
    {
        string allowed=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex","private-audits")+Path.DirectorySeparatorChar;
        if(!Path.GetFullPath(audit).StartsWith(allowed,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Private audit directory required.");
        Exception? error=null;
        var thread=new Thread(()=>
        {
            try
            {
                App.Localization.RefreshAvailableLanguages();
                var raw=new App.LauncherRegistryLegacySource(App.WidgetSettings.RegistryPath).Read()!;
                var state=App.LauncherRepositoryState.Decode(new App.LauncherRegistryDocumentStore(App.WidgetSettings.RegistryPath).Read());
                if(!App.LauncherAggregateContext.CanPresent(state))throw new IOException("V2 not representable.");
                var legacy=App.LauncherSettings.Parse(raw.Raw); var w=state.GetDocument()!.Widgets.Single();
                var projected=new App.LauncherSettings { Enabled=w.Enabled,Locked=w.Locked,Style=w.Presentation.Style,ShowNames=w.Presentation.ShowNames,Columns=w.Presentation.Columns,MaximumHeight=(int)w.Presentation.MaximumHeight,Location=new((int)w.Geometry.X,(int)w.Geometry.Y),Entries=w.Root.Items.Cast<App.SingleLauncherItem>().Select(App.LauncherAggregateContext.ToEntry).ToList() };
                using var oldForm=new App.LauncherWidgetForm(legacy,"de",_=>{},_=>throw new IOException("No writes permitted"),()=>{});
                using var newForm=new App.LauncherWidgetForm(projected,"de",_=>{},_=>throw new IOException("No writes permitted"),()=>{});
                foreach(var form in new[]{oldForm,newForm})
                {
                    var icons=(Dictionary<string,System.Drawing.Bitmap>)typeof(App.LauncherWidgetForm).GetField("icons",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(form)!;
                    foreach(var entry in legacy.Entries)
                    {
                        string key=entry.WebsiteIcon??entry.Target;
                        if(icons.ContainsKey(key))continue;
                        icons[key]=App.LauncherTargets.IsWebsite(entry.Target)
                            ?App.LauncherWebsiteIcons.Read(entry.WebsiteIcon)??throw new IOException("Missing website image")
                            :Task.Run(()=>App.LauncherIcons.Load(entry)).GetAwaiter().GetResult();
                    }
                }
                if(oldForm.IsHandleCreated||newForm.IsHandleCreated)throw new IOException("Comparison must not show windows.");
                using var a=oldForm.RenderBitmap(2000,96); using var b=newForm.RenderBitmap(2000,96);
                if(a.Size!=b.Size||a.Width!=341||a.Height!=391)throw new IOException("Unexpected comparison geometry.");
                bool equal=true; for(int y=0;y<a.Height&&equal;y++)for(int x=0;x<a.Width;x++)if(a.GetPixel(x,y)!=b.GetPixel(x,y)) { equal=false; break; }
                using var combined=new System.Drawing.Bitmap(a.Width*2+24,a.Height+36);
                using(var g=System.Drawing.Graphics.FromImage(combined))using(var font=new System.Drawing.Font("Segoe UI",10))
                { g.Clear(System.Drawing.Color.FromArgb(30,30,35)); g.DrawString("Legacy – lokaler Renderer",font,System.Drawing.Brushes.White,4,6); g.DrawString("V2 – lokaler Renderer",font,System.Drawing.Brushes.White,a.Width+28,6); g.DrawImage(a,0,36);g.DrawImage(b,a.Width+24,36); }
                combined.Save(Path.Combine(audit,"legacy-v2-render-comparison.png"));
                File.WriteAllText(Path.Combine(audit,"render-comparison.json"),JsonSerializer.Serialize(new { Width=a.Width,Height=a.Height,Dpi=96,EntryCount=11,PixelEqualInThisFixture=equal,RealDesktopScreenshot=false,NoWindowShown=true }));
                Console.WriteLine("Private comparison rendered without windows or writes: 11 cached icons, 341x391, pixel-equal="+equal);
            }
            catch(Exception ex) { error=ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);thread.Start();thread.Join();if(error!=null)throw error;
    }

}
