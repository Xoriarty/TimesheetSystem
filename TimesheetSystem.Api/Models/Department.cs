using System;
using System.Collections.Generic;

namespace TimesheetSystem.Api.Models;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
