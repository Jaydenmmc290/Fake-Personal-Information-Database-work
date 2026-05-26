using System;
using System.Windows.Forms;

namespace Databasework
{
    internal static class Program
    {
        // main entry point for the application
        [STAThread]
        static void Main()
        {
            // enable visual styles for modern look
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // start the app with Form1 as the main form
            Application.Run(new Form1());
        }
    }
}
