using System;
using System.Collections.Generic;

namespace TripBnotMoshe.Models;

public partial class User
{
    public string UserId { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int ClassNumber { get; set; }

    public string UserType { get; set; } = null!;
}
