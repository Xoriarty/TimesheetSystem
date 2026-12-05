using System.Windows.Controls;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class ApprovalsPage : UserControl
    {
        public ApprovalsPage()
        {
            InitializeComponent();
            DataContext = new ApprovalsViewModel();
        }
    }
}