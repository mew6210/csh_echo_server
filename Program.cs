using System.Net;
using System.Net.Sockets;

namespace csh_echo_server
{

    public class Program
    {
        static void RunSocketThread(Socket clientSock)
        {
            byte[] buffer = new byte[2048];
            while (true)
            {
                int bytes = clientSock.Receive(buffer);
                clientSock.Send(buffer,bytes,SocketFlags.None);
            }
        }

        static void Main()
        {
            Socket socket = new(SocketType.Stream, ProtocolType.Tcp);
            
            IPAddress address = IPAddress.Parse("127.0.0.1");
            IPEndPoint endpoint = new(address,6969);
            socket.Bind(endpoint);
            socket.Listen();
            while (true)
            {
                Socket clientSocket = socket.Accept();
                Thread clientThread = new (() => RunSocketThread(clientSocket));
                clientThread.Start();
                Console.WriteLine("Client connected!");
            }
        }
    }
}