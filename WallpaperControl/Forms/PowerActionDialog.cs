namespace WallpaperControl;

internal static class PowerActionDialog
{
    internal static bool Confirm(PowerAction action, string language, Rectangle anchor, bool dark = false)
        => Show(string.Format(Localization.Get("PowerConfirmMessage", language), Localization.Get("Power" + action, language)), language, anchor, true, dark) == DialogResult.OK;
    internal static void ShowError(string reason, PowerAction action, string language, Rectangle anchor, bool dark = false)
        => Show(Localization.Get("Power" + action, language) + ": " + Localization.Get(reason, language), language, anchor, false, dark);

    private static DialogResult Show(string message, string language, Rectangle anchor, bool confirmation, bool dark)
    {
        // A separate top-level owner avoids inheriting the desktop widget's WorkerW parent
        // and WS_EX_NOACTIVATE. Cancel is the focused/default button; Escape always cancels.
        using Form dialog = new()
        {
            Text = Localization.Get("PowerTitle", language), TopMost = true, ShowInTaskbar = false,
            FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false,
            StartPosition = FormStartPosition.Manual, ClientSize = new(460, 160), AutoScaleMode = AutoScaleMode.Dpi
        };
        Label label = new() { Text = message, AutoSize = false, Dock = DockStyle.Fill, Padding = new(18) };
        FlowLayoutPanel buttons = new() { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft, Padding = new(8) };
        Button cancel = new() { Text = Localization.Get(confirmation ? "PowerCancel" : "PowerClose", language), AutoSize = true, DialogResult = DialogResult.Cancel };
        buttons.Controls.Add(cancel); dialog.CancelButton = cancel; dialog.AcceptButton = cancel;
        if (confirmation)
        {
            Button execute = new() { Text = Localization.Get("PowerExecute", language), AutoSize = true, DialogResult = DialogResult.OK };
            buttons.Controls.Add(execute);
        }
        dialog.Controls.Add(label); dialog.Controls.Add(buttons);
        CalendarSourceDialogStyle.Apply(dialog, dark);
        dialog.StartPosition = FormStartPosition.Manual;
        void PositionDialog()
        {
            var area = Screen.FromRectangle(anchor).WorkingArea;
            dialog.Size = new(Math.Min(dialog.Width, area.Width), Math.Min(dialog.Height, area.Height));
            dialog.Location = VisibleLocation(anchor, dialog.Size, area);
        }
        PositionDialog();
        // Recompute using the final DPI-scaled size, not only the construction size.
        dialog.Load += (_, _) => PositionDialog();
        dialog.Shown += (_, _) => { PositionDialog(); dialog.BringToFront(); dialog.Activate(); cancel.Focus(); };
        return dialog.ShowDialog();
    }

    internal static Point VisibleLocation(Rectangle anchor, Size size, Rectangle workingArea)
    {
        // Widget placement deliberately allows partially visible windows. A safety
        // dialog must instead keep its complete title, message and buttons visible.
        return new(
            Math.Clamp(anchor.Left + anchor.Width / 2 - size.Width / 2, workingArea.Left, Math.Max(workingArea.Left, workingArea.Right - size.Width)),
            Math.Clamp(anchor.Top + anchor.Height / 2 - size.Height / 2, workingArea.Top, Math.Max(workingArea.Top, workingArea.Bottom - size.Height)));
    }
}
