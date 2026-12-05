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
    public partial class MyAttendancesViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private int _myEmployeeId;

        private ObservableCollection<Attendance> _myAttendances = new ObservableCollection<Attendance>();
        public ObservableCollection<Attendance> MyAttendances
        {
            get => _myAttendances;
            set => SetProperty(ref _myAttendances, value);
        }

        private string _statusMessage = "";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private string _actionButtonText = "Отметить приход";
        public string ActionButtonText
        {
            get => _actionButtonText;
            set => SetProperty(ref _actionButtonText, value);
        }

        private bool _isActionButtonEnabled = true;
        public bool IsActionButtonEnabled
        {
            get => _isActionButtonEnabled;
            set => SetProperty(ref _isActionButtonEnabled, value);
        }

        private Attendance? _todayAttendance;

        public MyAttendancesViewModel()
        {
            _apiService = new ApiService();
            _ = LoadMyAttendancesAsync();
        }

        [RelayCommand]
        private async Task LoadMyAttendancesAsync()
        {
            var currentUserId = ApiService.CurrentUser?.Id ?? 1;
            var myEmployee = await _apiService.GetEmployeeByUserIdAsync(currentUserId);

            if (myEmployee == null)
            {
                StatusMessage = "Профиль сотрудника не найден.";
                return;
            }

            _myEmployeeId = myEmployee.Id;

            var allAttendances = await _apiService.GetAttendancesAsync();
            if (allAttendances != null)
            {
                var myData = allAttendances.Where(a => a.EmployeeId == _myEmployeeId)
                                           .OrderByDescending(a => a.Date).ToList();

                MyAttendances.Clear();
                foreach (var item in myData)
                {
                    MyAttendances.Add(item);
                }

                var todayDateOnly = DateOnly.FromDateTime(DateTime.Today);
                _todayAttendance = myData.FirstOrDefault(a => a.Date == todayDateOnly);
                UpdateButtonState();
            }
        }

        private void UpdateButtonState()
        {
            if (_todayAttendance == null) { ActionButtonText = "Отметить приход"; IsActionButtonEnabled = true; }
            else if (_todayAttendance.CheckOutTime == null) { ActionButtonText = "Отметить уход"; IsActionButtonEnabled = true; }
            else { ActionButtonText = "Рабочий день завершен"; IsActionButtonEnabled = false; }
        }

        [RelayCommand]
        private async Task MarkActionAsync()
        {
            if (_myEmployeeId == 0)
            {
                StatusMessage = "Ошибка: профиль сотрудника не загружен.";
                return;
            }

            if (_todayAttendance == null)
            {
                var newAttendance = new Attendance
                {
                    EmployeeId = _myEmployeeId,
                    Date = DateOnly.FromDateTime(DateTime.Today),
                    CheckInTime = DateTime.Now,
                    Status = "Вовремя"
                };

                if (await _apiService.CreateAttendanceAsync(newAttendance))
                {
                    StatusMessage = $"Приход успешно отмечен в {newAttendance.CheckInTime:HH:mm}";
                    await LoadMyAttendancesAsync();
                }
                else StatusMessage = "Ошибка при сохранении на сервере!";
            }
            else if (_todayAttendance.CheckOutTime == null)
            {
                _todayAttendance.CheckOutTime = DateTime.Now;

                if (await _apiService.UpdateAttendanceAsync(_todayAttendance))
                {
                    StatusMessage = $"Уход успешно отмечен в {_todayAttendance.CheckOutTime:HH:mm}";
                    await LoadMyAttendancesAsync();
                }
                else StatusMessage = "Ошибка при сохранении ухода на сервере!";
            }
            UpdateButtonState();
        }
    }
}