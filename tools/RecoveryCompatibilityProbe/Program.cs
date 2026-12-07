using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
if(args.Length!=2)return 2;
using var input=JsonDocument.Parse(File.ReadAllText(args[1]));var data=input.RootElement;string root=data.GetProperty("Root").GetString()!;
if(!Path.GetFullPath(root).StartsWith(Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"),StringComparison.OrdinalIgnoreCase))throw new IOException("Synthetic profiles only");
var resolver=new AssemblyDependencyResolver(Path.GetFullPath(args[0]));AssemblyLoadContext.Default.Resolving+=(_,name)=>resolver.ResolveAssemblyToPath(name) is {} p?AssemblyLoadContext.Default.LoadFromAssemblyPath(p):null;
var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
Type Type(string name)=>assembly.GetType("WallpaperControl."+name,true)!;
object New(string name,params object?[] values)=>Activator.CreateInstance(Type(name),BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,values,null)!;
object? Invoke(Type type,object? value,string name,params object?[] values)=>type.GetMethod(name,BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.Invoke(value,values);
object Stored(string field)=>New("LauncherStoredValue",data.GetProperty(field).GetString(),true,"String");
var state=Invoke(Type("LauncherRepositoryState"),null,"Decode",Stored("Raw"));var approval=JsonSerializer.Deserialize(data.GetProperty("Approval").GetRawText(),Type("LauncherProductionApproval"))!;
try{Invoke(Type("LauncherProductionApproval"),approval,"VerifyState",state,Stored("Legacy"),New("LauncherManagedAssets",Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons")),"de",root,false);Console.WriteLine("ACCEPTED");return 0;}
// These are the inspected older Program.Main startup-refusal paths. The old
// validator must return normally for positive controls; malformed new metadata
// is not mistaken for acceptance merely because its exception has another type.
catch(TargetInvocationException ex) when(ex.InnerException is IOException or JsonException or InvalidOperationException or ArgumentException or UnauthorizedAccessException or TimeoutException or System.Security.SecurityException)
{Console.WriteLine("BLOCKED:"+ex.InnerException.GetType().Name);return 3;}
