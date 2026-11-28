using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Setting
{
    public int Id { get; set; }

    public int SitMinutes { get; set; }

    public int StopOrderAt { get; set; }

    public decimal ServiceFee { get; set; }

    public decimal Vat { get; set; }

    public string BossCode { get; set; } = null!;
}
