namespace Lab17
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Form1 server = new Form1();
            server.Show();

            ChatClient client = new ChatClient();

            Application.Run(client);
        }
    }
}