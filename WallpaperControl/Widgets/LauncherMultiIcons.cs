using System.Drawing.Drawing2D;
namespace WallpaperControl;
internal static class LauncherMultiIcons
{
    internal static void Draw(Graphics g,MultiLauncherItem multi,RectangleF area,Func<LauncherEntry,Bitmap?> icon)
    {
        if(multi.CustomIcon is {} own&&icon(new(multi.Id,multi.Name,"",CustomIcon:own)) is {} custom){g.DrawImage(custom,area);return;}
        using var fill=new SolidBrush(Color.FromArgb(235,31,143,158));using var rim=new Pen(Color.FromArgb(95,220,230),1);
        using var path=WidgetDrawing.RoundedRectangle(area,4);g.FillPath(fill,path);g.DrawPath(rim,path);
        for(int i=0;i<Math.Min(4,multi.Jobs.Count);i++)
        {
            var job=multi.Jobs[i];var target=job.LaunchTarget;var entry=new LauncherEntry(job.Id,job.Name??"",target.Target,CustomIcon:target.CustomIcon,Favicon:target.Favicon,FaviconFor:target.FaviconFor);
            var box=new RectangleF(area.X+area.Width*(.08f+(i%2)*.44f),area.Y+area.Height*(.08f+(i/2)*.44f),area.Width*.36f,area.Height*.36f);
            if(icon(entry) is {} image)g.DrawImage(image,box);else {using var brush=new SolidBrush(Color.AliceBlue);g.FillEllipse(brush,box);}
        }
        using var badge=new SolidBrush(Color.FromArgb(255,17,60,78));g.FillRectangle(badge,area.Right-area.Width*.45f,area.Bottom-area.Height*.4f,area.Width*.45f,area.Height*.4f);
        using var font=new Font("Segoe UI Symbol",Math.Max(7,area.Width*.28f),FontStyle.Bold,GraphicsUnit.Pixel);g.DrawString("»",font,Brushes.White,area.Right-area.Width*.4f,area.Bottom-area.Height*.47f);
    }
    internal static Bitmap Bitmap(MultiLauncherItem multi,int size)
    {
        var images=new Dictionary<string,Bitmap>();var result=new Bitmap(size,size);
        try{using var g=Graphics.FromImage(result);g.SmoothingMode=SmoothingMode.AntiAlias;Draw(g,multi,new(1,1,size-2,size-2),entry=>{string key=entry.CustomIcon??entry.WebsiteIcon??entry.Target;if(images.TryGetValue(key,out var found))return found;Bitmap? image=null;try{image=entry.CustomIcon!=null||LauncherTargets.IsWebsite(entry.Target)?LauncherWebsiteIcons.Read(entry.CustomIcon??entry.WebsiteIcon):LauncherIcons.Load(entry,size);}catch{}if(image!=null)images[key]=image;return image;});return result;}finally{foreach(var image in images.Values)image.Dispose();}
    }
}
