extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Security.Principal;
using System.Text.Json;
using System.Text;

internal static class LauncherProductionPreviewCommand
{
    internal static void Run(string output)
    {
        string full=Path.TrimEndingDirectorySeparator(Path.GetFullPath(output));
        string allowed=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex","private-audits")+Path.DirectorySeparatorChar;
        if(!full.StartsWith(allowed,StringComparison.OrdinalIgnoreCase)||!Directory.Exists(full))throw new ArgumentException("Existing private audit directory outside project required.");
        using var safe=new App.LauncherSafeDirectory(full,false);
        using var evidence=JsonDocument.Parse(safe.Read("profile-evidence.json",1024*1024));
        using var identity=WindowsIdentity.GetCurrent(); string sid=identity.User!.Value;
        var processes=evidence.RootElement.GetProperty("Processes").EnumerateArray().ToArray();
        if(processes.Length!=1||processes[0].GetProperty("Sid").GetString()!=sid||!evidence.RootElement.GetProperty("Profiles").EnumerateArray().Any(p=>p.GetProperty("SID").GetString()==sid&&p.GetProperty("Loaded").GetBoolean()))throw new InvalidOperationException("Target process/profile evidence is ambiguous.");
        App.Localization.RefreshAvailableLanguages();
        using var key=Registry.CurrentUser.OpenSubKey(App.WidgetSettings.RegistryPath);
        string language=key?.GetValue("Language") as string??"de";
        var source=new App.LauncherRegistryLegacySource(App.WidgetSettings.RegistryPath);
        var v2=new App.LauncherRegistryDocumentStore(App.WidgetSettings.RegistryPath);
        var legacy=source.Read(); var current=v2.Read(); var state=App.LauncherRepositoryState.Decode(current);
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WallpaperControl","Launcher");
        var assets=new App.LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
        var preview=App.LauncherMigrationPreview.Analyze(legacy,state,assets,App.Localization.Get("LauncherTitle",language),root);
        if(legacy!=source.Read()||current!=v2.Read())throw new IOException("Live source changed during read-only preview; retry later.");
        var jsonOptions=new JsonSerializerOptions { WriteIndented=true };
        var entries=new List<object>(); object? settings=null;
        if(legacy?.IsJsonString==true)
        {
            using var json=JsonDocument.Parse(legacy.Raw);
            var value=json.RootElement;
            settings=new { Enabled=Get(value,"Enabled"),Locked=Get(value,"Locked"),Style=Get(value,"Style"),ShowNames=Get(value,"ShowNames"),Columns=Get(value,"Columns"),MaximumHeight=Get(value,"MaximumHeight"),Location=Get(value,"Location") };
            if(value.TryGetProperty("Entries",out var records)&&records.ValueKind==JsonValueKind.Array)
            {
                int index=0;
                foreach(var e in records.EnumerateArray())
                {
                    string? target=e.TryGetProperty("Target",out var t)&&t.ValueKind==JsonValueKind.String?t.GetString():null;
                    string kind=target==null?"Invalid":App.LauncherTargets.IsWebsite(target)?"Website":Path.GetExtension(target).Equals(".lnk",StringComparison.OrdinalIgnoreCase)?"ShellShortcut":App.LauncherTargets.Kind(Environment.ExpandEnvironmentVariables(target)).ToString();
                    entries.Add(new { Index=index++,Name=Get(e,"Name"),Id=Get(e,"Id"),Kind=kind,ManagedShortcut=Get(e,"ManagedShortcut"),CustomIcon=Get(e,"CustomIcon"),Favicon=Get(e,"Favicon"),FaviconFor=Get(e,"FaviconFor"),MissingTarget=target!=null&&kind!="Website"&&!File.Exists(Environment.ExpandEnvironmentVariables(target))&&!Directory.Exists(Environment.ExpandEnvironmentVariables(target)) });
                }
            }
        }
        int columns=preview.Plan?.GetCandidate()?.Widgets.SingleOrDefault()?.Presentation.Columns??4;
        bool names=preview.Plan?.GetCandidate()?.Widgets.SingleOrDefault()?.Presentation.ShowNames??true;
        int height=(int)(preview.Plan?.GetCandidate()?.Widgets.SingleOrDefault()?.Presentation.MaximumHeight??500);
        var summary=new { LegacyExists=legacy!=null,LegacyKind=legacy?.NativeKind,LegacyHash=legacy?.Hash,LegacyUtf16Bytes=legacy?.Raw.Length*2L,V2Status=state.Status.ToString(),V2Hash=current?.Hash,
            EntryCount=preview.Plan?.EntryCount,Imported=preview.Plan?.ImportedCount,Repaired=preview.Plan?.RepairedCount,Archived=preview.Plan?.ArchivedCount,CanInitialize=preview.CanMigrate,
            Validation=preview.Plan?.CandidateValidationStatus,preview.Blockers,RepairReasons=preview.Plan?.Repairs.Select(r=>new { r.Path,r.Code,r.Action }),
            ResourceCount=preview.Assets.Count,OwnedResources=preview.Assets.Count(a=>a.State==App.LauncherBackupAssetState.Owned),MissingResources=preview.Assets.Count(a=>a.State==App.LauncherBackupAssetState.Missing),ExternalResources=preview.Assets.Count(a=>a.State==App.LauncherBackupAssetState.External),
            AssetBytes=preview.Assets.Sum(a=>a.Length),preview.ArchivePayloadBytes,preview.ConservativeRequiredBytes,preview.AvailableBytes,preview.Signature,
            Root=root,BackupDirectory=Path.Combine(root,"Backups"),Language=language,LogicalWidth=columns*(names?99:76)+44,GridContentHeight=((entries.Count+1+columns-1)/columns)*(names?78:50),MaximumHeight=height,
            WidgetIds=preview.Plan?.GetCandidate()?.Widgets.Select(w=>w.Id).ToArray() };
        safe.WriteNew("migration-plan.json",Encoding.UTF8.GetBytes(preview.Plan?.ToJson()??"null"));
        safe.WriteNew("inventory-private.json",JsonSerializer.SerializeToUtf8Bytes(new { Sid=sid,Profile=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),Settings=settings,Entries=entries,Resources=preview.Assets,PlanRepairs=preview.Plan?.Repairs },jsonOptions));
        safe.WriteNew("preview-summary.json",JsonSerializer.SerializeToUtf8Bytes(summary,jsonOptions));
        Console.WriteLine(JsonSerializer.Serialize(summary,jsonOptions));
    }
    private static JsonElement? Get(JsonElement value,string property)=>value.TryGetProperty(property,out var result)?result.Clone():null;
}
