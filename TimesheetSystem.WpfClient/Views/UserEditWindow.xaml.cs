using System;
using System.Windows;
using System.Windows.Controls;
using System.Security.Cryptography;
using System.Text;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class UserEditWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly User? _existingUser;

        public UserEditWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _existingUser = null;
            HeaderText.Text = "Добавление пользователя";
        }

        public UserEditWindow(User user)
        {
            InitializeComponent();
            _apiService = new ApiService();
            _existingUser = user;

            HeaderText.Text = "Редактирование пользователя";
            LoginBox.Text = user.Login;
            IsBlockedCheckBox.IsChecked = user.IsBlocked;

            foreach (ComboBoxItem item in RoleComboBox.Items)
            {
                if (item.Tag?.ToString() == user.RoleId.ToString())
                {
                    RoleComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) || LoginBox.Text.Length < 3)
            {
                MessageBox.Show("Логин должен быть не менее 3 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (RoleComboBox.SelectedItem is not ComboBoxItem selectedRole)
            {
                MessageBox.Show("Выберите роль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_existingUser == null && string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Введите пароль для нового пользователя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int roleId = int.Parse(selectedRole.Tag?.ToString() ?? "0");
            bool success;

            if (_existingUser == null)
            {
                var newUser = new User
                {
                    Login = LoginBox.Text,
                    PasswordHash = HashPassword(PasswordBox.Password),
                    RoleId = roleId,
                    IsBlocked = IsBlockedCheckBox.IsChecked ?? false,
                    CreatedAt = DateTime.Now
                };

                var result = await _apiService.CreateUserAsync(newUser);

                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                success = true;
            }
            else
            {
                _existingUser.Login = LoginBox.Text;
                _existingUser.RoleId = roleId;
                _existingUser.IsBlocked = IsBlockedCheckBox.IsChecked ?? false;

                if (!string.IsNullOrWhiteSpace(PasswordBox.Password))
                {
                    _existingUser.PasswordHash = HashPassword(PasswordBox.Password);
                }

                success = await _apiService.UpdateUserAsync(_existingUser);
            }

            if (success)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Не удалось сохранить данные.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}