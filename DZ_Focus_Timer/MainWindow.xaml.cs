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

namespace DZ_Focus_Timer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private int totalSeconds;
        private int initialSeconds;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
        }



        private void ResetTimer()
        {
            timer.Stop();

            string selectedDuration = (DurationComboBox.SelectedItem as ComboBoxItem).Content.ToString();
            switch (selectedDuration)
            {
                case "15 минут":
                    totalSeconds = 15 * 60;
                    break;
                case "25 минут":
                    totalSeconds = 25 * 60;
                    break;
                case "45 минут":
                    totalSeconds = 45 * 60;
                    break;
            }

            initialSeconds = totalSeconds;
            UpdateTimeDisplay();
            ;
        }



        private void InitializeTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            ResetTimer();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                totalSeconds--;
                UpdateTimeDisplay();
            }
            else
            {
                timer.Stop();
                MessageBox.Show("Время вышло!", "Focus Timer", MessageBoxButton.OK, MessageBoxImage.Information);
                Start.Content = "Старт";
            }
        }

        private void UpdateTimeDisplay()
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            TimeDisplay.Text = $"{minutes:D2}:{seconds:D2}";
        }
        private void Start_Click(object sender, RoutedEventArgs e)
        {
            ResetTimer();
            timer.Start();

        }


        private void Sbros_Click(object sender, RoutedEventArgs e)
        {
            ResetTimer();
        }
    }
}