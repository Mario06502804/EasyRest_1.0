using System.Windows;
using System.Windows.Controls;

namespace WPF_EasyRest.View
{
    public partial class TischplanWindow : Window
    {
        public TischplanWindow()
        {
            InitializeComponent();
        }

        private void TischButton_Click(object sender, RoutedEventArgs e)
        {
            //öffnet das mainwindow mit der gewählten tischnummer
            if (sender is Button btn && btn.DataContext is WPF_EasyRest.Models.Tisch tisch)
            {
                int nr = tisch.Nummer;
                var main = new MainWindow(nr);
                main.Show();
                this.Close();
            }
        }
        // endet das programm
        private void Schließen_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
