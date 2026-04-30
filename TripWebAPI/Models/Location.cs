using System;
using System.Collections.Generic;

namespace TripWebAPI.Models;

public partial class Location
{
    public int LogId { get; set; } // Primary key

    public string EntityId { get; set; } = string.Empty; // Foreign key to User.UserId  או= null!;

    public int? LatDegrees { get; set; } // Nullable to handle potential missing data מאפשר שיהיה חסר מידע על המיקום 

    public int? LatMinutes { get; set; }

    public decimal? LatSeconds { get; set; }

    public int? LongDegrees { get; set; } 

    public int? LongMinutes { get; set; }

    public decimal? LongSeconds { get; set; }

    public DateTimeOffset RecordTime { get; set; }

    public virtual User Entity { get; set; } = null!;
}
