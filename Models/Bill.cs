using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Bill
{
    public Guid OpenId { get; set; }

    public int TableId { get; set; }

    public decimal Total { get; set; }

    public string BillType { get; set; } = null!;

    public int Adults { get; set; }

    public int Children { get; set; }

    public string? TaxName { get; set; }

    public DateTime ClosedOn { get; set; }

    public bool IsCancel { get; set; }

    public string? CancelWhy { get; set; }

    public string? CancelBy { get; set; }

    public DateTime? CancelOn { get; set; }

    public string? ClosedBy { get; set; }

    public virtual OpenTable Open { get; set; } = null!;

    public virtual ICollection<Pay> Pays { get; set; } = new List<Pay>();
}
