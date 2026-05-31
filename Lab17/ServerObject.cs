using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Lab17
{
    public class ServerObject
    {
        static TcpListener tcpListener;

        List<ClientObject> clients =
            new List<ClientObject>();

        private Form1 form;

        public ServerObject(Form1 form)
        {
            this.form = form;
        }

        public void AddConnection(ClientObject client)
        {
            clients.Add(client);
        }

        public void RemoveConnection(string id)
        {
            ClientObject client =
                clients.FirstOrDefault(c => c.Id == id);

            if (client != null)
                clients.Remove(client);
        }

        public void Listen()
        {
            try
            {
                form.AddMessage("Listen() started");

                tcpListener =
                    new TcpListener(IPAddress.Any, 8888);

                tcpListener.Start();

                form.AddMessage("Server listening on port 8888");

                while (true)
                {
                    form.AddMessage("Waiting for connection...");

                    TcpClient tcpClient =
                        tcpListener.AcceptTcpClient();

                    form.AddMessage("Client connected");

                    ClientObject clientObject =
                        new ClientObject(tcpClient, this);

                    Thread clientThread =
                        new Thread(clientObject.Process);

                    clientThread.IsBackground = true;

                    clientThread.Start();
                }
            }
            catch (Exception ex)
            {
                form.AddMessage(ex.Message);
            }
        }

        public void BroadcastMessage(
            string message,
            string id)
        {
            form.AddMessage(message);

            byte[] data =
                Encoding.Unicode.GetBytes(message);

            foreach (var client in clients)
            {
                if (client.Id != id)
                {
                    client.Stream.Write(
                        data,
                        0,
                        data.Length);
                }
            }
        }

        public void Disconnect()
        {
            try
            {
                tcpListener?.Stop();

                foreach (var client in clients)
                    client.Close();
            }
            catch
            {
            }
        }
    }
}
