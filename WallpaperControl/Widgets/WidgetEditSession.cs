using System.Text.Json;

namespace WallpaperControl
{
    internal enum WidgetEditDecision { Save, Discard, Cancel }

    /// <summary>One rollback snapshot for all widget pages, including positions changed on the desktop.</summary>
    internal sealed class WidgetEditSession
    {
        private readonly WidgetManager manager;
        private readonly Func<bool, WidgetSettings> read;
        private readonly Action<WidgetSettings> load;
        private WidgetSettings? baseline;
        internal bool Active => baseline != null;
        internal bool IsDirty => baseline != null &&
            (!Equal(baseline, read(false)) || !Equal(baseline, manager.Settings) || manager.LauncherContext?.HasPresentationChanges==true);

        internal WidgetEditSession(WidgetManager manager, Func<bool, WidgetSettings> read, Action<WidgetSettings> load)
        {
            this.manager = manager; this.read = read; this.load = load;
        }
        internal void Begin()
        {
            if (Active) return;
            baseline = manager.Settings;
            load(baseline);
            manager.SetEditing(true);
        }
        internal void Preview(WidgetSettings value)
        {
            if (Active) manager.Preview(value);
        }
        private bool saving;
        internal async Task<bool> SaveAsync()
        {
            if(manager.LauncherContext==null)return Save();
            if(!Active)return true; if(saving)return false; saving=true;
            try
            {
                WidgetSettings value=read(true);
                if(value.Web.Enabled&&!WebWidgetSettings.IsValidUrl(value.Web.Url))return false;
                if(value.EmailWatcher.Enabled&&(!value.EmailWatcher.Account.IsConfigured||value.EmailWatcher.Rules.Any(rule=>!EmailRuleMatcher.IsValid(rule))))return false;
                if(!await manager.CommitPreviewAsync(value))return false;
                manager.SetEditing(true); baseline=manager.Settings; load(baseline); return true;
            }
            finally { saving=false; }
        }
        internal async Task<bool> TryLeaveAsync(Func<WidgetEditDecision> choose)
        {
            if(manager.LauncherContext==null)return TryLeave(choose);
            if(!Active)return true; if(saving)return false;
            if(IsDirty)
            {
                var decision=choose(); if(decision==WidgetEditDecision.Cancel)return false;
                if(decision==WidgetEditDecision.Save) { if(!await SaveAsync())return false; } else Discard();
            }
            manager.SetEditing(false); baseline=null; return true;
        }
        internal bool Save()
        {
            if(manager.LauncherContext!=null)return false;
            if (!Active) return true;
            long revision = SettingsPersistence.FailureRevision;
            WidgetSettings value = read(true);
            if (value.Web.Enabled && !WebWidgetSettings.IsValidUrl(value.Web.Url)) return false;
            if(value.EmailWatcher.Enabled && (!value.EmailWatcher.Account.IsConfigured || value.EmailWatcher.Rules.Any(rule=>!EmailRuleMatcher.IsValid(rule)))) { MessageBox.Show(Localization.Get("EmailInvalidConfiguration",value.ClockLanguageCode),Localization.Get("EmailTitle",value.ClockLanguageCode),MessageBoxButtons.OK,MessageBoxIcon.Warning); return false; }
            manager.CommitPreview(value);
            manager.SetEditing(true);
            if (revision != SettingsPersistence.FailureRevision) return false;
            baseline = manager.Settings;
            load(baseline);
            return true;
        }
        internal void Discard()
        {
            if (baseline == null || saving) return;
            manager.CancelPreview(baseline);
            load(baseline);
            manager.SetEditing(true);
        }
        internal bool TryLeave(Func<WidgetEditDecision> choose)
        {
            if (!Active) return true;
            if (IsDirty)
            {
                switch (choose())
                {
                    case WidgetEditDecision.Cancel: return false;
                    case WidgetEditDecision.Save: if (!Save()) return false; break;
                    case WidgetEditDecision.Discard: Discard(); break;
                }
            }
            manager.SetEditing(false);
            baseline = null;
            return true;
        }
        private static bool Equal(WidgetSettings left, WidgetSettings right)
        {
            var comparable = right.Clone();
            comparable.PinnedNotes = left.PinnedNotes.ToList();
            comparable.Launcher.Entries = left.Launcher.Entries.ToList();
            if(left.LauncherContext!=null) { comparable.Launcher.Location=left.Launcher.Location; if(left.Launcher.Binding?.WidgetId!=right.Launcher.Binding?.WidgetId)comparable.Launcher=left.Launcher.Clone(); }
            comparable.Feed.Sources = left.Feed.Sources.ToList(); comparable.Feed.Selected = left.Feed.Selected; comparable.Feed.Display = left.Feed.Display; comparable.Feed.Period = left.Feed.Period;
            return JsonSerializer.Serialize(left) == JsonSerializer.Serialize(comparable);
        }
    }
}
