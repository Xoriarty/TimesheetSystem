using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TimesheetSystem.Api.Models;

public partial class Notification
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Text { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
    [JsonIgnore]
    [ValidateNever]
    public virtual User User { get; set; } = null!;
}
