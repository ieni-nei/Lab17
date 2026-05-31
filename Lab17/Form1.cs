namespace Lab17
{
    public partial class Form1 : Form
    {
        private ServerObject server;
        private Thread listenThread;

        public Form1()
        {
            InitializeComponent();
        }

        public void AddMessage(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddMessage), msg);
                return;
            }

            rtbLog.AppendText(msg + Environment.NewLine);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            server = new ServerObject(this);

            listenThread = new Thread(server.Listen);
            listenThread.IsBackground = true;
            listenThread.Start();

            AddMessage("Server started.");
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (server != null)
            {
                server.Disconnect();
                AddMessage("Server stopped.");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (server != null)
                server.Disconnect();
        }
    }
}
