using System.Net.Sockets;

namespace TheColdWorld.LittleGame.Core.Network;

public sealed class ClientConnection
{
    public ClientConnection(Socket socket, PacketBindSide bindSide)
    {

    }
    private Socket _socket;
    private PacketBindSide _bindSide;


}
