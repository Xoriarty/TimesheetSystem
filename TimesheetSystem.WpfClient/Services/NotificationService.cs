using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TimesheetSystem.WpfClient.Models;

namespace TimesheetSystem.WpfClient.Services
{
    public partial class NotificationService : ObservableObject
    {
        public static NotificationService Instance { get; } = new NotificationService();
        private readonly ApiService _apiService;

        public ObservableCollection<Notification> Notifications { get; } = new();

        [ObservableProperty]
        private int unreadCount;

        private NotificationService()
        {
            _apiService = new ApiService();
        }

        public async Task LoadNotificationsAsync()
        {
            var data = await _apiService.GetNotificationsAsync();
            if (data != null)
            {
                // Берем уведомления только для текущего пользователя
                int userId = ApiService.CurrentUser?.Id ?? 1;
                var myData = data.Where(n => n.UserId == userId).ToList();

                var sorted = myData.OrderBy(n => n.IsRead).ThenByDescending(n => n.CreatedAt).ToList();

                Notifications.Clear();
                foreach (var n in sorted)
                {
                    Notifications.Add(n);
                }
                UpdateUnreadCount();
            }
        }

        public async Task MarkAsReadAsync(Notification notification)
        {
            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                await _apiService.UpdateNotificationAsync(notification); // Сохраняем в БД
                await LoadNotificationsAsync(); // Перезагружаем для сортировки
            }
        }

        public async Task MarkAllAsReadAsync()
        {
            int userId = ApiService.CurrentUser?.Id ?? 1;
            var unread = Notifications.Where(n => n.UserId == userId && !n.IsRead).ToList();

            foreach (var n in unread)
            {
                n.IsRead = true;
                await _apiService.UpdateNotificationAsync(n);
            }
            await LoadNotificationsAsync();
        }

        private void UpdateUnreadCount()
        {
            UnreadCount = Notifications.Count(n => !n.IsRead);
        }
    }
}