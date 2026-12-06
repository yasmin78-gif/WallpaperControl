using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace WallpaperControl;

// One modal hierarchy for launcher surfaces, editors and their nested native dialogs.
// Minis are topmost desktop companions; ordinary modal dialogs are not. Temporarily
// demote only the calling family rather than promoting dialogs above other apps.
internal static class LauncherDialogs
{
    private sealed class FamilyState { internal int Depth; }
    private sealed record Association(LauncherWidgetForm Root);
    private static readonly ConditionalWeakTable<Form,Association> associations=new();
    private static readonly ConditionalWeakTable<LauncherWidgetForm,FamilyState> states=new();
    private static readonly ConditionalWeakTable<LauncherAggregateContext,OwnerReference> recentOwners=new();
    private sealed class OwnerReference { internal WeakReference<Control>? Value; internal Guid WidgetId; }
    [ThreadStatic] private static Stack<Form>? dialogs;
    internal static void Remember(Control owner,LauncherUiBinding? binding)
    {if(binding!=null){var entry=recentOwners.GetOrCreateValue(binding.Context);entry.Value=new(owner);entry.WidgetId=binding.WidgetId;}}
    internal static LauncherUiBinding? BindingFor(LauncherAggregateContext? context)
    {return context!=null&&recentOwners.TryGetValue(context,out var entry)&&context.Widgets.Any(w=>w.Id==entry.WidgetId)?context.ProjectWidget(entry.WidgetId).Binding:null;}
    internal static IWin32Window? OwnerFor(LauncherAggregateContext? context,IWin32Window? fallback=null)
    {return context!=null&&recentOwners.TryGetValue(context,out var entry)&&entry.Value?.TryGetTarget(out var owner)==true&&!owner.IsDisposed?owner.FindForm()??owner:fallback;}
    internal static Form? ActiveDialog=>dialogs?.FirstOrDefault(f=>!f.IsDisposed);
    internal static bool IsActive(LauncherWidgetForm root)=>states.TryGetValue(root,out var state)&&state.Depth>0;
    private static LauncherWidgetForm? Resolve(IWin32Window? owner,LauncherUiBinding? binding)
    {
        var form=(owner as Control)?.FindForm();
        if(form is LauncherWidgetForm launcher)return launcher.FamilySurfaces.First();
        if(form!=null&&associations.TryGetValue(form,out var association))return association.Root;
        return binding==null?null:Application.OpenForms.OfType<LauncherWidgetForm>().FirstOrDefault(f=>f.MatchesDialogBinding(binding))?.FamilySurfaces.First();
    }
    internal static IDisposable Begin(IWin32Window? owner,LauncherUiBinding? binding=null)=>new ModalLease(Resolve(owner,binding),owner);
    private sealed class ModalLease:IDisposable
    {
        private readonly LauncherWidgetForm? root;
        private readonly (Form Form,bool TopMost)[] snapshot;
        private readonly IntPtr foreground;
        private readonly IWin32Window? owner;
        private bool disposed;
        internal ModalLease(LauncherWidgetForm? root,IWin32Window? owner)
        {
            this.root=root;this.owner=owner;foreground=GetForegroundWindow();
            snapshot=root?.FamilySurfaces.Where(f=>!f.IsDisposed).Select(f=>((Form)f,f.TopMost)).ToArray()??[];
            if(root!=null)states.GetOrCreateValue(root).Depth++;
            try {foreach(var (form,topMost) in snapshot)if(topMost)form.TopMost=false;}
            catch {Dispose();throw;}
        }
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            bool familyFocus=false;
            try
            {
                foreach(var (form,topMost) in snapshot)if(!form.IsDisposed&&form.TopMost!=topMost)form.TopMost=topMost;
                var now=GetForegroundWindow();
                // Restore focus only while this hierarchy still owns it; never steal
                // focus back after the user deliberately switches to another app.
                familyFocus=now==owner?.Handle||snapshot.Any(p=>!p.Form.IsDisposed&&p.Form.Handle==now)||now==foreground;
                if(IsWindow(foreground)&&familyFocus)SetForegroundWindow(foreground);
            }
            finally {if(root!=null&&--states.GetOrCreateValue(root).Depth==0&&familyFocus&&!root.IsDisposed)root.DialogCompleted();}
        }
    }
    internal static DialogResult Show(Form dialog,IWin32Window? owner,LauncherUiBinding? binding=null)
    {
        owner??=ActiveDialog;var root=Resolve(owner,binding);owner??=root;if(owner is Control control)Remember(control,binding);
        using var modal=Begin(owner,binding);
        if(root!=null)associations.Add(dialog,new(root));
        dialogs??=new();dialogs.Push(dialog);
        void Present(object? sender,EventArgs e){dialog.BringToFront();dialog.Activate();}
        dialog.Shown+=Present;
        try {return owner==null?dialog.ShowDialog():dialog.ShowDialog(owner);}
        finally {dialog.Shown-=Present;dialogs.Pop();associations.Remove(dialog);}
    }
    internal static DialogResult Pick(CommonDialog picker,IWin32Window owner)
    {using var modal=Begin(owner);return picker.ShowDialog(owner);}
    internal static DialogResult Message(IWin32Window? owner,string text,string caption="",MessageBoxButtons buttons=MessageBoxButtons.OK,MessageBoxIcon icon=MessageBoxIcon.Warning,MessageBoxDefaultButton defaultButton=MessageBoxDefaultButton.Button1,LauncherUiBinding? binding=null)
    {owner=owner??ActiveDialog??Resolve(null,binding);using var modal=Begin(owner,binding);return owner==null?MessageBox.Show(text,caption,buttons,icon,defaultButton):MessageBox.Show(owner,text,caption,buttons,icon,defaultButton);}
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] private static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] private static extern bool IsWindow(IntPtr window);
}
