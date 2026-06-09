using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Pomidor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private int timeLeft;
        private bool isWorkTime = true; 

        private  int WorkSec = 5;
        private  int RestSec = 2;
        public MainWindow()
        {
            InitializeComponent();

           
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += TimerTick;

            ResetTimer(); 
        }
        private void TimerTick(object sender, EventArgs e)
        {
            timeLeft--;
            UpdateTimerDisplay();

            
            if (timeLeft <= 0)
            {
                timer.Stop();

                if (isWorkTime)
                {
                    isWorkTime = false;
                    timeLeft = RestSec;
                    StatusText.Text = "Время отдыха!";
                    MessageBox.Show("Время отдыха!", "Помодоро", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    isWorkTime = true;
                    timeLeft = WorkSec;
                    StatusText.Text = "Время работать!";                 
                    MessageBox.Show("Время работать!", "Помодоро", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                UpdateTimerDisplay();
                timer.Start();
            }
        }

        private void UpdateTimerDisplay()
        {
            TimeSpan time = TimeSpan.FromSeconds(timeLeft);
            TimerText.Text = time.ToString(@"mm\:ss");
        }

        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            timer.Start();
            StatusText.Text = isWorkTime ? "Идет работа..." : "Идет отдых...";
        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            ResetTimer();
        }

        private void ResetTimer()
        {
            isWorkTime = true;
            timeLeft = WorkSec;
            StatusText.Text = "Готов к работе";
            UpdateTimerDisplay();
        }
    }
}
