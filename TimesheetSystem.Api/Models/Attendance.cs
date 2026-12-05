using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;
using TimesheetSystem.Api.Models;

public partial class Attendance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; } 
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string Status { get; set; } = null!;

    [JsonIgnore]
    [ValidateNever]
    public virtual Employee Employee { get; set; } = null!;
}