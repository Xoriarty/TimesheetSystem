using System;
using System.Collections.Generic;

namespace TimesheetSystem.Api.Models;

public partial class TimesheetEntry
{
    public int Id { get; set; }

    public int TimesheetId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly Date { get; set; }

    public int HoursWorked { get; set; }

    public string? AbsenceMark { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Timesheet Timesheet { get; set; } = null!;
}
