using System.Windows;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}