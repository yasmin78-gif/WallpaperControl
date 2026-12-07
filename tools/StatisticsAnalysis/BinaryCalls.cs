// Metadata-only inspection: never loads or executes the application assembly.
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.Json;
var ops=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(o=>unchecked((ushort)o.Value));
foreach(var file in args) {
 using var stream=File.OpenRead(file);using var pe=new PEReader(stream);var md=pe.GetMetadataReader();var rows=new List<object>();
 foreach(var th in md.TypeDefinitions) {
  var t=md.GetTypeDefinition(th);var type=md.GetString(t.Name);
  if(type!="MainForm")continue;
  foreach(var mh in t.GetMethods()) {
   var m=md.GetMethodDefinition(mh);var name=md.GetString(m.Name);
   if(!new[]{".ctor","InitializeMainNavigation","InitializeVisitorUi","UpdateVisitorUi","CheckSlideshowStatus","UpdateCurrentWallpaperDisplay"}.Contains(name)||m.RelativeVirtualAddress==0)continue;
   var il=pe.GetMethodBody(m.RelativeVirtualAddress).GetILBytes()!;var calls=new List<string>();
   for(int i=0;i<il.Length;) {
    ushort code=il[i++];if(code==0xfe)code=(ushort)(0xfe00|il[i++]);var op=ops[code];int n=op.OperandType switch {OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),_=>4};
    if(op.OperandType==OperandType.InlineMethod) {
     var h=MetadataTokens.EntityHandle(BitConverter.ToInt32(il,i));string called=h.Kind switch {HandleKind.MethodDefinition=>md.GetString(md.GetMethodDefinition((MethodDefinitionHandle)h).Name),HandleKind.MemberReference=>md.GetString(md.GetMemberReference((MemberReferenceHandle)h).Name),_=>h.Kind.ToString()};
     if(new[]{"InitializeMainNavigation","InitializeVisitorUi","UpdateVisitorUi","CheckSlideshowStatus","UpdateCurrentWallpaperDisplay","Load","Save","RecordView"}.Contains(called))calls.Add(called);
    }i+=n;
   }if(calls.Count>0)rows.Add(new{method=name,calls});
  }
 }Console.WriteLine(JsonSerializer.Serialize(new{file,sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))),methods=rows}));
}
