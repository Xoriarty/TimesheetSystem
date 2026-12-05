using System;

namespace TimesheetSystem.WpfClient.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime CreatedAt { get; set; }

        public string RoleName => RoleId switch
        {
            1 => "Администратор",
            2 => "Сотрудник",
            3 => "Руководитель",
            4 => "Кадровик",
            _ => "Неизвестно"
        };
    }
}