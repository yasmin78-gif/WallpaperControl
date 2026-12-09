extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using Microsoft.Win32;

internal static class PowerWidgetTests
{
    private sealed class FakePower : App.IPowerActionService
    {
        internal readonly List<App.PowerAction> Requests = [];
        internal string? Reason;
        internal bool Fail;
        internal TaskCompletionSource? Gate;
        public string? UnavailableReason(App.PowerAction action) => Reason;
        public async Task ExecuteAsync(App.PowerAction action)
        {
            Requests.Add(action);
            if (Gate != null) await Gate.Task;
            if (Fail) throw new InvalidOperationException("simulated rejection");
        }
    }
    private static App.PowerWidgetSettings Value(App.PowerAction action = App.PowerAction.Shutdown) => new() { Action = action };
    internal static void Run(Action<bool, string> check, string output)
    {
        App.Localization.RefreshAvailableLanguages();
        Directory.CreateDirectory(output);
        Actions(check).GetAwaiter().GetResult();
        Exception? error = null;
        Thread thread = new(() => { try { Ui(check, output); } catch (Exception ex) { error = ex; } });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join();
        if (error != null) throw new InvalidOperationException("Power-Widget UI regression", error);
    }
    private static async Task Actions(Action<bool, string> check)
    {
        check(Value().Confirm, "Power: confirmation enabled by default");
        foreach (var area in new[] { new Rectangle(0, 0, 1920, 1040), new Rectangle(-1920, -1080, 1920, 1040), new Rectangle(40, 48, 1280, 720) })
        foreach (var size in new[] { new Size(476, 198), new Size(714, 297), new Size(952, 396) })
        foreach (var point in new[] { area.Location, new Point(area.Right - 58, area.Top), new Point(area.Left, area.Bottom - 58), new Point(area.Right - 58, area.Bottom - 58), new Point(area.Left + area.Width / 2, area.Top) })
        {
            var location = App.PowerActionDialog.VisibleLocation(new Rectangle(point, new Size(58, 58)), size, area);
            check(area.Contains(new Rectangle(location, size)), $"Power safety dialog fully inside working area: {area}/{size}/{point}");
        }
        foreach (var action in Enum.GetValues<App.PowerAction>())
        {
            FakePower fake = new(); App.PowerActionController controller = new(fake); int confirmations = 0;
            var result = await controller.RequestAsync(Value(action), () => false, selected => { confirmations++; check(selected == action, "Power confirmation names exact action: " + action); return Task.FromResult(true); });
            check(result == App.PowerActionResult.Requested && confirmations == 1 && fake.Requests.SequenceEqual(new[] { action }), "Power simulated dispatch without replacement: " + action);
        }
        FakePower cancelled = new();
        var cancelResult = await new App.PowerActionController(cancelled).RequestAsync(Value(), () => false, _ => Task.FromResult(false));
        check(cancelResult == App.PowerActionResult.Cancelled && cancelled.Requests.Count == 0, "Power Cancel never executes");
        FakePower blocked = new(); App.PowerActionController blockedController = new(blocked);
        check(await blockedController.RequestAsync(Value(), () => true, _ => throw new Exception("must not confirm")) == App.PowerActionResult.Suppressed && blocked.Requests.Count == 0,
            "Power edit/preview/position guard blocks before confirmation and dispatch");
        var disabled = Value(); disabled.Enabled = false;
        check(await blockedController.RequestAsync(disabled, () => false, _ => throw new Exception()) == App.PowerActionResult.Suppressed, "Power disabled instance cannot execute");
        var invalid = Value((App.PowerAction)999);
        check(await blockedController.RequestAsync(invalid, () => false, _ => throw new Exception()) == App.PowerActionResult.Suppressed, "Power unknown action cannot execute");
        FakePower unavailable = new() { Reason = "PowerUnavailable" };
        check(await new App.PowerActionController(unavailable).RequestAsync(Value(), () => false, _ => throw new Exception()) == App.PowerActionResult.Unavailable && unavailable.Requests.Count == 0,
            "Power unsupported action never prompts, substitutes, or executes");
        FakePower changed = new();
        check(await new App.PowerActionController(changed).RequestAsync(Value(), () => false, _ => { changed.Reason = "PowerPolicy"; return Task.FromResult(true); }) == App.PowerActionResult.Unavailable && changed.Requests.Count == 0,
            "Power capabilities/policy rechecked after confirmation");
        bool editing = false; FakePower editDuring = new();
        check(await new App.PowerActionController(editDuring).RequestAsync(Value(), () => editing, _ => { editing = true; return Task.FromResult(true); }) == App.PowerActionResult.Suppressed && editDuring.Requests.Count == 0,
            "Power entering configuration during confirmation cancels execution");
        FakePower burst = new() { Gate = new(TaskCreationOptions.RunContinuationsAsynchronously) };
        App.PowerActionController burstController = new(burst); var noConfirm = Value(); noConfirm.Confirm = false;
        var pending = burstController.RequestAsync(noConfirm, () => false, _ => throw new Exception());
        check(burstController.Busy && !pending.IsCompleted, "Power gate held while simulated execution is pending");
        var rapid = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => burstController.RequestAsync(noConfirm, () => false, _ => throw new Exception())));
        check(rapid.All(r => r == App.PowerActionResult.Suppressed) && burst.Requests.Count == 1, "Power burst across instances does not queue additional actions");
        burst.Gate.SetResult(); await pending;
        check(await burstController.RequestAsync(noConfirm, () => false, _ => throw new Exception()) == App.PowerActionResult.Suppressed, "Power cooldown rejects immediate click after completion");
        var deferred = new TaskCompletionSource<bool>(); FakePower snapshotFake = new(); App.PowerActionController snapshotController = new(snapshotFake);
        var original = Value(App.PowerAction.Lock); var snapshotTask = snapshotController.RequestAsync(original, () => false, _ => deferred.Task);
        original.Action = App.PowerAction.Shutdown; deferred.SetResult(true); await snapshotTask;
        check(snapshotFake.Requests.SequenceEqual(new[] { App.PowerAction.Lock }), "Power dispatch uses confirmed immutable action snapshot");
        FakePower failure = new() { Fail = true }; App.PowerActionController failureController = new(failure);
        check(await failureController.RequestAsync(noConfirm, () => false, _ => throw new Exception()) == App.PowerActionResult.Failed && !failureController.Busy && failure.Requests.Count == 1,
            "Power simulated OS rejection releases gate without fallback");
        check(App.WindowsPowerActionService.ExitFlags(App.PowerAction.Shutdown) == 8 && App.WindowsPowerActionService.ExitFlags(App.PowerAction.Restart) == 2 && App.WindowsPowerActionService.ExitFlags(App.PowerAction.SignOut) == 0,
            "Power native exit mappings contain no FORCE or FORCEIFHUNG flags (pure check, no native call)");
        App.WindowsPowerActionService.PowerCapabilities caps = new() { S3 = 1, S4 = 1, S5 = 1, HiberFile = 1, HiberFileType = 1 };
        check(App.WindowsPowerActionService.Supports(App.PowerAction.Sleep, caps) && !App.WindowsPowerActionService.Supports(App.PowerAction.Hibernate, caps), "Power reduced hiberfile cannot be used for hibernation");
        caps.HiberFileType = 2;
        check(App.WindowsPowerActionService.Supports(App.PowerAction.Hibernate, caps), "Power full hiberfile and S4 enable hibernation");
        caps = new() { AoAc = 1 };
        check(App.WindowsPowerActionService.Supports(App.PowerAction.Sleep, caps) && !App.WindowsPowerActionService.Supports(App.PowerAction.Hibernate, caps) && !App.WindowsPowerActionService.Supports(App.PowerAction.Shutdown, caps), "Power modern standby supported without inventing S4/S5 support");
    }
    private static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(target)!;
    private static void Ui(Action<bool, string> check, string output)
    {
        Dialogs(check, output);
        EmptyState(check, output);
        Tooltips(check);
        string key = @"Software\WallpaperControl.RegressionTests-Power-" + Guid.NewGuid().ToString("N");
        try
        {
            var a = Value(App.PowerAction.Sleep); a.Title = "Work"; a.Location = new(120, 130); a.IconArgb = Color.Aqua.ToArgb(); a.OpacityPercent = 0;
            var b = a.Duplicate(); b.Action = App.PowerAction.Lock; b.Title = "Lock"; b.Enabled = false; b.Confirm = false; b.IconSize = 32; b.ButtonSize = 80;
            App.WidgetSettings initial = new() { PowerWidgets = [a, b], ClockLanguageCode = "en" };
            initial.Save(key);
            var reloaded = App.WidgetSettings.Load(key);
            check(JsonSerializer.Serialize(initial.PowerWidgets) == JsonSerializer.Serialize(reloaded.PowerWidgets), "Power all instance settings and geometry survive persistence reload");
            check(a.Id != b.Id && a.Location != b.Location && a.Action == App.PowerAction.Sleep && a.Confirm && a.Enabled, "Power duplicate has independent identity/settings with offset geometry");
            var clone = initial.Clone(); clone.PowerWidgets[0].Title = "Changed";
            check(initial.PowerWidgets[0].Title == "Work", "Power settings clone is independent");
            bool invalidRejected = false;
            try { App.PowerWidgetSettings.Parse("[{\"Id\":\"" + Guid.NewGuid() + "\",\"Action\":999}]"); } catch (JsonException) { invalidRejected = true; }
            check(invalidRejected, "Power corrupt persisted action is rejected instead of becoming shutdown");
            bool missingRejected = false;
            try { App.PowerWidgetSettings.Parse("[{}]"); } catch (JsonException) { missingRejected = true; }
            check(missingRejected, "Power missing persisted identity/action cannot invent a new shutdown instance");
            var normalized = App.PowerWidgetSettings.Parse("[{\"Id\":\"" + Guid.NewGuid() + "\",\"Action\":0,\"IconSize\":999,\"ButtonSize\":1,\"OpacityPercent\":-1}]")[0];
            check(normalized.IconSize == 96 && normalized.ButtonSize == 40 && normalized.OpacityPercent == 0, "Power persisted presentation bounds normalized");
            FakePower fake = new();
            using App.WidgetManager manager = new(() => { }, registryPath: key, notesStore: new App.NotesStore(Path.Combine(output, "notes.json")), powerActions: fake);
            manager.Start(); manager.SetEditing(true);
            check(manager.PowerWindowsForChecks.Count == 1, "Power only enabled instances create windows");
            using App.WidgetSettingsEditor editor = new(manager.Settings, language: "en", preview: manager.Preview, powerActions: fake);
            editor.PowerAvailabilitySource = fake.UnavailableReason;
            editor.SelectWidget("PowerTitle"); editor.PowerCommand(a.Id, "duplicate");
            check(editor.ReadWidgetSettings(false).PowerWidgets.Count == 3 && manager.PowerWindowsForChecks.Count == 2 && App.WidgetSettings.Load(key).PowerWidgets.Count == 2, "Power duplicate previews without persisting");
            editor.PowerCommand(b.Id, "toggle");
            check(manager.PowerWindowsForChecks.Count == 3 && fake.Requests.Count == 0, "Power enable restores independent window without executing");
            Field<TextBox>(editor, "powerTitle").Text = "Configured";
            Field<NumericUpDown>(editor, "powerOpacity").Value = 15;
            var draft = editor.ReadWidgetSettings(false);
            check(draft.PowerWidgets.First(w => w.Id == b.Id).Title == "Configured" && draft.PowerWidgets.First(w => w.Id == a.Id).Title == "Work", "Power per-instance configuration stays independent");
            foreach (var widget in manager.PowerWindowsForChecks.Values)
                check(widget.ActivateAsync().GetAwaiter().GetResult() == App.PowerActionResult.Suppressed, "Power desktop clicks suppressed while settings are open");
            check(fake.Requests.Count == 0, "Power complete configuration/preview produced zero simulated executions");
            editor.ConfirmPowerRemovalForChecks = _ => false;
            editor.PowerCommand(b.Id, "delete");
            check(editor.ReadWidgetSettings(false).PowerWidgets.Count == 3, "Power cancelled instance deletion preserves collection");
            editor.ConfirmPowerRemovalForChecks = _ => true;
            editor.PowerCommand(b.Id, "delete");
            check(editor.ReadWidgetSettings(false).PowerWidgets.Count == 2 && manager.PowerWindowsForChecks.Count == 2 && App.WidgetSettings.Load(key).PowerWidgets.Count == 2, "Power confirmed deletion removes preview window without writing before Save");
            manager.CancelPreview(initial);
            check(manager.PowerWindowsForChecks.Count == 1 && manager.Settings.PowerWidgets.Count == 2, "Power discard restores original instance collection");
            manager.SetEditing(true); manager.Preview(draft); manager.CommitPreview(draft);
            check(App.WidgetSettings.Load(key).PowerWidgets.Count == 3 && App.WidgetSettings.Load(key).PowerWidgets.First(w => w.Id == b.Id).Title == "Configured", "Power save commits full independent collection");
            manager.SetEditing(true);
            var beforeMove = manager.Settings;
            var drag = Field<App.WidgetDragHandler>(manager.PowerWindowsForChecks[a.Id], "drag");
            Field<Action<Point>>(drag, "locationChanged")(new Point(212, 224));
            manager.Preview(beforeMove);
            check(manager.Settings.PowerWidgets.First(w => w.Id == a.Id).Location == new Point(212, 224), "Power subsequent option preview preserves live per-instance desktop position");
            manager.CommitPreview(beforeMove);
            check(App.WidgetSettings.Load(key).PowerWidgets.First(w => w.Id == a.Id).Location == new Point(212, 224), "Power Save persists live geometry even when editor baseline has old coordinates");
            using (var restarted = new App.WidgetManager(() => { }, registryPath: key, notesStore: new App.NotesStore(Path.Combine(output, "reload-notes.json")), powerActions: fake))
            { restarted.Start(); check(restarted.PowerWindowsForChecks.Count == 3, "Power manager recreation restores all enabled windows"); }
            foreach (string language in new[] { "de", "en" })
            {
                editor.ApplyPresentation(true, language);
                check(editor.WidgetKeys.Contains("PowerTitle") && App.Localization.Get("PowerConfirmMessage", language).Contains("{0}"), "Power localized settings and explicit action placeholder: " + language);
                check(Field<ComboBox>(editor, "powerAction").Items[(int)App.PowerAction.Restart]?.ToString() == (language == "de" ? "Neustart" : "Restart"), "Power action selector uses actual requested language: " + language);
            }
            editor.SelectWidget("PowerTitle");
            using (Form host = new() { ClientSize = new(1100, 800), ShowInTaskbar = false })
            {
                editor.Dock = DockStyle.Fill; host.Controls.Add(editor); host.Show();
                using Bitmap page = new(host.ClientSize.Width, host.ClientSize.Height);
                editor.DrawToBitmap(page, new Rectangle(Point.Empty, host.ClientSize));
                page.Save(Path.Combine(output, "power-settings.png"));
                host.Controls.Remove(editor); host.Close();
            }
            using Bitmap row = new(6 * 172, 112);
            using (Graphics graphics = Graphics.FromImage(row))
            {
                graphics.Clear(Color.FromArgb(21, 25, 33)); int x = 0;
                foreach (var action in Enum.GetValues<App.PowerAction>())
                {
                    using var bitmap = App.PowerWidgetRenderer.Draw(Value(action), "de", 96, false, false, out var hit);
                    check(hit.Size == new Size(58, 58), "Power reference button dimensions: " + action);
                    graphics.DrawImageUnscaled(bitmap, x, 6); x += 172;
                }
            }
            row.Save(Path.Combine(output, "power-reference.png"));
            foreach (var style in Enum.GetValues<App.SystemWidgetStyle>())
            foreach (bool hover in new[] { false, true })
            {
                using Bitmap next = new(58, 58, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using (Graphics graphics = Graphics.FromImage(next)) App.NextWidgetRenderer.Draw(graphics, next.Size, style, hover);
                using var power = App.PowerWidgetRenderer.Draw(new() { Style = style, ShowTitle = false }, "en", 96, hover, false, out var button);
                check(next.GetPixel(8, 29).ToArgb() == power.GetPixel(button.X + 8, button.Y + 29).ToArgb(),
                    $"Power background matches Next widget including alpha: {style}/{hover}: {next.GetPixel(8, 29)} / {power.GetPixel(button.X + 8, button.Y + 29)}");
            }
            using var transparent = App.PowerWidgetRenderer.Draw(new() { OpacityPercent = 0, ShowTitle = false }, "en", 96, false, false, out var bounds);
            check(transparent.GetPixel(bounds.X + 4, bounds.Y + 4).A == 0 && transparent.GetPixel(0, 0).A == 0, "Power fully transparent background has zero alpha");
            using var highDpi = App.PowerWidgetRenderer.Draw(new() { ButtonSize = 80 }, "en", 192, false, false, out var highBounds);
            check(highBounds.Width == 160, "Power scales button and hit bounds consistently at 200 percent");
            // Mouse movement can return to its start: cumulative movement must still cancel.
            FakePower clickFake = new(); bool guard = false;
            using App.PowerWidgetForm clickWidget = new(new(clickFake), () => guard, _ => { });
            var clickValue = Value(App.PowerAction.Lock); clickValue.Confirm = false; clickValue.Locked = true;
            clickWidget.Apply(clickValue, "en"); using var clickImage = clickWidget.RenderBitmap();
            var hitBounds = Field<Rectangle>(clickWidget, "buttonBounds"); var center = new Point(hitBounds.Left + hitBounds.Width / 2, hitBounds.Top + hitBounds.Height / 2);
            void Mouse(string method, Point point) => typeof(Control).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(clickWidget, [new MouseEventArgs(MouseButtons.Left, 1, point.X, point.Y, 0)]);
            Mouse("OnMouseDown", center); Mouse("OnMouseMove", new(center.X + 12, center.Y)); Mouse("OnMouseMove", center); Mouse("OnMouseUp", center);
            check(clickFake.Requests.Count == 0, "Power drag returning to origin does not execute");
            guard = true; Mouse("OnMouseDown", center); Mouse("OnMouseUp", center);
            check(clickFake.Requests.Count == 0, "Power mouse click while editing does not execute");
            guard = false; Mouse("OnMouseDown", center); Mouse("OnMouseUp", center);
            check(clickFake.Requests.SequenceEqual(new[] { App.PowerAction.Lock }), "Power normal click dispatches exactly one simulated action");
            var windows = manager.PowerWindowsForChecks.Values.ToArray(); manager.Dispose();
            check(windows.All(w => w.IsDisposed) && manager.PowerWindowsForChecks.Count == 0, "Power shutdown releases windows, menus and drag/tooltip resources");
            using (var raw = Registry.CurrentUser.CreateSubKey(key))
            {
                raw.SetValue("ClockWidgetEnabled", 1); raw.SetValue("PowerWidgetConfigurations", "[{\"Action\":999}]");
            }
            var damaged = App.WidgetSettings.Load(key);
            check(damaged.ClockEnabled && damaged.PowerWidgets.Count == 0, "Power malformed collection cannot prevent existing widget settings from loading");
            damaged.Save(key);
            using (var raw = Registry.CurrentUser.OpenSubKey(key))
                check(raw!.GetValue("PowerWidgetConfigurations") as string == "[{\"Action\":999}]", "Power incomplete load protects original persisted bytes from overwrite");
        }
        finally { Registry.CurrentUser.DeleteSubKeyTree(key, false); }
    }

    private static void Tooltips(Action<bool, string> check)
    {
        FakePower fake = new();
        using App.PowerWidgetForm first = new(new(fake), () => true, _ => { });
        using App.PowerWidgetForm second = new(new(fake), () => true, _ => { });
        var firstTooltip = Field<ToolTip>(first, "tooltip");
        var secondTooltip = Field<ToolTip>(second, "tooltip");
        _ = first.Handle; _ = second.Handle;
        check(firstTooltip.ShowAlways && secondTooltip.ShowAlways, "Power tooltip is enabled for inactive desktop windows");
        var firstValue = Value(); firstValue.ShowTitle = false; firstValue.Title = "Custom title";
        var secondValue = Value(App.PowerAction.Lock); secondValue.ShowTitle = false;
        second.Apply(secondValue, "en");
        string[] german = ["Herunterfahren", "Energie sparen", "Ruhezustand", "Neustart", "Computer sperren", "Abmelden"];
        string[] english = ["Shut down", "Sleep", "Hibernate", "Restart", "Lock computer", "Sign out"];
        foreach (var language in new[] { "de", "en" })
        foreach (var action in Enum.GetValues<App.PowerAction>())
        {
            firstValue.Action = action;
            first.Apply(firstValue, language);
            check(firstTooltip.GetToolTip(first) == (language == "de" ? german : english)[(int)action],
                $"Power hidden caption: tooltip immediately follows action/language, not custom title: {language}/{action}");
        }
        check(secondTooltip.GetToolTip(second) == "Lock computer", "Power action/language updates do not alter another instance tooltip");
        firstValue.ShowTitle = true; first.Apply(firstValue, "de");
        check(string.IsNullOrEmpty(firstTooltip.GetToolTip(first)) && first.AccessibleDescription == "Abmelden", "Power visible caption removes tooltip while preserving accessible action description");
        firstValue.Action = App.PowerAction.Restart; first.Apply(firstValue, "en");
        check(string.IsNullOrEmpty(firstTooltip.GetToolTip(first)), "Power visible caption stays without tooltip through action and language changes");
        firstValue.ShowTitle = false; first.Apply(firstValue, "en");
        check(firstTooltip.GetToolTip(first) == "Restart" && secondTooltip.GetToolTip(second) == "Lock computer", "Power hiding caption again immediately restores current action tooltip independently");
        check(fake.Requests.Count == 0, "Power tooltip changes never execute a system action");
    }

    private static void EmptyState(Action<bool, string> check, string output)
    {
        foreach (bool dark in new[] { false, true })
        {
            FakePower fake = new();
            using App.WidgetSettingsEditor editor = new(new(), dark: dark, language: "de", powerActions: fake);
            using Form host = new() { ClientSize = new(1000, 720), ShowInTaskbar = false };
            editor.Dock = DockStyle.Fill; host.Controls.Add(editor); editor.SelectWidget("PowerTitle"); host.Show();
            var empty = Field<Label>(editor, "powerEmpty");
            var options = Field<FlowLayoutPanel>(editor, "powerOptions");
            var preview = Field<PictureBox>(editor, "powerPreview");
            check(empty.Visible && empty.Text.Contains("Hinzufügen") && !options.Visible && !preview.Visible,
                $"Power empty state/{dark}: clear Add instruction replaces disabled options and empty preview");
            check(!Field<Button>(editor, "powerDuplicate").Enabled && !Field<Button>(editor, "powerDelete").Enabled,
                $"Power empty state/{dark}: instance-only commands disabled");
            using (Bitmap image = new(editor.Width, editor.Height))
            { editor.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size)); image.Save(Path.Combine(output, $"power-empty-{dark}.png")); }
            editor.PowerCommand(Guid.Empty, "add");
            check(!empty.Visible && options.Visible && options.Enabled && preview.Visible && preview.Image != null,
                $"Power Add/{dark}: active readable controls and live preview become visible");
            check(Field<CheckBox>(editor, "powerEnabled").Enabled && Field<CheckBox>(editor, "powerEnabled").ForeColor == App.AppTheme.TextPrimary(dark)
                && Field<Label>(editor, "powerAvailability").ForeColor == App.AppTheme.TextPrimary(dark),
                $"Power Add/{dark}: checkbox and status use readable theme foreground");
            check(preview.Height == preview.Image!.Height + 16 * editor.DeviceDpi / 96,
                $"Power Add/{dark}: preview reserves only actual widget height and small padding");
            check(fake.Requests.Count == 0, $"Power empty/Add/{dark}: no system actions");
            using (Bitmap image = new(editor.Width, editor.Height))
            { editor.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size)); image.Save(Path.Combine(output, $"power-added-{dark}.png")); }
            host.Close();
        }
    }

    private static void Dialogs(Action<bool, string> check, string output)
    {
        foreach (var language in new[] { "de", "en" })
        foreach (bool dark in new[] { false, true })
        foreach (bool execute in new[] { false, true })
        {
            Exception? error = null;
            using System.Windows.Forms.Timer timer = new() { Interval = 50 };
            timer.Tick += (_, _) =>
            {
                Form? dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Text == App.Localization.Get("PowerTitle", language));
                if (dialog == null) return;
                timer.Stop();
                try
                {
                    check(dialog.TopMost && dialog.Parent == null && dialog.AcceptButton == dialog.CancelButton,
                        $"Power {language}/{dark}/{execute} confirmation is independent, topmost and defaults to Cancel");
                    check(dialog.Controls.OfType<Label>().Single().Text.Contains(App.Localization.Get("PowerRestart", language)),
                        $"Power {language}/{dark}/{execute} confirmation explicitly names Restart");
                    check(Screen.FromControl(dialog).WorkingArea.Contains(dialog.Bounds),
                        $"Power {language}/{dark}/{execute} real confirmation stays fully visible at screen edge");
                    using Bitmap image = new(dialog.Width, dialog.Height);
                    dialog.DrawToBitmap(image, new Rectangle(Point.Empty, dialog.Size));
                    image.Save(Path.Combine(output, $"power-confirm-{language}-{dark}.png"));
                    if (execute)
                        dialog.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Single(b => b.DialogResult == DialogResult.OK).PerformClick();
                    else ((Button)dialog.CancelButton!).PerformClick();
                }
                catch (Exception ex) { error = ex; dialog.Close(); }
            };
            timer.Start();
            var area = Screen.PrimaryScreen!.WorkingArea;
            var anchor = execute ? new Rectangle(area.Right - 58, area.Bottom - 58, 58, 58) : new Rectangle(area.Left + area.Width / 2, area.Top, 58, 58);
            bool confirmed = App.PowerActionDialog.Confirm(App.PowerAction.Restart, language, anchor, dark);
            if (error != null) throw error;
            check(confirmed == execute, $"Power {language}/{dark}/{execute} dialog returns only explicit confirmation (no system service)");
        }
    }
}
