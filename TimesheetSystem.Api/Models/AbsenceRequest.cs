using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TimesheetSystem.Api.Models;

public partial class AbsenceRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int AbsenceTypeId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string Status { get; set; } = null!;

    public string? Comment { get; set; }

    public int? ApproverId { get; set; }

    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    [ValidateNever]
    public virtual AbsenceType AbsenceType { get; set; } = null!;

    [JsonIgnore]
    [ValidateNever]
    public virtual User? Approver { get; set; }

    [JsonIgnore]
    [ValidateNever]
    public virtual Employee Employee { get; set; } = null!;
}
