namespace WallpaperControl;

internal sealed partial class WidgetSettingsEditor
{
    private List<PowerWidgetSettings> powerDraft = [];
    private Guid selectedPowerId;
    private bool powerLoading;
    private readonly ComboBox powerInstances = new() { Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox powerAction = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox powerStyle = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox powerTitle = new() { Width = 300, MaxLength = 120 };
    private readonly CheckBox powerEnabled = new(), powerLocked = new(), powerShowTitle = new(), powerConfirm = new();
    private readonly NumericUpDown powerIconSize = new() { Minimum = 16, Maximum = 96, Width = 120 };
    private readonly NumericUpDown powerButtonSize = new() { Minimum = 40, Maximum = 160, Width = 120 };
    private readonly NumericUpDown powerOpacity = new() { Minimum = 0, Maximum = 100, Width = 120 };
    private readonly PictureBox powerPreview = new() { Size = new(360, 112), SizeMode = PictureBoxSizeMode.CenterImage };
    private readonly Label powerEmpty = new() { AutoSize = true, MaximumSize = new(540, 0) };
    private readonly Label powerPreviewHint = new() { AutoSize = true, MaximumSize = new(540, 0) };
    private readonly Button powerDuplicate = new() { AutoSize = true }, powerDelete = new() { AutoSize = true };
    private readonly Label powerAvailability = new() { AutoSize = true, MaximumSize = new(540, 0) };
    private readonly FlowLayoutPanel powerOptions = new() { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    internal Func<PowerAction, string?> PowerAvailabilitySource = new WindowsPowerActionService().UnavailableReason;
    internal Func<PowerWidgetSettings, bool>? ConfirmPowerRemovalForChecks;
    private sealed record PowerChoice(Guid Id, string Name) { public override string ToString() => Name; }

    private void InitializePowerPage(TabPage page)
    {
        FlowLayoutPanel layout = new() { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Location = new(18, 18), Padding = new(0, 0, 24, 24) };
        page.Controls.Add(layout);
        AddWallpaperInfoControl(layout, new Label { Font = CreateOwnedFont("Segoe UI", 12, FontStyle.Bold) }, "PowerTitle");
        layout.Controls.Add(powerInstances);
        FlowLayoutPanel commands = new() { AutoSize = true, WrapContents = false };
        layout.Controls.Add(commands);
        foreach (var (key, command) in new[] { ("PowerAdd", "add"), ("PowerDuplicate", "duplicate"), ("PowerDelete", "delete") })
        {
            Button button = command switch { "duplicate" => powerDuplicate, "delete" => powerDelete, _ => new() { AutoSize = true } };
            AddWallpaperInfoControl(commands, button, key);
            button.Click += (_, _) => PowerCommand(selectedPowerId, command);
        }
        AddWallpaperInfoControl(layout, powerEmpty, "PowerEmpty");
        layout.Controls.Add(powerPreview);
        AddWallpaperInfoControl(layout, powerPreviewHint, "PowerPreviewSafe");
        layout.Controls.Add(powerOptions);
        AddWallpaperInfoControl(powerOptions, powerEnabled, "PowerEnabled");
        AddWallpaperInfoControl(powerOptions, powerLocked, "SettingsWidgetLocked");
        AddWallpaperInfoControl(powerOptions, new Label(), "PowerActionLabel"); powerOptions.Controls.Add(powerAction);
        powerOptions.Controls.Add(powerAvailability);
        AddWallpaperInfoControl(powerOptions, new Label(), "PowerTitleLabel"); powerOptions.Controls.Add(powerTitle);
        AddWallpaperInfoControl(powerOptions, powerShowTitle, "PowerShowTitle");
        AddWallpaperInfoControl(powerOptions, powerConfirm, "PowerConfirmation");
        AddWallpaperInfoControl(powerOptions, new Label(), "SettingsSystemStyle"); powerOptions.Controls.Add(powerStyle);
        foreach (var (key, control) in new[] { ("PowerIconSize", powerIconSize), ("PowerButtonSize", powerButtonSize), ("VisitorOpacity", powerOpacity) })
        { AddWallpaperInfoControl(powerOptions, new Label(), key); powerOptions.Controls.Add(control); }
        foreach (var (key, background) in new[] { ("VisitorBackground", true), ("PowerIconColor", false) })
        {
            Button button = new() { AutoSize = true }; AddWallpaperInfoControl(powerOptions, button, key);
            button.Click += (_, _) =>
            {
                StorePowerControls(); var selected = powerDraft.FirstOrDefault(w => w.Id == selectedPowerId); if (selected == null) return;
                using ColorDialog dialog = new() { FullOpen = true, Color = Color.FromArgb((background ? selected.BackgroundArgb : selected.IconArgb) ?? (background ? NextWidgetRenderer.GetButtonColors(selected.Style, false).fill.ToArgb() : Color.FromArgb(255, 112, 115).ToArgb())) };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (background) selected.BackgroundArgb = dialog.Color.ToArgb(); else selected.IconArgb = dialog.Color.ToArgb();
                UpdatePowerPreview(); NotifyWidgetPreviewChanged();
            };
        }
        Button reset = new() { AutoSize = true }; AddWallpaperInfoControl(powerOptions, reset, "VisitorResetColors");
        reset.Click += (_, _) => { var selected = powerDraft.FirstOrDefault(w => w.Id == selectedPowerId); if (selected == null) return; selected.IconArgb = selected.BackgroundArgb = null; UpdatePowerPreview(); NotifyWidgetPreviewChanged(); };
        powerInstances.SelectedIndexChanged += (_, _) =>
        {
            if (powerLoading) return;
            StorePowerControls(); selectedPowerId = (powerInstances.SelectedItem as PowerChoice)?.Id ?? Guid.Empty;
            LoadSelectedPower();
        };
        foreach (var check in new[] { powerEnabled, powerLocked, powerShowTitle, powerConfirm }) check.CheckedChanged += (_, _) => PowerChanged();
        powerAction.SelectedIndexChanged += (_, _) => PowerChanged(); powerStyle.SelectedIndexChanged += (_, _) => PowerChanged();
        powerTitle.TextChanged += (_, _) => PowerChanged();
        foreach (var numeric in new[] { powerIconSize, powerButtonSize, powerOpacity }) numeric.ValueChanged += (_, _) => PowerChanged();
        foreach (Control control in powerOptions.Controls)
            control.Margin = control is Label ? new Padding(3, 5, 3, 2) : new Padding(3, 3, 3, 6);
        LoadPowerControls(initialWidgetSettings);
    }
    internal void PowerCommand(Guid id, string command)
    {
        StorePowerControls();
        if (id != Guid.Empty && powerDraft.Any(w => w.Id == id)) selectedPowerId = id;
        var selected = powerDraft.FirstOrDefault(w => w.Id == selectedPowerId);
        if (command == "add")
        {
            var value = new PowerWidgetSettings(); powerDraft.Add(value); selectedPowerId = value.Id;
        }
        else if (command == "duplicate" && selected != null)
        { var value = selected.Duplicate(); powerDraft.Add(value); selectedPowerId = value.Id; }
        else if (command == "toggle" && selected != null) selected.Enabled = !selected.Enabled;
        else if (command == "delete" && selected != null)
        {
            if (!(ConfirmPowerRemovalForChecks?.Invoke(selected) ?? (MessageBox.Show(this, string.Format(Localization.Get("PowerDeleteConfirm", previewLanguageCode), selected.Caption(previewLanguageCode)), Localization.Get("PowerTitle", previewLanguageCode), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes))) return;
            powerDraft.Remove(selected); selectedPowerId = powerDraft.FirstOrDefault()?.Id ?? Guid.Empty;
        }
        RefreshPowerChoices(); LoadSelectedPower(); NotifyWidgetPreviewChanged();
    }
    private void PowerChanged()
    {
        if (powerLoading || loadingControls) return;
        StorePowerControls(); UpdatePowerPreview(); NotifyWidgetPreviewChanged();
        // Keep the instance selector up to date without rebuilding the title input.
        RefreshPowerChoices();
    }
    private void StorePowerControls()
    {
        if (powerLoading) return;
        var value = powerDraft.FirstOrDefault(w => w.Id == selectedPowerId); if (value == null) return;
        value.Enabled = powerEnabled.Checked; value.Locked = powerLocked.Checked; value.ShowTitle = powerShowTitle.Checked; value.Confirm = powerConfirm.Checked;
        value.Title = powerTitle.Text; value.Action = (PowerAction)Math.Max(0, powerAction.SelectedIndex);
        value.Style = (SystemWidgetStyle)Math.Max(0, powerStyle.SelectedIndex);
        value.IconSize = (int)powerIconSize.Value; value.ButtonSize = (int)powerButtonSize.Value; value.OpacityPercent = (int)powerOpacity.Value;
    }
    private void LoadPowerControls(WidgetSettings value)
    {
        powerDraft = value.PowerWidgets.Select(w => w.Clone()).ToList();
        if (!powerDraft.Any(w => w.Id == selectedPowerId)) selectedPowerId = powerDraft.FirstOrDefault()?.Id ?? Guid.Empty;
        RefreshPowerChoices(); LoadSelectedPower();
    }
    private void RefreshPowerChoices()
    {
        powerLoading = true;
        try
        {
            powerInstances.Items.Clear();
            foreach (var value in powerDraft) powerInstances.Items.Add(new PowerChoice(value.Id, value.Caption(previewLanguageCode) + (value.Enabled ? "" : " · " + Localization.Get("PowerDisabled", previewLanguageCode))));
            powerInstances.SelectedIndex = powerDraft.FindIndex(w => w.Id == selectedPowerId);
        }
        finally { powerLoading = false; }
    }
    private void LoadSelectedPower()
    {
        powerLoading = true;
        try
        {
            var value = powerDraft.FirstOrDefault(w => w.Id == selectedPowerId);
            powerOptions.Enabled = value != null;
            value ??= new();
            powerEnabled.Checked = value.Enabled; powerLocked.Checked = value.Locked; powerConfirm.Checked = value.Confirm; powerShowTitle.Checked = value.ShowTitle;
            powerTitle.Text = value.Title;
            powerAction.Items.Clear(); foreach (var action in Enum.GetValues<PowerAction>()) powerAction.Items.Add(Localization.Get("Power" + action, previewLanguageCode));
            powerAction.SelectedIndex = (int)value.Action; RefreshWidgetStyleChoices(powerStyle, value.Style);
            powerIconSize.Value = value.IconSize; powerButtonSize.Value = value.ButtonSize; powerOpacity.Value = value.OpacityPercent;
        }
        finally { powerLoading = false; }
        UpdatePowerPreview();
    }
    private List<PowerWidgetSettings> ReadPowerControls()
    { StorePowerControls(); return powerDraft.Select(w => w.Clone()).ToList(); }
    private void UpdatePowerPreview()
    {
        var value = powerDraft.FirstOrDefault(w => w.Id == selectedPowerId);
        bool selected = value != null;
        powerEmpty.Visible = !selected;
        powerOptions.Visible = powerPreview.Visible = powerPreviewHint.Visible = selected;
        powerDuplicate.Enabled = powerDelete.Enabled = selected;
        powerDuplicate.Visible = powerDelete.Visible = selected;
        powerInstances.Enabled = powerDraft.Count != 0;
        powerInstances.Visible = powerDraft.Count != 0;
        var previous = powerPreview.Image;
        powerPreview.Image = value == null ? null : PowerWidgetRenderer.Draw(value, previewLanguageCode, DeviceDpi, false, false, out _);
        if (powerPreview.Image is { } image) powerPreview.Height = image.Height + 16 * DeviceDpi / 96;
        previous?.Dispose();
        string? reason = value == null ? null : PowerAvailabilitySource(value.Action);
        powerAvailability.Text = value == null ? "" : reason == null ? Localization.Get("PowerAvailable", previewLanguageCode) : Localization.Get(reason, previewLanguageCode);
        powerPreview.BackColor = AppTheme.WindowBackground(darkMode);
    }
    private void RefreshPowerPresentation()
    { StorePowerControls(); RefreshPowerChoices(); LoadSelectedPower(); }
    private void DisposePowerControls()
    { powerPreview.Image?.Dispose(); powerPreview.Image = null; }
}
