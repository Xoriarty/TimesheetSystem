using System.Windows.Controls;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class TimesheetPage : UserControl
    {
        public TimesheetPage()
        {
            InitializeComponent();
            DataContext = new TimesheetViewModel();
        }
    }
}