using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class ToKitchen
{
    public int Id { get; set; }

    public int TableId { get; set; }

    public Guid OpenId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public DateTime? StartCook { get; set; }

    public virtual OpenTable Open { get; set; } = null!;

    public virtual ICollection<OrderFood> OrderFoods { get; set; } = new List<OrderFood>();

    public virtual ShopTable Table { get; set; } = null!;
}
