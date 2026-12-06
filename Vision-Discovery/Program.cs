using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision_Discovery
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                System.IO.File.AppendAllText("startup_error.log", DateTime.Now + " [Unhandled] " + e.ExceptionObject + "\r\n");
            Application.ThreadException += (s, e) =>
                System.IO.File.AppendAllText("startup_error.log", DateTime.Now + " [Thread] " + e.Exception + "\r\n");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
