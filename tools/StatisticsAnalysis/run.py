"""Read-only source extraction; derived statistics-only harness in a fresh temp directory.
No application entry point, native desktop, Registry or network code is linked.
Only adaptation: StatisticsDirectory redirects to a mandatory synthetic test root.
"""
import hashlib, json, os, pathlib, re, subprocess, tempfile

repo = pathlib.Path(__file__).resolve().parents[2]
root = pathlib.Path(tempfile.mkdtemp(prefix='WallpaperControl-statistics-analysis-'))
# Preserve the historical pre-fix characterization after Phase 07C.1B.
versions = ['5ffe617', 'd0ad147', 'b2d8343', 'a940e5b', '930c25a']
results = []
program = r'''
using System.Text.Json;
namespace WallpaperControl;
static class AppLogger { public static int Warnings; public static void Warning(string s, Exception? e=null) { Warnings++; } }
static class Probe {
 static string P => StatisticsStorage.StatisticsFilePath;
 static PersistentStatisticsData Seed() => new() { StartedAt=new DateTime(2020,1,1), DailyTrackingStartedAt=new DateTime(2020,1,2), RecurrenceTrackingStartedAt=new DateTime(2020,1,3), LastCountedWallpaperPath="old.png", Wallpapers=new() { new() { Path="old.png", Views=37, LastShown=new DateTime(2020,2,1), DailyViews=new(){{"2020-02-01",37}},RecurrenceCount=4,TotalRecurrenceSeconds=1234 } } };
 static void Fresh() { Directory.CreateDirectory(Path.GetDirectoryName(P)!); foreach(var f in Directory.GetFiles(Path.GetDirectoryName(P)!)) File.Delete(f); StatisticsStorage.SaveData(P,Seed()); }
 static void Check(bool ok,string name) { if(!ok) throw new Exception(name); Passed.Add(name); }
 static List<string> Passed=new();
 static void Main(string[] args) {
  if(args[0]=="--validate") { foreach(var path in args.Skip(1)) { var data=StatisticsStorage.Load(path); Console.WriteLine(JsonSerializer.Serialize(new{records=data.Wallpapers.Count,views=data.Wallpapers.Sum(x=>x.Views),started=data.StartedAt,warnings=AppLogger.Warnings})); } return; }
  Environment.SetEnvironmentVariable("WC_STATISTICS_ANALYSIS_ROOT",args[0]);
  Fresh(); var s=new WallpaperStatistics(); s.Load(); Check(s.ViewCounts["old.png"]==37 && s.StartedAt==Seed().StartedAt,"valid-load"); s.RecordView("new.png"); s.Save(); s=new();s.Load();Check(s.ViewCounts["old.png"]==37 && s.ViewCounts["new.png"]==1,"load-first-start-exit-restart");s.RecordView("NEW.PNG");Check(s.ViewCounts["new.png"]==1,"case-insensitive-consecutive-dedup");s.RecordView("renamed.png");Check(s.ViewCounts.Count==3,"path-rename-distinct-no-deletion");
  Fresh(); s=new();s.RecordView("new.png"); Check(StatisticsStorage.Load(P+".bak").Wallpapers[0].Views==37,"early-save-backup-still-old");s.Load();Check(!s.ViewCounts.ContainsKey("old.png") && s.StartedAt!=Seed().StartedAt,"BUG-save-before-load-loses-history");s.RecordView("second.png");Check(!StatisticsStorage.Load(P+".bak").Wallpapers.Any(x=>x.Path=="old.png"),"BUG-second-save-rotates-away-last-good-backup");s.Save();Check(StatisticsStorage.Load().Wallpapers.Count==2,"exit-keeps-damaged-generation");
  for(int i=0;i<3;i++){s=new();s.RecordView("start-"+i);s.Load();s.Save();}Check(StatisticsStorage.Load().Wallpapers.Count==1,"BUG-repeated-early-starts-replace-history");
  Fresh();StatisticsStorage.SaveData(P,Seed());File.WriteAllText(P,"broken");s=new();s.Load();Check(s.ViewCounts["old.png"]==37 && Directory.GetFiles(Path.GetDirectoryName(P)!,"*.corrupt-*").Length==1,"corrupt-primary-backup-fallback-preservation");
  Fresh();File.Delete(P);s=new();s.Load();Check(s.ViewCounts.Count==0,"missing-empty");
  Fresh();File.WriteAllText(P,"{}");s=new();s.Load();Check(s.ViewCounts.Count==0,"semantic-empty-json-accepted");
  Fresh();StatisticsStorage.SaveData(P,Seed());using(var held=new FileStream(P,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){s=new();s.Load();Check(s.ViewCounts["old.png"]==37,"locked-primary-valid-backup");}
  Fresh();using(var held=new FileStream(P,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){s=new();s.Load();Check(s.ViewCounts.Count==0,"BUG-unreadable-no-backup-empty");}s.RecordView("replacement.png");Check(StatisticsStorage.Load().Wallpapers[0].Path=="replacement.png","BUG-read-failure-later-overwrite");
  Fresh();var bytes=File.ReadAllBytes(P);s=new();s.Load();using(var held=new FileStream(P,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){s.RecordView("unsaved.png");}Check(bytes.SequenceEqual(File.ReadAllBytes(P)),"write-lock-keeps-primary");s.Save();Check(StatisticsStorage.Load().Wallpapers.Count==2,"write-retry");
  Fresh();var first=new WallpaperStatistics();var stale=new WallpaperStatistics();first.Load();stale.Load();first.RecordView("first.png");stale.RecordView("stale.png");Check(!StatisticsStorage.Load().Wallpapers.Any(x=>x.Path=="first.png"),"BUG-independent-stale-writer-last-wins");
  Fresh();s=new();s.Load();s.Remove("old.png");Check(StatisticsStorage.Load().Wallpapers.Count==0,"explicit-remove");Fresh();s=new();s.Load();s.Reset("old.png");Check(StatisticsStorage.Load().Wallpapers.Count==0 && s.StartedAt!=Seed().StartedAt,"explicit-reset");
  Console.WriteLine(JsonSerializer.Serialize(new{passed=Passed,warnings=AppLogger.Warnings}));
 }
}
'''
for version in versions:
    work=root/version;work.mkdir()
    proofs={}
    for name in ['Data/StatisticsStorage.cs','Services/WallpaperStatistics.cs']:
        path='WallpaperControl/'+name
        raw=(repo/path).read_bytes() if version=='WORKTREE' else subprocess.check_output(['git','show',version+':'+path],cwd=repo)
        proofs[path]=hashlib.sha256(raw).hexdigest()
        text=raw.decode('utf-8-sig')
        if name.startswith('Data/'):
            text,n=re.subn(r'private static string StatisticsDirectory =>.*?;','private static string StatisticsDirectory => Environment.GetEnvironmentVariable("WC_STATISTICS_ANALYSIS_ROOT") ?? throw new Exception("Isolation root required");',text,count=1,flags=re.S)
            assert n==1
        (work/pathlib.Path(name).name).write_text(text,encoding='utf8')
    (work/'Program.cs').write_text(program,encoding='utf8')
    (work/'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup></Project>',encoding='utf8')
    p=subprocess.run(['dotnet','run','--project',str(work/'Probe.csproj'),'-c','Release','--',str(work/'synthetic-profile')],capture_output=True,text=True,cwd=repo)
    (work/'output.txt').write_text(p.stdout+p.stderr,encoding='utf8')
    if p.returncode: raise RuntimeError(version+': '+p.stdout+p.stderr)
    data=json.loads(p.stdout.strip().splitlines()[-1]);results.append(dict(version=version,sourceHashes=proofs,**data));print(version,len(data['passed']),'checks passed',flush=True)
(root/'results.json').write_text(json.dumps(results,indent=2),encoding='utf8')
print('PRIVATE_RESULTS='+str(root),flush=True)
