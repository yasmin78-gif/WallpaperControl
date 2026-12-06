namespace WallpaperControl;
internal sealed partial class LauncherWidgetForm
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Func<LauncherDocument,Guid,LauncherConversionChoice?>? ConversionTargetForChecks {get;set;}
    private void AddFolderConversion(FolderLauncherItem folder)
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||!binding.Context.AllowsWidgetStructureChanges)return;
        var item=menu.Items.Add(Localization.Get("LauncherConvertFolderToWidget",language),null,async(_,_)=>await ConvertFolderAsync(folder));
        item.Enabled=!binding.Context.MultiRunner.OwnerBusy(binding.WidgetId);item.ToolTipText=item.Enabled?"":Localization.Get("LauncherConversionRunning",language);
    }
    private void AddWidgetConversion()
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||!binding.Context.AllowsWidgetStructureChanges)return;
        bool target=binding.Context.Widgets.Any(w=>w.Id!=binding.WidgetId&&LauncherAggregateContext.CanPresentWidget(w));bool running=binding.Context.MultiRunner.OwnerBusy(binding.WidgetId);
        var item=menu.Items.Add(Localization.Get("LauncherConvertWidgetToFolder",language),null,async(_,_)=>await ConvertWidgetAsync());
        item.Enabled=target&&!running;item.ToolTipText=Localization.Get(running?"LauncherConversionRunning":"LauncherConversionNoTarget",language);item.AccessibleDescription=item.Enabled?item.Text:item.ToolTipText;
    }
    private async Task ConvertFolderAsync(FolderLauncherItem folder)
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||FamilyRoot.structuralPending)return;var family=FamilyRoot;family.structuralPending=true;
        try{var result=await binding.Context.FolderToWidgetAsync(binding.WidgetId,binding.Version,folder,Guid.NewGuid(),Screen.FromControl(this).WorkingArea,DeviceDpi);CompleteTreeOperation(binding,result);}
        catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{family.structuralPending=false;}
    }
    private async Task ConvertWidgetAsync()
    {
        var binding=ScopedBinding;if(binding?.Editable!=true||FamilyRoot.structuralPending)return;var family=FamilyRoot;family.structuralPending=true;
        try
        {
            var state=binding.Context.State;var document=state.GetDocument();var source=document?.Widgets.FirstOrDefault(w=>w.Id==binding.WidgetId);if(document==null||source==null)return;
            LauncherConversionChoice? choice;
            if(binding.Context.Mode==LauncherOperatingMode.IsolatedV2&&ConversionTargetForChecks!=null)choice=ConversionTargetForChecks(document,source.Id);
            else {using var dialog=new LauncherConversionForm(binding.Context,document,source.Id,language,settings.Style,dark);choice=LauncherDialogs.Show(dialog,this,binding)==DialogResult.OK?dialog.Result:null;}
            if(choice==null)return;
            var result=await binding.Context.WidgetToFolderAsync(source.Id,state.Version,LauncherAggregateContext.WidgetFingerprint(source),choice.WidgetId,choice.ContainerId,Guid.NewGuid(),choice.Name);CompleteTreeOperation(binding,result);
        }
        catch(OperationCanceledException){}catch(ObjectDisposedException){}finally{family.structuralPending=false;}
    }
}
