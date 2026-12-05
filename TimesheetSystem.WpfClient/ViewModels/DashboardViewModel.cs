using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private int totalEmployees;

        [ObservableProperty]
        private int totalAttendancesToday;

        [ObservableProperty]
        private int totalAttendancesMonth;

        [ObservableProperty]
        private string greeting = "Добро пожаловать!";

        public DashboardViewModel()
        {
            _apiService = new ApiService();
            _ = LoadStatsAsync();
        }

        [RelayCommand]
        private async Task LoadStatsAsync()
        {
            // Определяем приветствие по времени суток
            var hour = DateTime.Now.Hour;
            if (hour < 12) Greeting = "Доброе утро!";
            else if (hour < 18) Greeting = "Добрый день!";
            else Greeting = "Добрый вечер!";

            // Загружаем данные
            var employees = await _apiService.GetEmployeesAsync();
            TotalEmployees = employees?.Count ?? 0;

            var attendances = await _apiService.GetAttendancesAsync();
            if (attendances != null)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var currentMonth = DateTime.Today.Month;

                TotalAttendancesToday = attendances.Count(a => a.Date == today);
                TotalAttendancesMonth = attendances.Count(a => a.Date.Month == currentMonth);
            }
        }
    }
}