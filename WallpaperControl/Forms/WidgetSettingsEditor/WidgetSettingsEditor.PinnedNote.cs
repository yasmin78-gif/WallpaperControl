namespace WallpaperControl;
internal sealed partial class WidgetSettingsEditor
{
    private Action? editPinnedMessage;
    private readonly CheckBox pinnedComposerEnabled = new() { AutoSize = true };
    private readonly CheckBox pinnedComposerLocked = new() { AutoSize = true };
    private readonly ComboBox pinnedComposerStyle = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    internal void ConfigurePinnedMessage(Action edit) => editPinnedMessage = edit;
    private void InitializePinnedPage(TabPage page)
    {
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        AddWallpaperInfoControl(layout, new Label { AutoSize = true }, "PinnedTitle");
        LoadPinnedControls(initialWidgetSettings);
        AddWallpaperInfoControl(layout, pinnedComposerEnabled, "PinnedComposerEnabled");
        AddWallpaperInfoControl(layout, pinnedComposerLocked, "SettingsWidgetLocked");
        AddWallpaperInfoControl(layout, new Label { AutoSize = true }, "SettingsSystemStyle");
        layout.Controls.Add(pinnedComposerStyle);
        var edit = new Button { AutoSize = true }; AddWallpaperInfoControl(layout, edit, "PinnedEdit");
        edit.Click += (_,_) => editPinnedMessage?.Invoke(); page.Controls.Add(layout);
        pinnedComposerEnabled.CheckedChanged += (_,_) => NotifyWidgetPreviewChanged();
        pinnedComposerLocked.CheckedChanged += (_,_) => NotifyWidgetPreviewChanged();
        pinnedComposerStyle.SelectedIndexChanged += (_,_) => NotifyWidgetPreviewChanged();
    }
    private void LoadPinnedControls(WidgetSettings value)
    {
        pinnedComposerEnabled.Checked = value.PinnedComposerEnabled;
        pinnedComposerLocked.Checked = value.PinnedComposerLocked;
        RefreshWidgetStyleChoices(pinnedComposerStyle, value.PinnedComposerStyle);
    }
}
