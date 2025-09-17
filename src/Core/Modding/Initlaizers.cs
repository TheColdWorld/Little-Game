using TheColdWorld.LittleGame.Core.Registry;

namespace TheColdWorld.LittleGame.Core.Modding.Initlaizers;

public interface IInitlaizer { }
public abstract class ModInitlaizer : IInitlaizer
{
    public static readonly Identifier ID = new(Registries.GameID, "initlaizers/common");
    public abstract void Initlaize();
    static ModInitlaizer() => Registries.INITLAIZERS.Register(ID, new(ID, typeof(ModInitlaizer)));
}
public abstract class ModClientInitlaizer : IInitlaizer
{
    public static readonly Identifier ID = new(Registries.GameID, "initlaizers/client");
    public abstract void Initlaize();
    static ModClientInitlaizer() => Registries.INITLAIZERS.Register(ID, new(ID, typeof(ModInitlaizer)!));
}
public abstract class ModServerInitlaizer : IInitlaizer
{
    public static readonly Identifier ID = new(Registries.GameID, "initlaizers/server");
    public abstract void Initlaize();
    static ModServerInitlaizer() => Registries.INITLAIZERS.Register(ID, new(ID, typeof(ModInitlaizer)));
}
public sealed class DeclaredInitlaizer
{
    public DeclaredInitlaizer(Identifier name, string typeName) { Name = name; TypeName = typeName; }
    internal DeclaredInitlaizer(Identifier name, Type type)
    {
        Name = name;
        TypeName = type.FullName!;
        I_type = type;
    }
    public Identifier Name { get; }
    public string TypeName { get; }
    internal Type I_type { get; }
}