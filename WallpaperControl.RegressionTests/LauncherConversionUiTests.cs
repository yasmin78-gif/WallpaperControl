extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static partial class LauncherConversionTests
{
    static readonly string Output=Path.GetFullPath("docs/validation/quicklauncher-05");
    static void During(Action action,Action body)
    {Exception? error=null;using var timer=new System.Windows.Forms.Timer{Interval=35};timer.Tick+=(_,_)=>{timer.Stop();try{action();}catch(Exception ex){error=ex;foreach(var form in Application.OpenForms.Cast<Form>().Where(f=>f.Modal).Reverse().ToArray())form.Close();}};timer.Start();body();if(error!=null)throw error;}
    static IEnumerable<TreeNode> Nodes(TreeNodeCollection nodes){foreach(TreeNode node in nodes){yield return node;foreach(var child in Nodes(node.Nodes))yield return child;}}
    static void Capture(Form form,string file){Directory.CreateDirectory(Output);using var image=new Bitmap(form.Width,form.Height);form.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(Output,file));}
    static void MenuImage(ContextMenuStrip menu,string file){Directory.CreateDirectory(Output);menu.Show(new Point(120,120));Application.DoEvents();using var image=new Bitmap(menu.Width,menu.Height);menu.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(Output,file));menu.Close();}
    static void Ui(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en","fr","es","ja"})foreach(bool dark in new[]{false,true})using(var f=Example(3,0,language))using(var root=Window(f,dark))
        {
            var c=f.Context;string raw=Raw(f);var source=c.Widgets[0];var folder=Selected(f);var cell=Cells(root).Single(x=>x.Entry?.Id==folder.Id);Invoke(root,"PopulateMenu",cell.Entry);var menu=Field<ContextMenuStrip>(root,"menu");
            var extract=menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherConvertFolderToWidget",language));check(extract.Enabled,"Folder menu exposes conversion in all five languages and both themes");if(language=="de"&&dark)MenuImage(menu,"01-folder-context-dark.png");
            using(var dialog=new App.LauncherConversionForm(c,c.State.GetDocument()!,source.Id,language,App.SystemWidgetStyle.Glow,dark))
            {
                During(()=> {
                    check(dialog.Owner==root&&App.LauncherDialogs.IsActive(root),"Conversion target dialog uses actual LauncherDialogs ownership");
                    var combo=Field<ComboBox>(dialog,"widgets");var tree=Field<TreeView>(dialog,"folders");check(combo.Items.Count==2,"Target selector excludes source and includes suitable inactive widgets");
                    var node=Nodes(tree.Nodes).Single(n=>n.Text=="Tiefes Ziel");tree.SelectedNode=node;Field<TextBox>(dialog,"name").Text="Eigener Ordnername";check(Field<Label>(dialog,"preview").Text.Contains("Eigener Ordnername")&&node.FullPath.Contains(App.Localization.Get("LauncherConversionRoot",language)),"Nested target and edited name are clearly previewed");
                    if(language=="de")Capture(dialog,dark?"04-target-dialog-dark.png":"05-target-dialog-light.png");
                    ((Button)dialog.AcceptButton!).PerformClick();
                },()=>App.LauncherDialogs.Show(dialog,root,c.ProjectWidget(source.Id).Binding));
                check(dialog.Result is {Name:"Eigener Ordnername"}&&dialog.Result.WidgetId!=source.Id&&dialog.Result.ContainerId!=dialog.Result.WidgetId&&Raw(f)==raw,"Dialog returns nested target choice without modifying persisted data");
            }
            root.ConversionTargetForChecks=(_,_)=>null;Invoke(root,"ConvertWidgetAsync");Pump(c.DrainAsync());check(Raw(f)==raw,"Canceled widget conversion through actual UI action has no side effects");
            Invoke(root,"PopulateMenu",(object?)null);var widgetMenu=menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherConvertWidgetToFolder",language));check(widgetMenu.Enabled,"Widget conversion is reachable with hidden source title");if(language=="de"&&dark)MenuImage(menu,"03-widget-context-dark.png");
            extract.PerformClick();Pump(c.DrainAsync());Until(()=>!Field<bool>(root,"structuralPending"));var created=c.Widgets.Single(w=>w.Name=="Umwandlung");check(created.Enabled&&created.Root.Items.Count==3,"Actual folder context action creates independent widget after save");
            using(var window=new App.LauncherWidgetForm(c.ProjectWidget(created.Id),language,_=>{},_=>throw new IOException(),()=>{}))
            {window.ApplyTheme(dark);window.Show();Application.DoEvents();if(language=="de"&&dark){using var image=window.RenderBitmap();image.Save(Path.Combine(Output,"02-extracted-widget-dark.png"));}}
        }
        Lifecycle(check);NoTarget(check);NativeHierarchy(check);
    }
    static void NoTarget(Action<bool,string> check)
    {
        using var f=Example();f.External(d=>d.Widgets=d.Widgets.Take(1).ToList());using var root=Window(f);Invoke(root,"PopulateMenu",(object?)null);var item=Field<ContextMenuStrip>(root,"menu").Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherConvertWidgetToFolder","de"));check(!item.Enabled&&item.ToolTipText!.Contains("Schnellstarter"),"Single-widget menu explains why no conversion target exists");
    }
    static void Lifecycle(Action<bool,string> check)
    {
        using var f=Example();var c=f.Context;using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c);manager.LauncherMessageSink=_=>{};manager.Start();Pump(manager.LauncherReady);foreach(var visible in manager.LauncherWindowsForChecks.Values)visible.Show();Application.DoEvents();var source=c.Widgets[0];var window=manager.LauncherWindowsForChecks[source.Id];var folder=Selected(f);Open(window,folder.Id);var mini=window.MiniForChecks!;
        f.Storage.Fail=true;Invoke(mini,"ConvertFolderAsync",folder);Pump(c.DrainAsync());f.Storage.Fail=false;Application.DoEvents();check(!window.IsDisposed&&!mini.IsDisposed&&c.Widgets.Count==3,"Definite failed conversion leaves existing windows and mini cascade open");
        Invoke(mini,"ConvertFolderAsync",Folder(c,source.Id,folder.Id));Pump(c.DrainAsync());Until(()=>mini.IsDisposed);Application.DoEvents();check(!window.IsDisposed&&!Field<bool>(window,"structuralPending")&&manager.LauncherWindowsForChecks.Count==3,"Successful extraction repairs only removed folder branch and releases family operation guard");
        var created=c.Widgets.Single(w=>w.Name=="Umwandlung");var extracted=manager.LauncherWindowsForChecks[created.Id];var target=c.Widgets.Single(w=>w.Name=="Zielwidget");var destination=((App.FolderLauncherItem)((App.FolderLauncherItem)target.Root.Items[0]).Content.Items[0]).Id;
        During(()=>{var dialog=Application.OpenForms.OfType<App.LauncherConversionForm>().Single();var combo=Field<ComboBox>(dialog,"widgets");combo.SelectedIndex=combo.FindStringExact(target.Name);var tree=Field<TreeView>(dialog,"folders");tree.SelectedNode=Nodes(tree.Nodes).Single(n=>n.Tag is Guid id&&id==destination);Field<TextBox>(dialog,"name").Text="Rückkehr";((Button)dialog.AcceptButton!).PerformClick();},()=>Pump((Task)Invoke(extracted,"ConvertWidgetAsync")!));
        Pump(c.DrainAsync());Until(()=>extracted.IsDisposed);check(manager.LauncherWindowsForChecks.ContainsKey(target.Id)&&c.Widgets.All(w=>w.Id!=created.Id)&&All(c.Widgets.Single(w=>w.Id==target.Id).Root.Items).Any(i=>i.Name=="Rückkehr"),"Actual modal Save to nested destination closes only confirmed source window");
        var targetWindow=manager.LauncherWindowsForChecks[target.Id];Open(targetWindow,((App.FolderLauncherItem)target.Root.Items[0]).Id);Open(targetWindow.MiniForChecks!,destination);Open(targetWindow.MiniForChecks!.MiniForChecks!,All(c.Widgets.Single(w=>w.Id==target.Id).Root.Items).Single(i=>i.Name=="Rückkehr").Id);
        using var image=targetWindow.MiniForChecks!.MiniForChecks!.MiniForChecks!.RenderBitmap();image.Save(Path.Combine(Output,"06-reconverted-folder-dark.png"));
    }
    static void NativeHierarchy(Action<bool,string> check)
    {
        foreach(float scale in new[]{1f,1.25f,1.5f,2f})using(var f=Example(3,3))using(var root=Window(f))
        {
            var folder=(App.FolderLauncherItem)f.Context.Widgets[0].Root.Items[0];Open(root,folder.Id);var caller=root.MiniForChecks!;var flags=root.FamilySurfaces.Select(x=>x.TopMost).ToArray();using var target=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de",_=>{},_=>{},()=>{});target.Show();Application.DoEvents();var targetFolder=(App.FolderLauncherItem)f.Context.Widgets[1].Root.Items[0];Open(target,targetFolder.Id);var targetMini=target.MiniForChecks!;
            using var dialog=new App.LauncherConversionForm(f.Context,f.Context.State.GetDocument()!,f.Context.Widgets[0].Id,"de",App.SystemWidgetStyle.Glow,true);dialog.Scale(new SizeF(scale,scale));
            During(()=> {check(dialog.Owner==caller&&root.FamilySurfaces.All(x=>!x.TopMost)&&target.FamilySurfaces.All(x=>!x.TopMost)&&App.LauncherDialogs.IsActive(target),"Conversion dialog demotes both affected families and owns caller at DPI scale "+scale);check(dialog.ClientRectangle.Contains(dialog.RectangleToClient(Field<TreeView>(dialog,"folders").RectangleToScreen(Field<TreeView>(dialog,"folders").ClientRectangle))),"Target hierarchy fits scaled dialog client area");((Button)dialog.CancelButton!).PerformClick();},()=>App.LauncherDialogs.Show(dialog,caller,f.Context.ProjectWidget(f.Context.Widgets[0].Id).Binding));
            dialog.Dispose();check(root.FamilySurfaces.Select(x=>x.TopMost).SequenceEqual(flags)&&targetMini.TopMost&&!App.LauncherDialogs.IsActive(target),"Cancel restores original affected-family topmost and modal scopes");
        }
    }
}
