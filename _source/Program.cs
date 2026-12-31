using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace wib
{
    static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        ///  Only Once Instance Mode Mutex Variable and Remove IDE Error Message
        [STAThread]
        static void Main()
        {
            // Sharp text on displays with a higher scaling, has to be called before the first window is created
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
