namespace WallpaperControl;

internal sealed record LauncherConversionChoice(Guid WidgetId,Guid ContainerId,string Name);
internal sealed class LauncherConversionForm:Form
{
    private sealed record Target(Guid Id,string Text){public override string ToString()=>Text;}
    private readonly ComboBox widgets=new(){DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Fill};
    private readonly TreeView folders=new(){Dock=DockStyle.Fill,HideSelection=false,PathSeparator=" / "};
    private readonly TextBox name=new(){Dock=DockStyle.Fill};
    private readonly Label preview=new(){AutoSize=true,UseMnemonic=false};
    private readonly Button save=new(){AutoSize=true};
    private readonly LauncherAggregateContext context;
    private readonly LauncherDocument snapshot;
    private readonly LauncherWidgetSettings source;
    private readonly string language;
    private readonly IDisposable resources;
    private IDisposable? targetScope;
    internal LauncherConversionChoice? Result {get;private set;}
    internal LauncherConversionForm(LauncherAggregateContext context,LauncherDocument snapshot,Guid sourceId,string language,SystemWidgetStyle style,bool dark)
    {
        this.context=context;this.snapshot=snapshot;source=snapshot.Widgets.Single(w=>w.Id==sourceId);this.language=language;resources=context.HoldConversionSnapshot(snapshot);
        string L(string key)=>Localization.Get(key,language);
        Text=L("LauncherConvertWidgetToFolder");ClientSize=new(700,580);MinimumSize=new(600,520);AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new(96,96);ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;MaximizeBox=MinimizeBox=false;
        var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new(16,6,0,0)};save.Text=L("LauncherConversionConfirm");var cancel=new Button{Text=L("LauncherCancel"),AutoSize=true,DialogResult=DialogResult.Cancel};footer.Controls.AddRange([save,cancel]);Controls.Add(footer);AcceptButton=save;CancelButton=cancel;
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new(18),ColumnCount=1,RowCount=7};layout.ColumnStyles.Add(new(SizeType.Percent,100));for(int i=0;i<7;i++)layout.RowStyles.Add(new(i==5?SizeType.Percent:SizeType.AutoSize,i==5?100:0));Controls.Add(layout);layout.BringToFront();
        layout.Controls.Add(new Label{Text=L("LauncherConversionTargetWidget"),AutoSize=true},0,0);layout.Controls.Add(widgets,0,1);layout.Controls.Add(new Label{Text=L("LauncherConversionName"),AutoSize=true},0,2);name.Text=source.Name;layout.Controls.Add(name,0,3);layout.Controls.Add(new Label{Text=L("LauncherConversionDestination"),AutoSize=true},0,4);layout.Controls.Add(folders,0,5);preview.Margin=new(3,10,3,3);layout.Controls.Add(preview,0,6);
        var targets=snapshot.Widgets.Where(w=>w.Id!=sourceId&&LauncherAggregateContext.CanPresentWidget(w)).ToArray();
        for(int i=0;i<targets.Length;i++){var w=targets[i];string text=w.Name+(targets.Count(t=>t.Name==w.Name)>1?" ("+(i+1)+")":"")+(!w.Enabled?" ("+L("LauncherInstanceInactive")+")":"");widgets.Items.Add(new Target(w.Id,text));}
        widgets.SelectedIndexChanged+=(_,_)=>SelectWidget();folders.AfterSelect+=(_,_)=>RefreshPreview();name.TextChanged+=(_,_)=>RefreshPreview();Resize+=(_,_)=>{preview.MaximumSize=new(Math.Max(200,ClientSize.Width-48),0);RefreshPreview();};
        save.Click+=(_,_)=>{if(widgets.SelectedItem is Target target&&folders.SelectedNode?.Tag is Guid container&&LauncherAppearance.ValidTitle(name.Text)){Result=new(target.Id,container,name.Text.Trim());DialogResult=DialogResult.OK;}};
        NotesDialogStyle.Apply(this,style,dark);folders.BorderStyle=BorderStyle.FixedSingle;preview.MaximumSize=new(ClientSize.Width-48,0);if(widgets.Items.Count>0)widgets.SelectedIndex=0;else RefreshPreview();
    }
    private void SelectWidget()
    {
        targetScope?.Dispose();targetScope=null;folders.Nodes.Clear();
        if(widgets.SelectedItem is not Target target)return;
        targetScope=LauncherDialogs.Begin(null,context.ProjectWidget(target.Id).Binding);
        var widget=snapshot.Widgets.Single(w=>w.Id==target.Id);var root=new TreeNode(Localization.Get("LauncherConversionRoot",language)){Tag=widget.Id};folders.Nodes.Add(root);
        void Add(TreeNode parent,LauncherContainer container){foreach(var folder in container.Items.OfType<FolderLauncherItem>()){var node=new TreeNode(folder.Name){Tag=folder.Id};parent.Nodes.Add(node);Add(node,folder.Content);}}
        Add(root,widget.Root);root.Expand();folders.SelectedNode=root;RefreshPreview();
    }
    private void RefreshPreview()
    {
        save.Enabled=widgets.SelectedItem is Target&&folders.SelectedNode?.Tag is Guid&&LauncherAppearance.ValidTitle(name.Text);
        preview.Text=widgets.SelectedItem is Target target&&folders.SelectedNode is {} node
            ?string.Format(Localization.Get("LauncherConversionPreview",language),source.Name,source.Root.Items.Count,snapshot.Widgets.Single(w=>w.Id==target.Id).Name,node.FullPath,name.Text)
            :Localization.Get("LauncherConversionNoTarget",language);
    }
    protected override void Dispose(bool disposing){if(disposing){targetScope?.Dispose();targetScope=null;resources.Dispose();}base.Dispose(disposing);}
}
