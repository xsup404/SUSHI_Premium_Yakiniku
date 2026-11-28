using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class OrderFood
{
    public int LineId { get; set; }

    public Guid OpenId { get; set; }

    public int? KitchenId { get; set; }

    public int FoodId { get; set; }

    public string NameTh { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal PriceEach { get; set; }

    public string Station { get; set; } = null!;

    public string FoodStatus { get; set; } = null!;

    public bool IsFree { get; set; }

    public bool IsDrink { get; set; }

    public string? BonusNoteTh { get; set; }

    public string? Note { get; set; }

    public virtual Food Food { get; set; } = null!;

    public virtual ToKitchen? Kitchen { get; set; }

    public virtual OpenTable Open { get; set; } = null!;
}
