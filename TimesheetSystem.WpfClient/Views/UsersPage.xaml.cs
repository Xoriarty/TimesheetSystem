using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.ViewModels;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class UsersPage : UserControl
    {
        public UsersPage()
        {
            InitializeComponent();
            DataContext = new UsersViewModel();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid grid && grid.SelectedItem is User selectedUser)
            {
                var editWindow = new UserEditWindow(selectedUser);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    if (DataContext is UsersViewModel vm)
                    {
                        vm.LoadUsersCommand.Execute(null);
                    }
                }
            }
        }
    }
}