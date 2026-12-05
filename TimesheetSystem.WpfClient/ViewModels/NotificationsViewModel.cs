using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using TimesheetSystem.WpfClient.Models;
using TimesheetSystem.WpfClient.Services;

namespace TimesheetSystem.WpfClient.ViewModels
{
    public partial class NotificationsViewModel
    {
        public ObservableCollection<Notification> Notifications => NotificationService.Instance.Notifications;

        public NotificationsViewModel()
        {
            _ = NotificationService.Instance.LoadNotificationsAsync();
        }

        [RelayCommand]
        private async Task MarkAsReadAsync(Notification notification)
        {
            await NotificationService.Instance.MarkAsReadAsync(notification);
        }

        [RelayCommand]
        private async Task MarkAllAsReadAsync()
        {
            await NotificationService.Instance.MarkAllAsReadAsync();
        }
    }
}