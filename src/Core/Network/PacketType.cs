using TheColdWorld.LittleGame.Core.Utils;

namespace TheColdWorld.LittleGame.Core.Network;
public abstract class PacketType(Identifier id, Type type) { public Identifier PacketId { get; } = id; public Type Type { get; } = type; }
public sealed class PacketType<TPacket>(Identifier id, Codec<TPacket> codec) : PacketType(id, typeof(TPacket)) where TPacket : IPacket
{
    public Codec<TPacket> Codec { get; } = codec;
    public static PacketType<P> From<P>(PacketType before) where P : IPacket => typeof(P) != before.Type ? throw new ArgumentException("Incorrect Type", nameof(before)) : (before as PacketType<P>)!;
    public static PacketType<U>? From<U>(PacketType before, Type geneicType) where U : IPacket => typeof(U) != geneicType ? throw new ArgumentException("Incorrect Type", nameof(geneicType)) : before as PacketType<U>;
}
