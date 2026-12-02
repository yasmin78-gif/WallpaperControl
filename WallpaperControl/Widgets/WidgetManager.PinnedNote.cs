namespace WallpaperControl;

internal sealed partial class WidgetManager
{
    private readonly Dictionary<Guid,PinnedNoteWidgetForm> pinnedWidgets = new();
    private bool pinnedEditorOpen;
    internal Func<int> PinnedCapacity { get; set; } = () => PinnedNotePlacement.Capacity;
    private void ApplyPinnedWidget(bool restoreLocations = false)
    {
        ApplyPinnedComposer(restoreLocations);
        var ids=settings.PinnedNotes.Select(note=>note.Id).ToHashSet();
        foreach(var id in pinnedWidgets.Keys.Where(id=>!ids.Contains(id)).ToArray())
        { pinnedWidgets[id].Close(); pinnedWidgets[id].Dispose(); pinnedWidgets.Remove(id); }
        foreach(var note in settings.PinnedNotes)
        {
            if(!pinnedWidgets.TryGetValue(note.Id,out var widget)||widget.IsDisposed)
            {
                widget=new(note.Message,settings.ClockLanguageCode,note.Location,
                    point=>UpdatePinnedNoteLocation(note.Id,point),()=>RemovePinnedNote(note.Id),
                    ()=> { if(pinnedWidgets.TryGetValue(note.Id,out var owner)) EditPinnedMessage(owner,note.Id); },note.PinColor);
                pinnedWidgets[note.Id]=widget; RegisterDesktopWidget(widget);
                ShowWallpaperWidget(widget,note.Location);
            }
            else
            {
                widget.Apply(note.Message,settings.ClockLanguageCode,note.PinColor);
                if(restoreLocations)widget.RestoreLocation(note.Location);
                ShowWallpaperWidget(widget,widget.Location);
            }
        }
    }
    private bool SavePinnedNotes(List<PinnedNoteEntry> notes)
    {
        if(!settings.SavePinnedNotes(notes,registryPath))return false;
        pinnedComposer?.Apply(settings);
        return true;
    }
    internal bool UpdatePinnedNoteLocation(Guid id,Point point) => SavePinnedNotes(settings.PinnedNotes
        .Select(note=>note.Id==id?note with { X=point.X,Y=point.Y }:note).ToList());
    internal bool RemovePinnedNote(Guid id) => SavePinnedNotes(settings.PinnedNotes.Where(note=>note.Id!=id).ToList());
    // Used by single-note callers while preserving other messages.
    internal bool SavePinnedMessage(string message) => string.IsNullOrWhiteSpace(message)
        ? settings.PinnedNotes.Count==0 || RemovePinnedNote(settings.PinnedNotes[0].Id)
        : SavePinnedMessage(settings.PinnedNotes.FirstOrDefault()?.Id,message);
    internal bool SavePinnedMessage(Guid? id,string message)
    {
        if(!PinnedNoteRenderer.Fits(message))return false;
        var notes=settings.PinnedNotes.ToList();
        if(id is Guid existing)
        {
            int index=notes.FindIndex(note=>note.Id==existing);
            if(index<0)return false;
            notes[index]=notes[index] with { Message=message.Trim() };
        }
        else
        {
            if(notes.Count>=PinnedCapacity())return false;
            Point location=PinnedNotePlacement.FindLocation(notes,PinnedNotePlacement.Displays(),settings.PinnedComposerLocation);
            notes.Add(new(Guid.NewGuid(),message.Trim(),location.X,location.Y) { PinColor=PinnedPinColors.Choose() });
        }
        return SavePinnedNotes(notes);
    }
    internal void EditPinnedMessage(IWin32Window owner,Guid? id=null)
    {
        if(pinnedEditorOpen)return;
        string? message=id is Guid existing?settings.PinnedNotes.FirstOrDefault(note=>note.Id==existing)?.Message:"";
        if(message==null)return;
        if(id==null&&settings.PinnedNotes.Count>=PinnedCapacity())
        {
            MessageBox.Show(owner,string.Format(Localization.Get("PinnedLimit",settings.ClockLanguageCode),PinnedCapacity()),
                Localization.Get("PinnedTitle",settings.ClockLanguageCode),MessageBoxButtons.OK,MessageBoxIcon.Information);
            return;
        }
        pinnedEditorOpen=true;
        try
        {
            using var editor=new PinnedNoteEditorForm(message,settings.ClockLanguageCode,
                text=>SavePinnedMessage(id,text),()=>id!=null||settings.PinnedNotes.Count<PinnedCapacity(),settings.PinnedComposerStyle);
            editor.ShowDialog(owner); ApplyPinnedWidget();
        }
        finally { pinnedEditorOpen=false; }
    }
    private PinnedNoteComposerWidgetForm? pinnedComposer;
    private void ApplyPinnedComposer(bool restoreLocations)
    {
        if(!settings.PinnedComposerEnabled) { DisposePinnedComposer(); return; }
        if(pinnedComposer==null||pinnedComposer.IsDisposed)
        {
            pinnedComposer=new(settings,()=> { if(pinnedComposer!=null)EditPinnedMessage(pinnedComposer); },
                point=> { settings.PinnedComposerLocation=point; if(!previewMode)settings.Save(registryPath); },()=>PinnedCapacity());
            RegisterDesktopWidget(pinnedComposer); ShowWallpaperWidget(pinnedComposer,settings.PinnedComposerLocation);
        }
        else
        {
            pinnedComposer.Apply(settings);
            if(restoreLocations)pinnedComposer.RestoreLocation(settings.PinnedComposerLocation);
            ShowWallpaperWidget(pinnedComposer,pinnedComposer.Location);
        }
    }
    private void DisposePinnedComposer() { pinnedComposer?.Close(); pinnedComposer?.Dispose(); pinnedComposer=null; }
    private void DisposePinnedWidget()
    {
        foreach(var widget in pinnedWidgets.Values) { widget.Close(); widget.Dispose(); }
        pinnedWidgets.Clear();
    }
}
