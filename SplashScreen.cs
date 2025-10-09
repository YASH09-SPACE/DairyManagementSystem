using System;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            // Set the logo from project resources
            // IMPORTANT: If your logo has a different name in the resources, change "my_logo" below.
            pictureBoxLogo.Image = Properties.Resources.my_logo;

            // Start the timer
            splashTimer.Start();
        }

        private void splashTimer_Tick(object sender, EventArgs e)
        {
            // This event fires once after the timer interval has passed

            // Stop the timer
            splashTimer.Stop();

            // Create and show the main dashboard
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();

            // Hide the splash screen
            this.Hide();
        }
    }
}