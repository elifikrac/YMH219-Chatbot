namespace Chatbot
{
    internal static class Program
    {
        /// <summary>
        ///  Uygulamanın giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
