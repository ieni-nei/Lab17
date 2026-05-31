using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab17
{
    public partial class ChatClient : Form
    {
        // Class fields
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private string userName;

        public ChatClient()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                userName = txtName.Text.Trim();

                if (string.IsNullOrWhiteSpace(userName))
                {
                    MessageBox.Show("Enter user name.");
                    return;
                }

                string host = txtHost.Text.Trim();
                int port = int.Parse(txtPort.Text);

                client = new TcpClient();
                client.Connect(host, port);

                stream = client.GetStream();

                byte[] data =
                    Encoding.Unicode.GetBytes(userName);

                stream.Write(data, 0, data.Length);

                receiveThread =
                    new Thread(ReceiveMessage);

                receiveThread.IsBackground = true;
                receiveThread.Start();

                rtbChat.AppendText(
                    "Connected to server." +
                    Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (stream == null)
                {
                    MessageBox.Show("Not connected.");
                    return;
                }

                string message = txtMessage.Text.Trim();

                if (message == "")
                    return;

                byte[] data =
                    Encoding.Unicode.GetBytes(message);

                stream.Write(data, 0, data.Length);

                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReceiveMessage()
        {
            try
            {
                while (true)
                {
                    byte[] data = new byte[64];
                    StringBuilder builder =
                        new StringBuilder();

                    int bytes;

                    do
                    {
                        bytes =
                            stream.Read(
                                data,
                                0,
                                data.Length);

                        builder.Append(
                            Encoding.Unicode.GetString(
                                data,
                                0,
                                bytes));
                    }
                    while (stream.DataAvailable);

                    string message =
                        builder.ToString();

                    Invoke(new Action(() =>
                    {
                        rtbChat.AppendText(
                            message +
                            Environment.NewLine);
                    }));
                }
            }
            catch
            {
                if (!IsDisposed)
                {
                    Invoke(new Action(() =>
                    {
                        rtbChat.AppendText(
                            "Disconnected from server." +
                            Environment.NewLine);
                    }));
                }
            }
        }

        private void btnDisconnect_Click(
            object sender,
            EventArgs e)
        {
            Disconnect();
        }

        private void Disconnect()
        {
            try
            {
                stream?.Close();
                client?.Close();
            }
            catch
            {
            }

            stream = null;
            client = null;
        }

        private void ChatClient_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            Disconnect();
        }
    }
}