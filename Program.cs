using System.Net;
using System.Net.Sockets;

namespace csh_echo_server
{

    public class Program
    {
        static async Task RunSocketThread(Socket clientSock)
        {
            byte[] buffer = new byte[2048];
            while (true)
            {
                int bytes = await clientSock.ReceiveAsync(buffer);
                await clientSock.SendAsync(buffer.AsMemory(0,bytes));
            }
        }

        static async Task Main()
        {
            Socket socket = new(SocketType.Stream, ProtocolType.Tcp);
            
            IPAddress address = IPAddress.Parse("127.0.0.1");
            IPEndPoint endpoint = new(address,6969);
            socket.Bind(endpoint);
            socket.Listen();
            while (true)
            {
                Socket clientSocket = await socket.AcceptAsync();
                _ = RunSocketThread(clientSocket);
                Console.WriteLine("Client connected!");
            }
        }
    }
}