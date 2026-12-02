extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class PinnedNoteTests
{
    internal static int Reload(string path,string expected)
    {
        bool correct=false;
        var thread=new Thread(()=>
        {
            using var manager=new App.WidgetManager(()=>{},registryPath:path);
            manager.Start(); Application.DoEvents();
            var widget=FirstNote(manager);
            correct=expected.StartsWith("colors:")
                ? System.Text.Json.JsonSerializer.Serialize(manager.Settings.PinnedNotes)==expected[7..]
                    && Widgets(manager).Count==manager.Settings.PinnedNotes.Count
                : expected=="multiple"
                ? manager.Settings.PinnedNotes.Count==2 && manager.Settings.PinnedNotes[0].Message=="Erster Zettel."
                    && manager.Settings.PinnedNotes[1].Message=="Zweiter Zettel." && Widgets(manager).Count==2
                    && manager.Settings.PinnedNotes[1].Location==new Point(556,145)
                : FirstMessage(manager)==(expected=="present"?"Die Katze hat Futter.":"")
                    && (expected=="present" ? widget?.Visible==true : widget==null);
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join();
        return correct?0:1;
    }
    private static void ReloadInProcess(string path,string expected)
    {
        var start=new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute=false, CreateNoWindow=true };
        start.ArgumentList.Add("--pinned-note-reload"); start.ArgumentList.Add(path); start.ArgumentList.Add(expected);
        using var child=System.Diagnostics.Process.Start(start)!;
        Check(child.WaitForExit(15000)&&child.ExitCode==0,"Persistence across process restart: "+(expected.StartsWith("colors:")?"colored notes":expected));
    }
    internal static void Run(string output)
    {
        Exception? error=null;
        var thread=new Thread(()=> { try { Application.SetHighDpiMode(HighDpiMode.PerMonitorV2); Ui(Path.GetFullPath(output)); } catch(Exception ex) {error=ex;} });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join(); if(error!=null)throw error;
    }
    private static void Check(bool value,string label) { if(!value)throw new Exception(label); Console.WriteLine("PASS "+label); }
    private static void Pump(int ms=80) { var start=Environment.TickCount64; while(Environment.TickCount64-start<ms) { Application.DoEvents(); Thread.Sleep(8); } }
    private static void Mouse(Form form,string method,Point p) => form.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(form,new object[]{new MouseEventArgs(MouseButtons.Left,1,p.X,p.Y,0)});
    private static Dictionary<Guid,App.PinnedNoteWidgetForm> Widgets(App.WidgetManager manager) =>
        (Dictionary<Guid,App.PinnedNoteWidgetForm>)typeof(App.WidgetManager).GetField("pinnedWidgets",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(manager)!;
    private static App.PinnedNoteWidgetForm? FirstNote(App.WidgetManager manager) =>
        ((Dictionary<Guid,App.PinnedNoteWidgetForm>)typeof(App.WidgetManager).GetField("pinnedWidgets",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(manager)!).Values.FirstOrDefault();
    private static string FirstMessage(App.WidgetManager manager) => manager.Settings.PinnedNotes.FirstOrDefault()?.Message ?? "";
    private static void Composer(string checkOutput, Form background)
    {
        string path=@"Software\WallpaperControl.PinnedComposerTests\"+Guid.NewGuid().ToString("N");
        const BindingFlags fields=BindingFlags.Instance|BindingFlags.NonPublic;
        try
        {
            var options=new App.WidgetSettings { PinnedComposerEnabled=true, PinnedComposerLocked=true,
                PinnedComposerStyle=App.SystemWidgetStyle.Clean, PinnedComposerLocation=new Point(150,145), ClockLanguageCode="de" };
            App.WidgetSettings? preview=null;
            using(var editor=new App.WidgetSettingsEditor(options,preview:value=>preview=value))
            {
                var read=editor.ReadWidgetSettings(false);
                Check(read.PinnedComposerEnabled&&read.PinnedComposerLocked&&read.PinnedComposerStyle==App.SystemWidgetStyle.Clean,
                    "Widget settings controls load composer preferences");
                var changed=options.Clone(); changed.PinnedComposerEnabled=false; changed.PinnedComposerLocked=false; changed.PinnedComposerStyle=App.SystemWidgetStyle.Glow;
                editor.LoadSettings(changed); read=editor.ReadWidgetSettings(false);
                Check(!read.PinnedComposerEnabled&&!read.PinnedComposerLocked&&read.PinnedComposerStyle==App.SystemWidgetStyle.Glow,
                    "Widget settings controls restore composer preferences");
                var enabled=(CheckBox)typeof(App.WidgetSettingsEditor).GetField("pinnedComposerEnabled",fields)!.GetValue(editor)!;
                enabled.Checked=true;
                Check(preview?.PinnedComposerEnabled==true,"Composer enable control triggers live preview");
                foreach(string language in new[]{"de","en","fr","es","ja"})
                {
                    editor.ApplyPresentation(false,language);
                    Check(enabled.Text==App.Localization.Get("PinnedComposerEnabled",language),"Composer controls translated: "+language);
                }
            }
            options.Save(path);
            var loaded=App.WidgetSettings.Load(path);
            Check(loaded.PinnedComposerEnabled&&loaded.PinnedComposerLocked&&loaded.PinnedComposerStyle==App.SystemWidgetStyle.Clean
                &&loaded.PinnedComposerLocation==options.PinnedComposerLocation,"Composer preferences survive reload");
            using var manager=new App.WidgetManager(()=>{},registryPath:path); manager.Start();
            var composer=(App.PinnedNoteComposerWidgetForm)typeof(App.WidgetManager).GetField("pinnedComposer",fields)!.GetValue(manager)!;
            Check(composer.Visible&&FirstNote(manager)==null,
                "Composer remains available without an active note");
            // Raise above the controlled background just for the screenshot of the real layered window.
            composer.Owner=background; composer.BringToFront(); Pump();
            using(var capture=new Bitmap(background.Width,background.Height))
            {
                using(var g=Graphics.FromImage(capture))g.CopyFromScreen(background.Location,Point.Empty,background.Size);
                capture.Save(Path.Combine(checkOutput,"widget-composer-100.png"));
            }
            var action=new Point(100*composer.DeviceDpi/96,70*composer.DeviceDpi/96);
            bool edited=false;
            using(var timer=new System.Windows.Forms.Timer { Interval=50 })
            {
                timer.Tick+=(_,_)=>
                {
                    var editor=Application.OpenForms.OfType<App.PinnedNoteEditorForm>().FirstOrDefault();
                    if(editor==null)return; timer.Stop(); editor.MessageBox.Text="Direkt vom Desktop."; editor.PinButton.PerformClick(); edited=true;
                };
                timer.Start(); Mouse(composer,"OnMouseDown",action); Mouse(composer,"OnMouseUp",action);
            }
            Check(edited&&FirstMessage(manager)=="Direkt vom Desktop.","Desktop action opens editor and pins without main window");
            var note=FirstNote(manager)!;
            Check(note.Visible,"Desktop compose immediately displays the note");
            bool existingLoaded=false;
            using(var timer=new System.Windows.Forms.Timer { Interval=50 })
            {
                timer.Tick+=(_,_)=>
                {
                    var editor=Application.OpenForms.OfType<App.PinnedNoteEditorForm>().FirstOrDefault();
                    if(editor==null)return; timer.Stop(); existingLoaded=editor.MessageBox.Text=="Direkt vom Desktop.";
                    editor.MessageBox.Text="Cancelled"; editor.Close();
                };
                timer.Start(); Mouse(note,"OnMouseDoubleClick",new Point(100,130));
            }
            Check(existingLoaded&&FirstMessage(manager)=="Direkt vom Desktop.","Desktop editing loads existing note; cancel preserves it");
            bool newEditorEmpty=false;
            using(var timer=new System.Windows.Forms.Timer { Interval=50 })
            {
                timer.Tick+=(_,_)=>
                {
                    var editor=Application.OpenForms.OfType<App.PinnedNoteEditorForm>().FirstOrDefault();
                    if(editor==null)return; timer.Stop(); newEditorEmpty=editor.MessageBox.Text.Length==0;
                    editor.MessageBox.Text="Zweiter Desktopzettel."; editor.PinButton.PerformClick();
                };
                timer.Start(); Mouse(composer,"OnMouseDown",action); Mouse(composer,"OnMouseUp",action);
            }
            Check(newEditorEmpty&&manager.Settings.PinnedNotes.Count==2,"Composer opens empty editor and creates another independent note");
            foreach(var style in Enum.GetValues<App.SystemWidgetStyle>())
            {
                options.PinnedComposerStyle=style; composer.Apply(options);
                using var bitmap=composer.RenderBitmap(144);
                Check(bitmap.Width==495&&bitmap.Height==162,$"Composer {style} scales at 150 percent");
            }
            var pin=new Point(225*note.DeviceDpi/96,40*note.DeviceDpi/96);
            Mouse(note,"OnMouseDown",pin); Mouse(note,"OnMouseUp",pin); Pump(400);
            Check(composer.Visible&&manager.Settings.PinnedNotes.Single().Message=="Zweiter Desktopzettel.","Taking down one note leaves composer and second note available");
            manager.RemovePinnedNote(manager.Settings.PinnedNotes[0].Id);
            var baseline=manager.Settings; var draft=baseline.Clone(); draft.PinnedComposerEnabled=false;
            manager.Preview(draft);
            Check(typeof(App.WidgetManager).GetField("pinnedComposer",fields)!.GetValue(manager)==null,"Composer can be disabled in widget preview");
            manager.CancelPreview(baseline);
            Check(typeof(App.WidgetManager).GetField("pinnedComposer",fields)!.GetValue(manager) is Form { Visible:true },"Discard restores composer");
        }
        finally { Registry.CurrentUser.DeleteSubKeyTree(path,false); }
    }
    private static void Multiple(string output)
    {
        var fullHd=new App.PinnedNoteDisplay(new Rectangle(0,0,1920,1040),96);
        var scaled=fullHd with { Dpi=144 };
        Check(App.PinnedNotePlacement.Slots(new[]{fullHd}).Count==12,"Full HD working area permits 12 notes at 100 percent");
        Check(App.PinnedNotePlacement.Slots(new[]{scaled}).Count==4,"150 percent scaling reduces Full HD capacity to 4");
        Check(App.PinnedNotePlacement.Slots(new[]{fullHd,scaled with { WorkingArea=new Rectangle(1920,0,1920,1040) }}).Count==16,
            "Capacities of mixed DPI monitors are added");
        Check(App.PinnedNotePlacement.Slots(new[]{new App.PinnedNoteDisplay(new Rectangle(0,0,3840,2120),96)}).Count==48,
            "4K working area permits more notes");
        Check(App.PinnedNotePlacement.Slots(new[]{new App.PinnedNoteDisplay(new Rectangle(0,0,300,200),96)}).Count==0,
            "No slot is offered when a note cannot fit");
        var slots=App.PinnedNotePlacement.Slots(new[]{fullHd});
        var occupied=new App.PinnedNoteEntry(Guid.NewGuid(),"Occupied",slots[0].X,slots[0].Y);
        Point free=App.PinnedNotePlacement.FindLocation(new[]{occupied},new[]{fullHd},slots[0].Location);
        Check(!slots[0].IntersectsWith(new Rectangle(free,new Size(420,320))),"New note is placed outside occupied slot");
        string path=@"Software\WallpaperControl.MultiplePinnedTests\"+Guid.NewGuid().ToString("N");
        try
        {
            using(var legacy=Registry.CurrentUser.CreateSubKey(path))
            { legacy.SetValue("PinnedMessage","Die Katze hat Futter."); legacy.SetValue("PinnedX",100); legacy.SetValue("PinnedY",120); }
            var migrated=App.WidgetSettings.Load(path);
            Check(migrated.PinnedNotes.Count==1&&migrated.PinnedNotes[0].Message=="Die Katze hat Futter."
                &&migrated.PinnedNotes[0].Location==new Point(100,120),"Legacy note is migrated with text and position");
            migrated.PinnedNotes.Clear(); migrated.Save(path);
            Check(App.WidgetSettings.Load(path).PinnedNotes.Count==0,"Empty collection does not resurrect legacy note");
            using(var key=Registry.CurrentUser.CreateSubKey(path))key.SetValue("PinnedNotes","{broken");
            using(var broken=new App.WidgetManager(()=>{},registryPath:path))
                Check(!broken.SavePinnedMessage(null,"Must not overwrite"),"Incomplete settings load cannot overwrite stored notes");
            using(var key=Registry.CurrentUser.OpenSubKey(path))Check((string?)key!.GetValue("PinnedNotes")=="{broken","Corrupt note data remains available for recovery");
            using(var key=Registry.CurrentUser.CreateSubKey(path))key.SetValue("PinnedNotes","[]");
            bool saved=false;
            using(var editor=new App.PinnedNoteEditorForm("A note","de",_=> { saved=true; return true; },()=>false))
            {
                editor.Show(); editor.PinButton.PerformClick();
                Check(!saved&&editor.Visible,"Capacity changes while composing keep the draft open without saving");
                editor.Close();
            }
            using var manager=new App.WidgetManager(()=>{},registryPath:path) { PinnedCapacity=()=>2 };
            Check(manager.SavePinnedMessage(null,"Erster Zettel.")&&manager.SavePinnedMessage(null,"Zweiter Zettel."),"Two notes can be pinned independently");
            var original=manager.Settings.PinnedNotes.ToArray();
            Check(!manager.SavePinnedMessage(null,"Dritter Zettel.")&&manager.Settings.PinnedNotes.Count==2,"Capacity blocks a third note without modifying existing notes");
            Check(manager.Settings.PinnedNotes.Select(note=>note.Id).Distinct().Count()==2,"Every note has an independent identity");
            Check(manager.SavePinnedMessage(original[0].Id,"Bearbeitet.")&&manager.Settings.PinnedNotes[1]==original[1],"Editing one note preserves the other");
            manager.SavePinnedMessage(original[0].Id,"Erster Zettel.");
            manager.UpdatePinnedNoteLocation(original[0].Id,new Point(120,145));
            manager.UpdatePinnedNoteLocation(original[1].Id,new Point(556,145));
            var snapshot=manager.Settings; snapshot.PinnedNotes.Clear();
            Check(manager.Settings.PinnedNotes.Count==2,"Settings snapshots own an independent collection");
            ReloadInProcess(path,"multiple");
            Check(manager.Settings.PinnedNotes.All(note=>Enum.IsDefined(note.PinColor)),"New notes receive valid random pin colors");
            Check(manager.Settings.PinnedNotes.Select(note=>note.PinColor).SequenceEqual(original.Select(note=>note.PinColor)),
                "Editing and moving notes preserve their assigned colors");
            ReloadInProcess(path,"colors:"+System.Text.Json.JsonSerializer.Serialize(manager.Settings.PinnedNotes));
            using var background=new Form { FormBorderStyle=FormBorderStyle.None, StartPosition=FormStartPosition.Manual,
                Location=new Point(80,80),ClientSize=new Size(940,460),BackColor=Color.FromArgb(22,31,53),ShowInTaskbar=false };
            background.Show(); manager.Start();
            foreach(var note in Widgets(manager).Values) { note.Owner=background; note.BringToFront(); }
            Pump();
            using(var capture=new Bitmap(background.Width,background.Height))
            { using(var g=Graphics.FromImage(capture))g.CopyFromScreen(background.Location,Point.Empty,background.Size);
                capture.Save(Path.Combine(output,"widget-multiple-100.png")); }
            manager.PinnedCapacity=()=>1;
            Check(!manager.SavePinnedMessage(null,"Mehr.")&&manager.Settings.PinnedNotes.Count==2,"Reduced screen capacity preserves existing notes");
            Check(manager.SavePinnedMessage(original[0].Id,"Weiter bearbeitbar."),"Editing existing notes remains possible above reduced capacity");
            var before=manager.Settings;
            Check(manager.RemovePinnedNote(original[0].Id)&&manager.Settings.PinnedNotes.Single().Id==original[1].Id,"Removing one note preserves the other");
            manager.CancelPreview(before);
            Check(manager.Settings.PinnedNotes.Count==1,"Discarding settings does not resurrect removed notes");
            manager.PinnedCapacity=()=>2;
            Check(manager.SavePinnedMessage(null,"Neuer Zettel."),"Removing a note releases capacity");
            manager.CommitPreview(before);
            Check(manager.Settings.PinnedNotes.Any(note=>note.Message=="Neuer Zettel."),"Saving stale settings preserves new notes");
            background.Close();
        }
        finally { Registry.CurrentUser.DeleteSubKeyTree(path,false); }
    }
    private static void PinColors(string output)
    {
        var legacy=App.PinnedNotePlacement.Parse("[{\"Id\":\""+Guid.NewGuid()+"\",\"Message\":\"Old note\",\"X\":0,\"Y\":0}]");
        Check(legacy.Single().PinColor==App.PinnedPinColor.Red,"Notes without color retain the original red pin");
        var invalid=legacy[0] with { PinColor=(App.PinnedPinColor)999 };
        Check(App.PinnedNotePlacement.Parse(System.Text.Json.JsonSerializer.Serialize(new[]{invalid})).Single().PinColor==App.PinnedPinColor.Red,
            "Unknown stored colors safely fall back to red");
        Check(Enumerable.Range(0,100).Select(_=>App.PinnedPinColors.Choose()).All(color=>Enum.IsDefined(color)),
            "Random color selection stays within the supported palette");
        using var red=App.PinnedNoteRenderer.Render("Die Katze hat Futter.");
        var fingerprints=new HashSet<string>();
        var widgets=new List<App.PinnedNoteWidgetForm>();
        using var background=new Form { FormBorderStyle=FormBorderStyle.None, StartPosition=FormStartPosition.Manual,
            Location=new Point(80,80),ClientSize=new Size(1340,710),BackColor=Color.FromArgb(22,31,53),ShowInTaskbar=false };
        background.Show();
        try
        {
            int index=0;
            foreach(var color in Enum.GetValues<App.PinnedPinColor>())
            {
                using var rendered=App.PinnedNoteRenderer.Render("Die Katze hat Futter.",pinColor:color);
                using var stream=new MemoryStream(); rendered.Save(stream,ImageFormat.Png);
                fingerprints.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream.ToArray())));
                Check(rendered.GetPixel(100,200)==red.GetPixel(100,200)&&rendered.GetPixel(0,0).A==0,
                    $"{color} pin keeps paper and transparent background unchanged");
                var note=new App.PinnedNoteWidgetForm("Die Katze hat Futter.","de",
                    new Point(96+(index%3)*436,96+(index/3)*336),_=>{},()=>true,pinColor:color);
                widgets.Add(note); note.Show(background); index++;
            }
            Check(fingerprints.Count==Enum.GetValues<App.PinnedPinColor>().Length,"All six rendered pin colors are visually distinct");
            Pump();
            using var capture=new Bitmap(background.Width,background.Height);
            using(var g=Graphics.FromImage(capture))g.CopyFromScreen(background.Location,Point.Empty,background.Size);
            capture.Save(Path.Combine(output,"widget-pin-colors-100.png"));
        }
        finally { foreach(var note in widgets) { note.Close(); note.Dispose(); } background.Close(); }
    }
    private static void EditorStyles(string output)
    {
        foreach(var style in Enum.GetValues<App.SystemWidgetStyle>())
        foreach(bool dark in new[]{true,false})
        {
            using var editor=new App.PinnedNoteEditorForm("Die Katze hat Futter.","de",_=>true,style:style,darkMode:dark);
            var palette=App.WidgetDrawing.GetPalette(style);
            Color background=dark?Color.FromArgb(255,palette.panel):App.AppTheme.WindowBackground(false);
            Color input=dark?Color.FromArgb(background.R+10,background.G+12,background.B+15):App.AppTheme.InputBackground(false);
            Check(editor.BackColor==background,$"{style}/{dark} editor uses shared dialog background");
            Check(editor.MessageBox.BackColor==input&&editor.MessageBox.ForeColor==(dark?Color.FromArgb(255,palette.text):App.AppTheme.TextPrimary(false)),
                $"{style}/{dark} message input uses readable widget theme");
            Check(editor.PinButton.FlatStyle==FlatStyle.Flat&&editor.PinButton.FlatAppearance.BorderColor==(dark?Color.FromArgb(255,palette.accent):Color.FromArgb(29,105,184)),
                $"{style}/{dark} buttons use widget accent");
            editor.StartPosition=FormStartPosition.Manual; editor.Location=new Point(180,160); editor.TopMost=true; editor.Show(); editor.Activate(); Pump(180);
            using(var capture=new Bitmap(editor.Width,editor.Height))
            {
                using(var g=Graphics.FromImage(capture))g.CopyFromScreen(editor.Location,Point.Empty,editor.Size);
                capture.Save(Path.Combine(output,$"editor-{style}-{(dark?"dark":"light")}.png"));
            }
            editor.MessageBox.Text=new string('x',1000);
            var error=(Label)typeof(App.PinnedNoteEditorForm).GetField("error",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(editor)!;
            Check(!editor.PinButton.Enabled&&error.Text.Length>0&&error.ForeColor==(dark?Color.FromArgb(245,160,145):Color.Firebrick),
                $"{style}/{dark} overflow warning keeps contrasting error color");
            editor.Close();
        }
    }
    private static void Ui(string output)
    {
        Directory.CreateDirectory(output);
        Multiple(output);
        PinColors(output);
        EditorStyles(output);
        const string sample="Die Katze hat Futter.";
        Check(App.PinnedNoteRenderer.Fits(sample),"Sample fits");
        const string screenshotMessage = "Die Katze hat schon Futter";
        const string longerMessage = "Die Katze hat Futter. Bitte gieße heute Abend noch die Blumen. Ich bin gegen acht wieder zu Hause.";
        Check(App.PinnedNoteRenderer.Fits(screenshotMessage),"Reported short message fits");
        Check(App.PinnedNoteRenderer.Fits("Die Katze hat schonFutter"),"Reported message also fits without missing word separator");
        Check(App.PinnedNoteRenderer.Fits(longerMessage),"Longer message fits with smaller handwriting");
        Check(App.PinnedNoteRenderer.Layout(longerMessage).FontSize < App.PinnedNoteRenderer.Layout(sample).FontSize,
            "Handwriting shrinks for longer messages");
        Check(App.PinnedNoteRenderer.Layout(sample).FontSize == 44,"Short messages keep original large handwriting");
        Check(App.PinnedNoteRenderer.Layout(new string('W',1000)).FontSize == App.PinnedNoteRenderer.MinimumFontSize,
            "Font never shrinks below readable minimum");
        Check(!App.PinnedNoteRenderer.Fits(new string('W',1000)),"Oversized text rejected");
        Check(!App.PinnedNoteRenderer.Fits(" \r\n "),"Blank text rejected");
        Check(!App.PinnedNoteRenderer.Fits(string.Join("\n",Enumerable.Repeat("a",30))),"Excess explicit lines rejected");
        Check(App.PinnedNoteRenderer.Fits("Hallo!\nBis später."),"Explicit line breaks fit");
        string path=@"Software\WallpaperControl.PinnedTests\"+Guid.NewGuid().ToString("N");
        try
        {
            using(var manager=new App.WidgetManager(()=>{},registryPath:path)) Check(manager.SavePinnedMessage(sample),"Pin persisted");
            ReloadInProcess(path,"present");
            using(var manager=new App.WidgetManager(()=>{},registryPath:path))
            {
                Check(FirstMessage(manager)==sample,"Message restored in new manager instance");
                using(var editor=new App.PinnedNoteEditorForm(sample,"de",manager.SavePinnedMessage))
                {
                    editor.Show(); editor.MessageBox.Text="Changed but cancelled"; editor.Close();
                    Check(FirstMessage(manager)==sample,"Cancel preserves existing note");
                }
                using(var editor=new App.PinnedNoteEditorForm(sample,"de",manager.SavePinnedMessage))
                {
                    editor.Show(); editor.MessageBox.Text=screenshotMessage; Check(editor.PinButton.Enabled,"Dialog accepts reported message with adaptive handwriting");
                    editor.MessageBox.Text=new string('x',1000); Check(!editor.PinButton.Enabled,"Dialog blocks overflowing message");
                    editor.MessageBox.Text="Bis später.";
                    var shiftEnter=new KeyEventArgs(Keys.Enter|Keys.Shift);
                    typeof(Control).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(editor.MessageBox,new object[]{shiftEnter});
                    Check(!shiftEnter.SuppressKeyPress,"Shift+Enter retains native multiline input");
                    var enter=new KeyEventArgs(Keys.Enter);
                    typeof(Control).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(editor.MessageBox,new object[]{enter});
                    Check(enter.SuppressKeyPress,"Enter pins without inserting newline");
                    Check(FirstMessage(manager)=="Bis später.","Editor updates existing message");
                }
                Check(manager.SavePinnedMessage(sample),"Restore sample");
            }
            using var background=new Form { FormBorderStyle=FormBorderStyle.None, StartPosition=FormStartPosition.Manual, Location=new Point(80,80),ClientSize=new Size(650,480),BackColor=Color.FromArgb(22,31,53),ShowInTaskbar=false };
            background.Show();
            Composer(checkOutput: output, background: background);
            bool removed=false; Point? moved=null;
            using var note=new App.PinnedNoteWidgetForm(sample,"de",new Point(150,145),p=>moved=p,()=> { removed=true; using var m=new App.WidgetManager(()=>{},registryPath:path); return m.SavePinnedMessage(""); });
            note.Show(background); Pump();
            foreach(var (name,color) in new[]{("dark",Color.FromArgb(22,31,53)),("light",Color.FromArgb(245,245,240))})
            {
                background.BackColor=color; background.Refresh(); Pump();
                using var capture=new Bitmap(background.Width,background.Height); using(var g=Graphics.FromImage(capture))g.CopyFromScreen(background.Location,Point.Empty,background.Size);
                capture.Save(Path.Combine(output,"widget-"+name+"-100.png"),ImageFormat.Png);
            }
            foreach(int dpi in new[]{96,144,192})
            {
                using var rendered=App.PinnedNoteRenderer.Render(sample,dpi);
                Check(rendered.Width==420*dpi/96&&rendered.Height==320*dpi/96,$"Renderer size at {dpi} DPI");
                rendered.Save(Path.Combine(output,$"renderer-{dpi}.png"));
            }
            note.Apply(longerMessage,"de"); Pump();
            Check(note.ClientSize == new Size(420*note.DeviceDpi/96,320*note.DeviceDpi/96),"Long message retains note dimensions");
            using(var capture = new Bitmap(background.Width,background.Height))
            {
                using(var g=Graphics.FromImage(capture))g.CopyFromScreen(background.Location,Point.Empty,background.Size);
                capture.Save(Path.Combine(output,"widget-auto-font-100.png"));
            }
            note.Apply(sample,"de");
            var pin=new Point(225*note.DeviceDpi/96,40*note.DeviceDpi/96);
            Mouse(note,"OnMouseMove",pin); Pump();
            Mouse(note,"OnMouseDown",pin); Mouse(note,"OnMouseUp",pin); Pump(400);
            Check(removed&&!note.Visible,"Pin click removes note after animation");
            using(var manager=new App.WidgetManager(()=>{},registryPath:path))Check(FirstMessage(manager)=="","Removed note remains absent in new manager instance");
            ReloadInProcess(path,"absent");
            background.Close();
            using var desktopNote = new App.PinnedNoteWidgetForm(sample,"de",new Point(150,145),_=>{},()=>true);
            desktopNote.Show();
            bool attached=App.DesktopWidgetNative.AttachToDesktop(desktopNote,desktopNote.Location);
            Check(attached,"Widget attached to Windows desktop"); Pump(250);
            using var desktopCapture=new Bitmap(desktopNote.Width,desktopNote.Height);
            using(var g=Graphics.FromImage(desktopCapture))g.CopyFromScreen(desktopNote.PointToScreen(Point.Empty),Point.Empty,desktopNote.Size);
            desktopCapture.Save(Path.Combine(output,"widget-desktop-100.png"));
            desktopNote.Close();
        }
        finally { Registry.CurrentUser.DeleteSubKeyTree(path,false); }
    }
}
