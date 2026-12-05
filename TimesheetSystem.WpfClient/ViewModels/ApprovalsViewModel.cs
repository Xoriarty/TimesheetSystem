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
    public partial class ApprovalsViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public ObservableCollection<AbsenceRequest> Requests { get; } = new();

        public ApprovalsViewModel()
        {
            _apiService = new ApiService();
            _ = LoadRequestsAsync();
        }

        [RelayCommand]
        private async Task LoadRequestsAsync()
        {
            var data = await _apiService.GetAbsenceRequestsAsync();
            var employees = await _apiService.GetEmployeesAsync();

            if (data != null && employees != null)
            {
                Requests.Clear();
                var pending = data.Where(r => r.Status == "На согласовании").OrderBy(r => r.CreatedAt).ToList();

                foreach (var item in pending)
                {
                    // Подтягиваем ФИО сотрудника для красоты
                    var emp = employees.FirstOrDefault(e => e.Id == item.EmployeeId);
                    if (emp != null) item.EmployeeName = $"{emp.LastName} {emp.FirstName}";

                    Requests.Add(item);
                }
            }
        }

        [RelayCommand]
        private async Task ApproveRequestAsync(AbsenceRequest request)
        {
            if (request == null) return;

            request.Status = "Одобрено";
            request.ApproverId = ApiService.CurrentUser?.Id;

            bool success = await _apiService.UpdateAbsenceRequestAsync(request);

            if (success)
            {
                int targetUserId = await _apiService.GetUserIdByEmployeeIdAsync(request.EmployeeId);
                if (targetUserId > 0)
                {
                    await _apiService.CreateNotificationAsync(new Notification
                    {
                        UserId = targetUserId,
                        Text = $"Ваше заявление ({request.AbsenceTypeName}) было ОДОБРЕНО руководителем.",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }
                await LoadRequestsAsync();
            }
        }

        [RelayCommand]
        private async Task RejectRequestAsync(AbsenceRequest request)
        {
            if (request == null) return;

            request.Status = "Отклонено";
            request.ApproverId = ApiService.CurrentUser?.Id;

            bool success = await _apiService.UpdateAbsenceRequestAsync(request);

            if (success)
            {
                int targetUserId = await _apiService.GetUserIdByEmployeeIdAsync(request.EmployeeId);
                if (targetUserId > 0)
                {
                    await _apiService.CreateNotificationAsync(new Notification
                    {
                        UserId = targetUserId,
                        Text = $"Ваше заявление ({request.AbsenceTypeName}) было ОТКЛОНЕНО руководителем.",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }
                await LoadRequestsAsync();
            }
        }
    }
}