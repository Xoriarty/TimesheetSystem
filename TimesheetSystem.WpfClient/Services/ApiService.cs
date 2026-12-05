using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TimesheetSystem.WpfClient.Models;

namespace TimesheetSystem.WpfClient.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        public static User? CurrentUser { get; set; }

        public ApiService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7159/") }; // Укажи свой порт!
        }

        public async Task<(bool Success, string ErrorMessage)> LoginAsync(string login, string password)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", new { Login = login, Password = password });
                if (response.IsSuccessStatusCode)
                {
                    var userData = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    if (userData != null)
                    {
                        CurrentUser = new User { Id = userData.Id, Login = userData.Login, RoleId = userData.RoleId };
                        return (true, string.Empty);
                    }
                }
                return (false, "Неверный логин или пароль.");
            }
            catch (HttpRequestException) { return (false, "Сервер недоступен."); }
            catch (Exception ex) { return (false, $"Ошибка: {ex.Message}"); }
        }

        // --- Пользователи ---
        public async Task<List<Models.User>?> GetUsersAsync() => await _httpClient.GetFromJsonAsync<List<Models.User>>("api/Users");

        public async Task<(bool Success, string ErrorMessage)> CreateUserAsync(Models.User user)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Users", user);
            if (response.IsSuccessStatusCode) return (true, string.Empty);
            var errorObj = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            if (errorObj != null && !string.IsNullOrEmpty(errorObj.Message)) return (false, errorObj.Message);
            return (false, "Ошибка при сохранении пользователя.");
        }

        public async Task<bool> UpdateUserAsync(Models.User user) => (await _httpClient.PutAsJsonAsync($"api/Users/{user.Id}", user)).IsSuccessStatusCode;

        // --- Сотрудники ---
        public async Task<List<Models.Employee>?> GetEmployeesAsync() => await _httpClient.GetFromJsonAsync<List<Models.Employee>>("api/Employees");

        public async Task<Models.Employee?> GetEmployeeByUserIdAsync(int userId)
        {
            try { return await _httpClient.GetFromJsonAsync<Models.Employee>($"api/Employees/by-user/{userId}"); }
            catch { return null; }
        }

        public async Task<int> GetUserIdByEmployeeIdAsync(int employeeId)
        {
            try { return await _httpClient.GetFromJsonAsync<int>($"api/Employees/{employeeId}/user-id"); }
            catch { return 0; }
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateEmployeeAsync(Models.Employee employee)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Employees/{employee.Id}", employee);
            if (response.IsSuccessStatusCode) return (true, string.Empty);
            string error = await response.Content.ReadAsStringAsync();
            if (error.Contains("unique constraint")) return (false, "Сотрудник с таким логином уже существует!");
            return (false, "Ошибка при сохранении данных сотрудника.");
        }

        // --- Отметки ---
        public async Task<List<Models.Attendance>?> GetAttendancesAsync() => await _httpClient.GetFromJsonAsync<List<Models.Attendance>>("api/Attendances");

        public async Task<bool> CreateAttendanceAsync(Attendance attendance)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Attendances", attendance);
            if (!response.IsSuccessStatusCode) { string e = await response.Content.ReadAsStringAsync(); System.Windows.MessageBox.Show(e); }
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAttendanceAsync(Attendance attendance)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Attendances/{attendance.Id}", attendance);
            if (!response.IsSuccessStatusCode) { string e = await response.Content.ReadAsStringAsync(); System.Windows.MessageBox.Show(e); }
            return response.IsSuccessStatusCode;
        }

        // --- Заявления ---
        public async Task<List<Models.AbsenceRequest>?> GetAbsenceRequestsAsync() => await _httpClient.GetFromJsonAsync<List<Models.AbsenceRequest>>("api/AbsenceRequests");

        public async Task<bool> CreateAbsenceRequestAsync(AbsenceRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/AbsenceRequests", request);
            if (!response.IsSuccessStatusCode) { string e = await response.Content.ReadAsStringAsync(); System.Windows.MessageBox.Show(e); }
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAbsenceRequestAsync(AbsenceRequest request) => (await _httpClient.PutAsJsonAsync($"api/AbsenceRequests/{request.Id}", request)).IsSuccessStatusCode;

        public async Task<bool> DeleteAbsenceRequestAsync(int id) => (await _httpClient.DeleteAsync($"api/AbsenceRequests/{id}")).IsSuccessStatusCode;
        public async Task<List<Models.Attendance>?> GetAttendancesByEmployeeAsync(int employeeId, int month, int year)
        {
            return await _httpClient.GetFromJsonAsync<List<Models.Attendance>>($"api/Attendances/by-employee/{employeeId}?month={month}&year={year}");
        }
        // --- Уведомления ---
        public async Task<List<Models.Notification>?> GetNotificationsAsync() => await _httpClient.GetFromJsonAsync<List<Models.Notification>>("api/Notifications");

        public async Task<bool> CreateNotificationAsync(Notification notification) => (await _httpClient.PostAsJsonAsync("api/Notifications", notification)).IsSuccessStatusCode;

        public async Task<bool> UpdateNotificationAsync(Notification notification) => (await _httpClient.PutAsJsonAsync($"api/Notifications/{notification.Id}", notification)).IsSuccessStatusCode;
    }

    public class LoginResponse
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public int RoleId { get; set; }
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }
}