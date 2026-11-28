using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Queue
{
    public int Id { get; set; }

    public string NameTh { get; set; } = null!;

    public int Adults { get; set; }

    public int Children { get; set; }

    public DateTime JoinedOn { get; set; }
}
