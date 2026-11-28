using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Staff
{
    public int Id { get; set; }

    public string NameTh { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool? Active { get; set; }
}
