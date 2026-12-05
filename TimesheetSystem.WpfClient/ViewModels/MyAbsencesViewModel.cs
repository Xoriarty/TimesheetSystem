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
    public partial class MyAbsencesViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private int _myEmployeeId;

        private ObservableCollection<AbsenceRequest> _requests = new();
        public ObservableCollection<AbsenceRequest> Requests
        {
            get => _requests;
            set => SetProperty(ref _requests, value);
        }

        public MyAbsencesViewModel()
        {
            _apiService = new ApiService();
            _ = LoadRequestsAsync();
        }

        [RelayCommand]
        private async Task LoadRequestsAsync()
        {
            var currentUserId = ApiService.CurrentUser?.Id ?? 1;
            var myEmployee = await _apiService.GetEmployeeByUserIdAsync(currentUserId);

            if (myEmployee == null) return;
            _myEmployeeId = myEmployee.Id;

            var data = await _apiService.GetAbsenceRequestsAsync();
            if (data != null)
            {
                Requests.Clear();
                foreach (var item in data.Where(x => x.EmployeeId == _myEmployeeId))
                {
                    Requests.Add(item);
                }
            }
        }

        [RelayCommand]
        private async Task CreateRequestAsync()
        {
            var editWindow = new Views.AbsenceEditWindow();
            editWindow.Owner = System.Windows.Application.Current.MainWindow;

            if (editWindow.ShowDialog() == true && editWindow.CreatedRequest != null)
            {
                editWindow.CreatedRequest.EmployeeId = _myEmployeeId;
                editWindow.CreatedRequest.Status = "На согласовании";

                if (await _apiService.CreateAbsenceRequestAsync(editWindow.CreatedRequest))
                    await LoadRequestsAsync();
                else
                    System.Windows.MessageBox.Show("Ошибка при создании заявления на сервере.");
            }
        }

        [RelayCommand]
        private async Task DeleteRequestAsync(AbsenceRequest request)
        {
            if (request == null) return;
            if (request.Status != "На согласовании")
            {
                System.Windows.MessageBox.Show("Нельзя удалить уже обработанное заявление.");
                return;
            }

            var result = System.Windows.MessageBox.Show("Вы уверены, что хотите удалить заявление?", "Подтверждение",
                System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                if (await _apiService.DeleteAbsenceRequestAsync(request.Id))
                    await LoadRequestsAsync();
                else
                    System.Windows.MessageBox.Show("Ошибка при удалении.");
            }
        }
    }
}