
using System;
using System.Net.Sockets;
using System.Threading;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using LivrosLibrary;

namespace SocketsClient
{
    class ClientConn
    {
        private static ClientConn inst;

        public static ClientConn GetConn
        {
            get {
                if (inst == null) inst = new ClientConn();
                return inst;
            }
        }

        private ClientConn() { }

        private NetworkStream stream;
        private TcpClient client;
        private const int maxAttempCount = 10;

        public bool ConnectToServer(string serverIP,int port)
        {
            int attemp = 0;
            do
            {
                try
                {
                    client = new TcpClient(serverIP, port);
                    stream = client.GetStream();
                    return true;
                }
                catch
                {
                    Thread.Sleep(1000);
                    Console.Clear();
                    Console.WriteLine("Trying to connect with attemp " + ++attemp);
                }
            } while (client == null || attemp >= maxAttempCount);

            Console.Write("Failed to connect with " + attemp + " attemps");
            return false;
        }

        public void CloseConnection()
        {
            stream.Close();
            client.Close();
        }

        public void SendData(DataTransfer data)
        {
            BinaryFormatter bf = new BinaryFormatter();
            using (MemoryStream ms = new MemoryStream())
            {
                bf.Serialize(ms, data);
                stream.Write(BitConverter.GetBytes(ms.ToArray().Length));
                Thread.Sleep(1);
                stream.Write(ms.ToArray());
            }
        }

        public DataTransfer ReceiveData()
        {
            BinaryFormatter bf = new BinaryFormatter();
            DataTransfer dataTransfer;

            byte[] sizeData = new byte[4];
            stream.Read(sizeData, 0, sizeData.Length);
            byte[] data = new byte[BitConverter.ToInt32(sizeData)];
            Thread.Sleep(1);
            stream.Read(data, 0, data.Length);

            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(data, 0, data.Length);
                ms.Seek(0, SeekOrigin.Begin);
                dataTransfer = (DataTransfer)bf.Deserialize(ms);
            }

            return dataTransfer;
        }

    }
}
