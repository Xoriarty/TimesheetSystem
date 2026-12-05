using System.Windows.Controls;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class MyAttendancesPage : UserControl
    {
        public MyAttendancesPage()
        {
            InitializeComponent();
            DataContext = new MyAttendancesViewModel(); 
        }
    }
}