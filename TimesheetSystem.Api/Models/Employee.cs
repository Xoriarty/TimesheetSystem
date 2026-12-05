using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TimesheetSystem.Api.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string Position { get; set; } = null!;

    public int UserId { get; set; }

    public int DepartmentId { get; set; }
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<AbsenceRequest> AbsenceRequests { get; set; } = new List<AbsenceRequest>();
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    [JsonIgnore]
    [ValidateNever]
    public virtual Department Department { get; set; } = null!;
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; } = new List<TimesheetEntry>();
    [JsonIgnore]
    [ValidateNever]
    public virtual User User { get; set; } = null!;
}
