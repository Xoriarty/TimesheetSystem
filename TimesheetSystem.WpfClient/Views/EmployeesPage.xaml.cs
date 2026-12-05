using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class EmployeesPage : UserControl
    {
        public EmployeesPage()
        {
            InitializeComponent();
            DataContext = new EmployeesViewModel();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid grid && grid.SelectedItem is Employee selectedEmployee)
            {
                var editWindow = new EmployeeEditWindow(selectedEmployee);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    if (DataContext is EmployeesViewModel vm)
                    {
                        vm.LoadEmployeesCommand.Execute(null);
                    }
                }
            }
        }
    }
}