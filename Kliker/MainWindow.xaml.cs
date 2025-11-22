
using System.Windows;
namespace Kliker
{
   
    public partial class MainWindow : Window
    {
        private int count = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            count++;
            CounterText.Text = $"Счётчик: {count} ";
        }
    }
}