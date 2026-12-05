using System.Windows.Controls;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();
            DataContext = new DashboardViewModel();
        }
    }
}