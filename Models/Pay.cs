using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Pay
{
    public int Id { get; set; }

    public Guid OpenId { get; set; }

    public string Method { get; set; } = null!;

    public decimal Amount { get; set; }

    public virtual Bill Open { get; set; } = null!;
}
