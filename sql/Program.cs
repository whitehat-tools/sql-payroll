using System;
using System.Windows.Forms;
using SQLitePCL;   // 👈 Ye line zaroor honi chahiye

namespace sql
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 👇 SQLite provider ko initialize karna hoga
            Batteries_V2.Init();

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
