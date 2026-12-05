using System.Windows.Controls;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class MyAbsencesPage : UserControl
    {
        public MyAbsencesPage()
        {
            InitializeComponent();
            DataContext = new MyAbsencesViewModel();
        }
    }
}