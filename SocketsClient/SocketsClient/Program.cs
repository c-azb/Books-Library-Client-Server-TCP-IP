using System;

namespace SocketsClient
{
    class Program
    {
        static void Main(string[] args)
        {
            if (ClientConn.GetConn.ConnectToServer("127.0.0.1", 5001))
            {
                if (Menu.PswMenu())
                    while (Menu.PrintMenu());
            }

            Console.ReadLine();
        }
    }
}
