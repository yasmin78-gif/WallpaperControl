extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static partial class LauncherPhase04UiTests
{
    sealed class ShellPayload:DataObject,IDisposable
    {
        internal int Reads; internal string[]? FilePaths;
        internal readonly MemoryStream Stream;
        internal ShellPayload(byte[] bytes){Stream=new(bytes);SetData("Shell IDList Array",false,Stream);}
        [Obsolete("Intentional legacy OLE access interception; production consumes IDataObject during Drop.")]
        public override object? GetData(string format,bool autoConvert){if(format=="Shell IDList Array"){Reads++;return Stream;}return format==DataFormats.FileDrop?FilePaths:null;}
        public void Dispose()=>Stream.Dispose();
    }
    static ShellPayload ShellItem(string target)
    {
        Marshal.ThrowExceptionForHR(SHParseDisplayNameForDrop(target,IntPtr.Zero,out var item,0,out _));
        try{int size=(int)ILGetSizeForDrop(item);var bytes=new byte[14+size];BitConverter.GetBytes(1u).CopyTo(bytes,0);BitConverter.GetBytes(12u).CopyTo(bytes,4);BitConverter.GetBytes(14u).CopyTo(bytes,8);Marshal.Copy(item,bytes,14,size);return new(bytes);}
        finally{Marshal.FreeCoTaskMem(item);}
    }
    static DragEventArgs ShellDrop(App.LauncherMultiForm editor,ShellPayload payload,Action<bool,string> check)
    {
        var list=Field<ListBox>(editor,"list");var point=list.PointToScreen(new(5,list.ClientSize.Height-5));var e=new DragEventArgs(payload,0,point.X,point.Y,DragDropEffects.Copy|DragDropEffects.Link,DragDropEffects.None);
        Invoke(list,"OnDragEnter",e);Invoke(list,"OnDragOver",e);check(e.Effect==DragDropEffects.Copy&&payload.Reads==0,"Start-menu shell offer shows copy without materializing while hovering");
        Invoke(list,"OnDragDrop",e);check(payload.Reads==1,"Shell OLE payload is consumed synchronously exactly once during Drop");return e;
    }
    static void StartMenuDrops(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})using(var f=Seed(language))using(var root=Window(f))
        {
            string exe=Path.Combine(f.Root,"Startmenü-Programm.exe");File.WriteAllText(exe,"Synthetic program, never started");string before=Raw(f);
            using(var editor=new App.LauncherMultiForm(null,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,true))
            {
                editor.Show(root);Application.DoEvents();using var physical=ShellItem(exe);var drop=ShellDrop(editor,physical,check);var value=Field<App.MultiLauncherItem>(editor,"value");
                check(drop.Effect==DragDropEffects.Copy&&value.Jobs.Single().LaunchTarget.Target==exe&&value.Jobs[0].LaunchTarget.Kind==App.LauncherLaunchTargetKind.Program,"Native shell-only filesystem PIDL imports program into actual editor");
                check(!Directory.EnumerateDirectories(f.Root,"WallpaperControl.MultiDrop-*").Any(),"Filesystem shell target needs no temporary shortcut");
            }
            string? staged=null;
            using(var editor=new App.LauncherMultiForm(null,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,true))
            {
                editor.Show(root);Application.DoEvents();using var virtualItem=ShellItem("shell:AppsFolder");virtualItem.FilePaths=[Path.Combine(f.Root,"not-a-real-startmenu-path")];virtualItem.SetData(DataFormats.FileDrop,virtualItem.FilePaths);ShellDrop(editor,virtualItem,check);
                var target=Field<App.MultiLauncherItem>(editor,"value").Jobs.Single().LaunchTarget;staged=target.Target;
                check(target.Kind==App.LauncherLaunchTargetKind.ShellShortcut&&File.Exists(staged),"Virtual Start-menu identity with unusable FileDrop falls back to native shell shortcut");
                check(Raw(f)==before&&f.Starts==0,"Virtual shell drop never writes confirmed document or starts applications");
                ((Button)editor.CancelButton!).PerformClick();
            }
            check(!File.Exists(staged)&&!Directory.EnumerateDirectories(f.Root,"WallpaperControl.MultiDrop-*").Any()&&Raw(f)==before,"Cancel removes only owned temporary shell drop files and preserves confirmed state");
            System.Threading.Tasks.Task<App.LauncherCommitResult?>? operation=null;
            During(()=>
            {
                var editor=Application.OpenForms.OfType<App.LauncherMultiForm>().Single();using var payload=ShellItem("shell:AppsFolder");ShellDrop(editor,payload,check);staged=Field<App.MultiLauncherItem>(editor,"value").Jobs.Single().LaunchTarget.Target;
                ((Button)editor.AcceptButton!).PerformClick();
            },()=>{var binding=f.Context.ProjectWidget(f.Context.Widgets[0].Id).Binding!;operation=App.LauncherMultiUi.EditAsync(binding,null,language,App.SystemWidgetStyle.Glow,true,root);Pump(operation);});
            check(operation!.Result?.Confirmed==true,"Real modal MultiUi Save keeps shell staging alive until central writer import completes");
            var stored=f.Context.Widgets[0].Root.Items.OfType<App.MultiLauncherItem>().Single();var managed=stored.Jobs.Single().LaunchTarget;
            check(managed.ManagedShortcut&&File.Exists(managed.Target)&&managed.Target!=staged&&!File.Exists(staged),"Saved virtual shortcut survives OLE release and editor disposal in managed resources");
            check(!Directory.EnumerateDirectories(f.Root,"WallpaperControl.MultiDrop-*").Any()&&f.Starts==0,"Successful save cleans only transient shell directory and launches no program");
            string confirmed=Raw(f);
            using(var editor=new App.LauncherMultiForm(stored,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,true))
            {
                editor.Show(root);Application.DoEvents();using var invalid=new ShellPayload([1,0,0,0]);var e=ShellDrop(editor,invalid,check);
                check(e.Effect==DragDropEffects.None&&Field<App.MultiLauncherItem>(editor,"value").Jobs.Count==1,"Malformed shell PIDL is rejected without partial draft addition or native crash");
            }
            check(Raw(f)==confirmed&&File.Exists(managed.Target),"Malformed/canceled drop preserves existing managed shortcut and persisted multistarter");
        }
    }
    [DllImport("shell32.dll",EntryPoint="SHParseDisplayName",CharSet=CharSet.Unicode)] static extern int SHParseDisplayNameForDrop(string name,IntPtr context,out IntPtr item,uint attributes,out uint result);
    [DllImport("shell32.dll",EntryPoint="ILGetSize")] static extern uint ILGetSizeForDrop(IntPtr item);
}
