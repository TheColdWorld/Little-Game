using TheColdWorld.LittleGame.Core.Network;

namespace TheColdWorld.LittleGame.Core.Registry;

public class PacketRegistry : SimpleRegistry<PacketType>
{
    public PacketRegistry(Identifier identifier, DefaultedRegistry<DefaultedRegistry>? parent) : base(identifier, parent) { }
    protected override void Add(Identifier identifier, PacketType value)
    {
        if (value.PacketId != identifier) throw new ArgumentException("PacketType 's Id must equals to " + identifier.ToString());
        else base.Add(identifier, value);
    }
}
