using System.Windows;
using WPF_EasyRest.ViewModels;

namespace WPF_EasyRest.View
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }
        public MainWindow() : this(1) { }

        public MainWindow(int tischnummer)
        {
            InitializeComponent();
            ViewModel = new MainViewModel(tischnummer);
            DataContext = ViewModel;
        }
    }
}
