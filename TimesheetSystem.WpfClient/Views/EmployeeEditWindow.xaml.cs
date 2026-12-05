using System.Windows;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class EmployeeEditWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly Employee _employee;

        public EmployeeEditWindow(Employee employee)
        {
            InitializeComponent();
            _apiService = new ApiService();
            _employee = employee;

            LastNameBox.Text = employee.LastName;
            FirstNameBox.Text = employee.FirstName;
            MiddleNameBox.Text = employee.MiddleName;
            PositionBox.Text = employee.Position;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text))
            {
                MessageBox.Show("Фамилия и Имя обязательны для заполнения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _employee.LastName = LastNameBox.Text;
            _employee.FirstName = FirstNameBox.Text;
            _employee.MiddleName = MiddleNameBox.Text;
            _employee.Position = PositionBox.Text;

            var result = await _apiService.UpdateEmployeeAsync(_employee);

            if (result.Success)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(result.ErrorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}