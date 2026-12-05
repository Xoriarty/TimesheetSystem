namespace TimesheetSystem.WpfClient.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int DepartmentId { get; set; }

        // Для отображения в ComboBox
        public string FullName => $"{LastName} {FirstName}";
        public override string ToString()
        {
            return FullName;
        }
    }
}