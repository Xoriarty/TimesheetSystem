using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace TimesheetSystem.Api.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime CreatedAt { get; set; }
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<AbsenceRequest> AbsenceRequests { get; set; } = new List<AbsenceRequest>();
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    [JsonIgnore]
    [ValidateNever]
    public virtual Employee? Employee { get; set; }
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    [JsonIgnore]
    [ValidateNever]
    public virtual Role Role { get; set; } = null!;
    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
