using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Food
{
    public int Id { get; set; }

    public string NameTh { get; set; } = null!;

    public string NameEn { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string DescriptionTh { get; set; } = null!;

    public int? BuffetFrom { get; set; }

    public decimal SinglePrice { get; set; }

    public string ImageUrl { get; set; } = null!;

    public bool IsA5Wagyu { get; set; }

    public bool IsFree { get; set; }

    public bool IsDrink { get; set; }

    public bool IsEmpty { get; set; }

    public bool IsStop { get; set; }

    public virtual ICollection<OrderFood> OrderFoods { get; set; } = new List<OrderFood>();
}
