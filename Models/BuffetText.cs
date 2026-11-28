using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class BuffetText
{
    public int Id { get; set; }

    public int TierPrice { get; set; }

    public int SortNo { get; set; }

    public string PerkTh { get; set; } = null!;

    public virtual Buffet TierPriceNavigation { get; set; } = null!;
}
