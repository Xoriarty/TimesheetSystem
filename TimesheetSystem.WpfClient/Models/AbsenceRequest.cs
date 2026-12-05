using System;

namespace TimesheetSystem.WpfClient.Models
{
    public class AbsenceRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int AbsenceTypeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; } = "На согласовании";
        public string? Comment { get; set; }
        public int? ApproverId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Вспомогательные свойства для UI
        public string AbsenceTypeName => AbsenceTypeId switch
        {
            1 => "Отпуск",
            2 => "Больничный",
            3 => "Командировка",
            4 => "Отгул",
            _ => "Неизвестно"
        };

        // Это свойство мы будем заполнять при загрузке (для руководителя)
        public string EmployeeName { get; set; } = "Сотрудник";
    }
}