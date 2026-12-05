using System;

namespace TimesheetSystem.WpfClient.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        public DateOnly Date { get; set; }

        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}