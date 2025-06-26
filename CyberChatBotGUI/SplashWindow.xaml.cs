using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CyberChatbotGUI.Helper;

namespace CyberChatBotGUI
{
    /// <summary>
    /// Interaction logic for SplashWindow.xaml
    /// </summary>
    public partial class SplashWindow : Window
    {
        readonly System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();

        readonly int SplashDuration = 6; // in seconds

        public SplashWindow()
        {
            InitializeComponent();

            // Play welcome greeting 
            Sounds.PlayWelcomeSound();

            // Start splash timer, ref: https://stackoverflow.com/a/17773519
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, SplashDuration);
            dispatcherTimer.Start();
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            // Launch app
            MainWindow w = new MainWindow();
            w.Show();

            // Stop splash timer and close splash window
            dispatcherTimer.Stop();
            Close();
        }
    }
}
