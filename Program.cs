using System;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Change DashboardForm() to SplashScreen() to make it the starting form
            Application.Run(new SplashScreen());
        }
    }
}