using System.IO.Compression;
using System.Reflection;

namespace TheColdWorld.LittleGame.Core.Modding;

public sealed class ModContainer
{
    public ModContainer(FileInfo file)
    {
        using FileStream fp = new(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
        using ZipArchive zip = new(fp, ZipArchiveMode.Read);
        asmData = ILModder.Modify(GetMemoryStream(zip.GetEntry("mod.dll") ?? throw new FileNotFoundException("File mod.dll is not found")));
        Metadata = new(GetFileAllBytes(zip.GetEntry("metadata.json") ?? throw new FileNotFoundException("File metadata.json is not found")));
        ModFile = file;

    }
    public ModMetadata Metadata { get; }
    public FileInfo ModFile { get; }
    private readonly byte[] asmData;
    internal byte[] I_asmdata => asmData;
    private Assembly? asm=null;
    public Assembly Assembly
    {
        get
        {
            if(asm is null)
            {
                asm = System.Reflection.Assembly.Load(asmData);
                return asm;
            }
            return asm;
        }
    }
    internal static byte[] GetFileAllBytes(ZipArchiveEntry entry)
    {
        using Stream fs = entry.Open();
        using MemoryStream ms = new();
        fs.CopyTo(ms);
        return ms.ToArray();
    }
    internal static MemoryStream GetMemoryStream(ZipArchiveEntry entry)
    {
        using Stream fs = entry.Open();
        MemoryStream ms = new();
        fs.CopyTo(ms);
        return ms;
    }
}
