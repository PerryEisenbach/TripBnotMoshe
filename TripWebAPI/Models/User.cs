using System;
using System.Collections.Generic;

namespace TripWebAPI.Models;

public partial class User
{
    public string UserId { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int ClassNumber { get; set; }

    public string UserType { get; set; } = null!;

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();
}
