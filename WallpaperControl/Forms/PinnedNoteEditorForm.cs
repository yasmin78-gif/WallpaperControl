namespace WallpaperControl;
internal sealed class PinnedNoteEditorForm : Form
{
    internal readonly TextBox MessageBox = new() { Multiline = true, AcceptsReturn = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, MaxLength = 4000 };
    internal readonly Button PinButton = new() { AutoSize = true, MinimumSize = new Size(105,32) };
    private readonly Label error = new() { Dock = DockStyle.Fill, AutoSize = true, ForeColor = Color.Firebrick };
    internal PinnedNoteEditorForm(string message, string language, Func<string, bool> save, Func<bool>? canSave = null, SystemWidgetStyle style = SystemWidgetStyle.Minimal, bool? darkMode = null)
    {
        Text = Localization.Get("PinnedEdit", language); AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96,96); ClientSize = new Size(440,300); MinimumSize = Size;
        StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false; MinimizeBox = MaximizeBox = false;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), RowCount = 4, ColumnCount = 1 };
        layout.RowStyles.Add(new(SizeType.AutoSize)); layout.RowStyles.Add(new(SizeType.Percent,100)); layout.RowStyles.Add(new(SizeType.AutoSize)); layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = Localization.Get("PinnedHint", language), AutoSize = true, MaximumSize = new Size(400,0) },0,0);
        layout.Controls.Add(MessageBox,0,1); layout.Controls.Add(error,0,2);
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var cancel = new Button { Text = Localization.Get("PinnedCancel",language), AutoSize = true, MinimumSize = new Size(105,32), DialogResult = DialogResult.Cancel };
        PinButton.Text = Localization.Get("PinnedSave",language); actions.Controls.Add(cancel); actions.Controls.Add(PinButton); layout.Controls.Add(actions,0,3);
        Controls.Add(layout); CancelButton = cancel;
        bool dark = darkMode ?? NotesDialogStyle.ResolveDarkMode();
        NotesDialogStyle.Apply(this, style, dark);
        error.ForeColor = dark ? Color.FromArgb(245,160,145) : Color.Firebrick;
        void ValidateMessage() { bool fits = PinnedNoteRenderer.Fits(MessageBox.Text); PinButton.Enabled = fits; error.Text = fits || string.IsNullOrWhiteSpace(MessageBox.Text) ? "" : Localization.Get("PinnedTooLong", language); }
        MessageBox.TextChanged += (_,_) => ValidateMessage();
        MessageBox.Text = message; ValidateMessage();
        PinButton.Click += (_,_) => { if (PinButton.Enabled && canSave?.Invoke()==false) { error.Text=Localization.Get("PinnedLimitChanged",language); return; } if (PinButton.Enabled && save(MessageBox.Text.Trim())) { DialogResult = DialogResult.OK; Close(); } };
        MessageBox.KeyDown += (_,e) => { if(e.KeyCode == Keys.Enter && !e.Shift) { e.SuppressKeyPress = true; if (!e.Control && !e.Alt) PinButton.PerformClick(); } };
    }
}
