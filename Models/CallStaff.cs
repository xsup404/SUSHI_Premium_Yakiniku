using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class CallStaff
{
    public int Id { get; set; }

    public int TableId { get; set; }

    public string MessageTh { get; set; } = null!;

    public DateTime CalledOn { get; set; }

    public bool Done { get; set; }

    public virtual ShopTable Table { get; set; } = null!;
}
