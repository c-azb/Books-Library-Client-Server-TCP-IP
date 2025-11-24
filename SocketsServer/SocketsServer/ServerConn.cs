
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using LivrosLibrary;

namespace SocketsServer
{
    class ServerConn
    {
        private TcpListener server;

        public ServerConn(int port)
        {
            StartServer(port);
        }

        private void StartServer(int port)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                WaitForConnections();
            }
            catch
            {
                Console.WriteLine("Erro ao iniciar o servidor");
            }
        }

        private void WaitForConnections()
        {
            Console.WriteLine("Waiting for connections...");
            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                new Thread(new ThreadStart(() => ClientHandler(client))).Start();
            }
        }

        private void ClientHandler(TcpClient client)
        {
            bool running;
            NetworkStream stream = client.GetStream();
            PostgreSQLConn sqlConn = new PostgreSQLConn();
            
            DataTransfer dataTransfer;

            string msg = "Coneccao com o banco de dados estabelecida com sucesso !!";

            IPAddress ip = ((IPEndPoint)client.Client.RemoteEndPoint).Address;

            Console.WriteLine($"Client connected with ip: {ip}");

            dataTransfer = ReceiveData(stream);
            string psw = string.Empty;

            if (dataTransfer != null)
            {
                psw = ProcessData.ReadPswData(dataTransfer);
                running = sqlConn.OpenConn(psw);
            }
            else running = false;

            if (!running)
            {
                Console.WriteLine($"Bad connection with password '{psw}' on client : {ip}");
                msg = $"Nao foi possivel conectar com o banco de dados.";
            }

            bool isConn = true;

            if (dataTransfer != null)
                SendData(stream, new DataTransfer() { functionType = FunctionID.PSW_DATA_BASE_CONN, data = new OperacaoRes() { msg = msg, success = running } });
            else
                isConn = false;

            while (running)
            {
                dataTransfer = ReceiveData(stream);
                if (dataTransfer == null) running = false;
                else if (dataTransfer.functionType == FunctionID.SAIR) running = false;
                else SendData(stream, ProcessData.ReadData(dataTransfer, sqlConn));
            }

            Console.WriteLine($"Client ip: {ip} : disconnected");

            if(isConn)
                sqlConn.CloseConn();

            stream.Close();
        }

        private void SendData(NetworkStream stream, DataTransfer data)
        {
            BinaryFormatter bf = new BinaryFormatter();
            using(MemoryStream ms = new MemoryStream())
            {
                bf.Serialize(ms, data);
                stream.Write(BitConverter.GetBytes(ms.ToArray().Length));
                Thread.Sleep(1);
                stream.Write(ms.ToArray());
            }
            
        }

        private DataTransfer ReceiveData(NetworkStream stream)
        {
            try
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
            catch
            {
                return null;
            }
        }
    }
}