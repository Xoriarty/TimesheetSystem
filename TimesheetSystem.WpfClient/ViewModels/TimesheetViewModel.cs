using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class TimesheetViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public ObservableCollection<Employee> Employees { get; } = new();
        public ObservableCollection<TimesheetRow> TimesheetRows { get; } = new();

        [ObservableProperty]
        private Employee? selectedEmployee;

        [ObservableProperty]
        private int selectedMonth = DateTime.Now.Month;

        [ObservableProperty]
        private int selectedYear = DateTime.Now.Year;

        [ObservableProperty]
        private bool hasData = false; // По умолчанию данных нет

        public TimesheetViewModel()
        {
            _apiService = new ApiService();
            _ = LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            var data = await _apiService.GetEmployeesAsync();
            if (data != null)
            {
                Employees.Clear();
                foreach (var item in data)
                {
                    Employees.Add(item);
                }
            }
        }

        [RelayCommand]
        private async Task GenerateTimesheetAsync()
        {
            if (SelectedEmployee == null) return;

            TimesheetRows.Clear();

            var attendances = await _apiService.GetAttendancesByEmployeeAsync(SelectedEmployee.Id, SelectedMonth, SelectedYear);

            if (attendances != null)
            {
                foreach (var att in attendances)
                {
                    double hours = 0;
                    if (att.CheckInTime.HasValue && att.CheckOutTime.HasValue)
                    {
                        hours = (att.CheckOutTime.Value - att.CheckInTime.Value).TotalHours;
                    }

                    TimesheetRows.Add(new TimesheetRow
                    {
                        Date = att.Date.ToDateTime(TimeOnly.MinValue),
                        CheckIn = att.CheckInTime,
                        CheckOut = att.CheckOutTime,
                        HoursWorked = Math.Round(hours, 2),
                        Status = att.Status
                    });
                }
            }

            // Если после загрузки список пуст, значит данных нет
            HasData = TimesheetRows.Count > 0;
        }
    }

    public class TimesheetRow
    {
        public DateTime Date { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public double HoursWorked { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}