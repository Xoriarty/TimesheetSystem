using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;
using TimesheetSystem.WpfClient.Views;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string? currentUserName;

        [ObservableProperty]
        private string? currentPageTitle;

        [ObservableProperty]
        private object? currentView;

        [ObservableProperty]
        private ObservableCollection<NavigationItem>? menuItems;

        public NotificationService NotificationService => NotificationService.Instance;

        public MainViewModel()
        {
            var user = ApiService.CurrentUser;

            if (user != null && user.RoleId == 1) // Администратор
            {
                CurrentUserName = "Администратор";
                CurrentPageTitle = "Пользователи";

                MenuItems = new ObservableCollection<NavigationItem>
                {
                    new NavigationItem { Title = "Пользователи" },
                    new NavigationItem { Title = "Сотрудники" },
                    new NavigationItem { Title = "Все отметки" }
                };

                CurrentView = new UsersPage();
            }
            else if (user != null && user.RoleId == 3) // Руководитель
            {
                CurrentUserName = "Руководитель";
                CurrentPageTitle = "Заявления на согласовании";

                MenuItems = new ObservableCollection<NavigationItem>
                {
                    new NavigationItem { Title = "Заявления на согласовании" },
                    new NavigationItem { Title = "Мои уведомления" }
                };

                CurrentView = new ApprovalsPage();
                _ = NotificationService.Instance.LoadNotificationsAsync();
            }
            else if (user != null && user.RoleId == 4) // Кадровик
            {
                CurrentUserName = "Специалист отдела кадров";
                CurrentPageTitle = "Формирование табеля";

                MenuItems = new ObservableCollection<NavigationItem>
                {
                    new NavigationItem { Title = "Формирование табеля" },
                    new NavigationItem { Title = "Мои уведомления" }
                };

                CurrentView = new TimesheetPage();
                _ = NotificationService.Instance.LoadNotificationsAsync();
            }
            else // Сотрудник
            {
                CurrentUserName = user?.Login ?? "Сотрудник";
                CurrentPageTitle = "Мои отметки";

                MenuItems = new ObservableCollection<NavigationItem>
                {
                    new NavigationItem { Title = "Мои отметки" },
                    new NavigationItem { Title = "Мои заявления" },
                    new NavigationItem { Title = "Уведомления" }
                };

                CurrentView = new MyAttendancesPage();
                _ = NotificationService.Instance.LoadNotificationsAsync();
            }
        }

        [RelayCommand]
        private void Navigate(string destination)
        {
            CurrentPageTitle = destination;

            if (ApiService.CurrentUser?.RoleId == 1) // Админ
            {
                switch (destination)
                {
                    case "Пользователи": CurrentView = new UsersPage(); break;
                    case "Сотрудники": CurrentView = new EmployeesPage(); break;
                    case "Все отметки": CurrentView = new AttendancesPage(); break;
                }
            }
            else if (ApiService.CurrentUser?.RoleId == 3) // Руководитель
            {
                switch (destination)
                {
                    case "Заявления на согласовании": CurrentView = new ApprovalsPage(); break;
                    case "Мои уведомления": CurrentView = new NotificationsPage(); break;
                }
            }
            else if (ApiService.CurrentUser?.RoleId == 4) // Кадровик
            {
                switch (destination)
                {
                    case "Формирование табеля": CurrentView = new TimesheetPage(); break;
                    case "Мои уведомления": CurrentView = new NotificationsPage(); break;
                }
            }
            else // Сотрудник
            {
                switch (destination)
                {
                    case "Мои отметки": CurrentView = new MyAttendancesPage(); break;
                    case "Мои заявления": CurrentView = new MyAbsencesPage(); break;
                    case "Уведомления": CurrentView = new NotificationsPage(); break;
                }
            }
        }

        [RelayCommand]
        private void Logout()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            foreach (System.Windows.Window window in System.Windows.Application.Current.Windows)
            {
                if (window is MainWindow)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}