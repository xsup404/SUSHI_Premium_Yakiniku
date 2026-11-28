using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Promo
{
    public int Id { get; set; }

    public string BadgeTh { get; set; } = null!;

    public string TitleTh { get; set; } = null!;

    public string ConditionTh { get; set; } = null!;

    public string Icon { get; set; } = null!;

    public bool? Active { get; set; }
}
