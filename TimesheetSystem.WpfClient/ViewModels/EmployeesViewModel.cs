using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class EmployeesViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Employee> employees = new ObservableCollection<Employee>();

        public EmployeesViewModel()
        {
            _apiService = new ApiService();
            _ = LoadEmployeesAsync();
        }

        [RelayCommand]
        private async Task LoadEmployeesAsync()
        {
            var data = await _apiService.GetEmployeesAsync();
            if (data != null)
            {
                Employees.Clear();
                foreach (var item in data.OrderBy(e => e.Id))
                {
                    Employees.Add(item);
                }
            }
        }
    }
}