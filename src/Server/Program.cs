using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheColdWorld.LittleGame.Core.Modding;
using TheColdWorld.LittleGame.Core.Utils;

namespace TheColdWorld.LittleGame.Server;

internal class Program
{
    internal static void Main(string[] args)
    {
        DirectoryInfo rundir = new(Environment.CurrentDirectory);
        ModLoader.Load(rundir.GetSubDirectoryOrCreate("mods"));
#if DEBUG
        Console.WriteLine("Server stopped,Press any key to continue");
        Console.ReadKey(true);
#endif
}
    
}
