using TheColdWorld.LittleGame.Core.Modding.Initlaizers;

namespace TheColdWorld.LittleGame.Core.Registry;

public static class Registries
{
    internal const string GameID = "LittleGame";
    public static readonly SimpleRegistry<DefaultedRegistry> ROOT = new(new(GameID, "Registries/root"), null);
    public static readonly PacketRegistry PACET_TYPE = new(new(GameID, "Registries/packet_type"), ROOT);
    public static readonly SimpleRegistry<DeclaredInitlaizer> INITLAIZERS = new(new(GameID, "Registries/initlaizers"), ROOT);
}
