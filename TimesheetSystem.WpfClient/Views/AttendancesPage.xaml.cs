using System.Windows.Controls;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class AttendancesPage : UserControl
    {
        public AttendancesPage()
        {
            InitializeComponent();
            DataContext = new AttendancesViewModel();
        }
    }
}