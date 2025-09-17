namespace TheColdWorld.LittleGame.Core.Network;
public interface IPacket
{
    public PacketType Type { get; }
    public bool IsWritingErrorSkippable { get; }
    public Tuple<NetWorkState, NetWorkState>? TransitionsNetworkState { get; }
}
public interface IPacket<TPakcetListener> : IPacket where TPakcetListener : IPacketListener
{
    public void Apply(TPakcetListener listener);
}
