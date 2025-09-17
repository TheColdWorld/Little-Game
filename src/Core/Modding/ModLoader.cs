using System.Reflection;
using TheColdWorld.LittleGame.Core.Exceptions;
using TheColdWorld.LittleGame.Core.Modding.Initlaizers;
using TheColdWorld.LittleGame.Core.Registry;
using TheColdWorld.LittleGame.Core.Utils;

namespace TheColdWorld.LittleGame.Core.Modding;

public sealed class ModLoader
{
    readonly Dictionary<string, ModContainer> mods = [];
    readonly LinkedList<ModContainer> priorloadList = new();
    readonly LinkedList<ModContainer> lateloadList = new();
    private ModLoader() { }
    public static void Load(System.IO.DirectoryInfo directory)
    {
        lock (_instanceLock)
        {
            if (loaded) throw new InvalidOperationException("Mod is loaded");
            foreach (FileInfo file in directory.EnumerateFiles())
            {
                if (file.Extension.Equals(".gamemod", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ModContainer modContainer = new(file);
                        Instance.mods.Add(modContainer.Metadata.Modid, modContainer);
                    }
                    catch (Exception)
                    {
                        continue;
                    }

                }
            }
            RegisterInitlaizer(Instance.mods.Values);
            foreach (var item in Instance.mods.Values)
            {
                VaildicateMod(item);
            }
            foreach (ModContainer item in Instance.mods.Values)
            {
                
            }
            loaded = true;
            Instance.priorloadList.Clear();
            Instance.lateloadList.Clear();
        }
    }
    public static ModLoader Instance => _instance.Value;
    static readonly Lazy<ModLoader> _instance = new(() => new());
    internal static bool loaded = false;
    private static readonly object _instanceLock = new();
    internal static void RegisterInitlaizer(IEnumerable<ModContainer> container)
    {
        foreach (ModContainer item in container)
        {
            PathAssemblyResolver pathAssemblyResolver = new([]);
            using MetadataLoadContext metadataLoadContext = new(pathAssemblyResolver);
            Assembly asm = metadataLoadContext.LoadFromByteArray(item.I_asmdata);
            foreach (DeclaredInitlaizer initlaizer in item.Metadata.DeclaredInitlaizers)
            {
                if (Registries.INITLAIZERS.Contains(initlaizer.Name)) throw new InvalidOperationException($"duplicate initlaizer Id:{initlaizer.Name}");
                Type type = asm.GetType(initlaizer.TypeName) ?? throw new TypeNotFoundException(initlaizer.TypeName, asm);
                if (type.IsSubclassOf(typeof(IInitlaizer))) throw new InvalidCastException($"Cannot cast class {initlaizer.TypeName} to TheColdWorld.LittleGame.Core.Modding.Initlaizers.IInitlaizer");
                Registries.INITLAIZERS.Register(initlaizer.Name, initlaizer);
                Instance.priorloadList.AddLast(item);
            }
        }
    }
    internal static void VaildicateMod(ModContainer container)
    {
        foreach(ModDepences.ModDepence depence in container.Metadata.ModDepences)
        {
            var depMod = Instance.mods[depence.ModId] ?? throw new ModDepenceMissingException(container, depence.ModId,depence.ModVersionPredicate);
            if (!depence.ModVersionPredicate.Test(depMod.Metadata.Version)) throw new ModDepenceWrongVersionException(container, depence.ModVersionPredicate, depMod);
        }
        PathAssemblyResolver pathAssemblyResolver = new([]);
        using MetadataLoadContext metadataLoadContext = new(pathAssemblyResolver);
        Assembly asm = metadataLoadContext.LoadFromByteArray(container.I_asmdata);
        foreach(EntryPoint entryPoint in container.Metadata.EntryPoints)
        {
            DeclaredInitlaizer dec = Registries.INITLAIZERS.GetOrThrow(entryPoint.Name);
        }
    }
}
