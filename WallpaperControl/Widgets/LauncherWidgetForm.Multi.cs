namespace WallpaperControl;
internal sealed partial class LauncherWidgetForm
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<MultiLauncherItem?,MultiLauncherItem?>? MultiEditorForChecks {get;set;}
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<MultiLauncherItem,bool>? MultiRemovalForChecks {get;set;}
    private async Task EditMultiAsync(MultiLauncherItem? original)
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;entryActionPending=true;
        try{var result=await LauncherMultiUi.EditAsync(binding,original,language,settings.Style,dark,this,MultiEditorForChecks);if(result!=null)CompleteTreeOperation(binding,result);}
        catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{entryActionPending=false;}
    }
    private async Task RemoveMultiAsync(MultiLauncherItem multi)
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||entryActionPending)return;entryActionPending=true;
        try{var result=await LauncherMultiUi.RemoveAsync(binding,multi,language,this,MultiRemovalForChecks);if(result!=null)CompleteTreeOperation(binding,result);}
        catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{entryActionPending=false;}
    }
    private LauncherMultiProgress? lastAnnouncedMulti;
    private void MultiChanged(Guid id)
    {
        if(disposed||!IsHandleCreated||settings.Binding is not {} binding||binding.Context.MultiRunner.Status(id)?.WidgetId!=binding.WidgetId)return;
        try{BeginInvoke((Action)(()=>{if(disposed)return;Render();SyncMini();var progress=settings.Binding!.Context.MultiRunner.Status(id);if(progress is {Running:false}&&!ReferenceEquals(progress,lastAnnouncedMulti)&&progress.Results.Any(r=>r.Outcome is LauncherJobOutcome.Failed or LauncherJobOutcome.Skipped)){lastAnnouncedMulti=progress;tooltip.Show(LauncherMultiUi.Summary(progress,language),this,12,12,6000);}}));}catch(InvalidOperationException){}
    }
    private string? MultiTooltip(LauncherEntry? entry)
    {
        if(entry?.Multi==null||settings.Binding==null)return entry?.Name;
        var progress=settings.Binding.Context.MultiRunner.Status(entry.Id);
        return progress==null?entry.Name:entry.Name+Environment.NewLine+LauncherMultiUi.Summary(progress,language);
    }
    private Bitmap? CachedIcon(LauncherEntry entry)=>IconKey(entry) is {} key&&icons.TryGetValue(key,out var icon)?icon:null;
    private void ShowMultiSummary(Guid id)
    {
        var binding=ScopedBinding;var progress=binding?.Context.MultiRunner.Status(id);if(progress==null)return;
        using var form=LauncherMultiUi.SummaryForm(progress,language,settings.Style,dark);LauncherDialogs.Show(form,this,binding);
    }
}
