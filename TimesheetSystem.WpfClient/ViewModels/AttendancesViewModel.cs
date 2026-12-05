using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class AttendancesViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Attendance> attendances = new ObservableCollection<Attendance>();

        public AttendancesViewModel()
        {
            _apiService = new ApiService();
            _ = LoadAttendancesAsync();
        }

        [RelayCommand]
        private async Task LoadAttendancesAsync()
        {
            var data = await _apiService.GetAttendancesAsync();
            if (data != null)
            {
                Attendances.Clear();
                foreach (var item in data)
                {
                    Attendances.Add(item);
                }
            }
        }
    }
}