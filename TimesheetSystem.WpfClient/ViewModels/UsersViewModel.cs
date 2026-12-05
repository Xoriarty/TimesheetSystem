using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class UsersViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private List<User> _allUsers = new();

        private ObservableCollection<User> _users = new();
        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private int _selectedRoleFilter = 0;
        public int SelectedRoleFilter
        {
            get => _selectedRoleFilter;
            set
            {
                if (SetProperty(ref _selectedRoleFilter, value))
                {
                    ApplyFilter(); // При изменении фильтра сразу применяем
                }
            }
        }

        public UsersViewModel()
        {
            _apiService = new ApiService();
            _ = LoadUsersAsync();
        }

        [RelayCommand]
        private async Task LoadUsersAsync()
        {
            IsLoading = true;
            try
            {
                var data = await _apiService.GetUsersAsync();
                if (data != null)
                {
                    _allUsers = data.Where(u => u.RoleId != 1).OrderBy(u => u.Id).ToList();
                    ApplyFilter();
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ApplyFilter()
        {
            Users.Clear();
            var filtered = SelectedRoleFilter == 0
                ? _allUsers
                : _allUsers.Where(u => u.RoleId == SelectedRoleFilter).ToList();

            foreach (var item in filtered)
            {
                Users.Add(item);
            }
        }

        [RelayCommand]
        private void AddUser()
        {
            var editWindow = new Views.UserEditWindow();
            editWindow.Owner = System.Windows.Application.Current.MainWindow;

            if (editWindow.ShowDialog() == true)
            {
                _ = LoadUsersAsync();
            }
        }

        [RelayCommand]
        private async Task ToggleBlockUserAsync(User user)
        {
            if (user == null) return;

            user.IsBlocked = !user.IsBlocked;
            bool success = await _apiService.UpdateUserAsync(user);

            if (success)
            {
                await LoadUsersAsync();
            }
            else
            {
                System.Windows.MessageBox.Show("Ошибка при изменении статуса пользователя.");
                user.IsBlocked = !user.IsBlocked;
            }
        }
    }
}