using System;
using System.Collections.Generic;

namespace TimesheetSystem.Api.Models;

public partial class AbsenceType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AbsenceRequest> AbsenceRequests { get; set; } = new List<AbsenceRequest>();
}
