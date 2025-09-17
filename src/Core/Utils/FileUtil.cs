using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheColdWorld.LittleGame.Core.Utils;

public static class FileUtil
{
    public static FileInfo SubFileOf(this DirectoryInfo directory, string name) => directory.EnumerateFiles(name, SearchOption.TopDirectoryOnly).FirstOrThrow(() => new FileNotFoundException($"Subfile '{name}' is not found!"));
    public static DirectoryInfo SubDirectoryOf(this DirectoryInfo directory, string name) => directory.EnumerateDirectories(name, SearchOption.TopDirectoryOnly).FirstOrThrow(() => new FileNotFoundException($"Subdir '{name}' is not found!"));
    public static FileInfo GetSubFileOrCreate(this DirectoryInfo directory,string name)=> directory.EnumerateFiles(name).FirstOrDefault(() => {
            using FileStream fs = File.Create(Path.Combine(directory.FullName, name));
            return directory.SubFileOf(name);
        });
    public static DirectoryInfo GetSubDirectoryOrCreate(this DirectoryInfo directory, string name)=> directory.EnumerateDirectories(name).FirstOrDefault(() => Directory.CreateDirectory(Path.Combine(directory.FullName, name)));
}
