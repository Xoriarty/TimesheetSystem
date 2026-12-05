using System.Threading.Tasks;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Services;
using TimesheetSystem.WpfClient.Views;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private string _login;

        [ObservableProperty]
        private string _errorMessage;

        public LoginViewModel()
        {
            _apiService = new ApiService();
        }

        [RelayCommand]
        private async Task LoginAsync(PasswordBox passwordBox)
        {
            ErrorMessage = "";
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(passwordBox.Password))
            {
                ErrorMessage = "Заполните все поля.";
                return;
            }

            var result = await _apiService.LoginAsync(Login, passwordBox.Password);

            if (result.Success)
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();

                foreach (System.Windows.Window window in System.Windows.Application.Current.Windows)
                {
                    if (window is LoginWindow)
                    {
                        window.Close();
                        break;
                    }
                }
            }
            else
            {
                // Выводим именно то сообщение, которое пришло из сервиса
                ErrorMessage = result.ErrorMessage;
            }
        }
    }
}