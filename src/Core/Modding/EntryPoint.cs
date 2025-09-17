namespace TheColdWorld.LittleGame.Core.Modding;

public sealed class EntryPoint(Identifier type, string typeName)
{
    public Identifier Name { get; } = type;
    public string TypeName { get; } = typeName;
}
