using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class OpenTable
{
    public Guid Id { get; set; }

    public int TableId { get; set; }

    public string SitType { get; set; } = null!;

    public int? BuffetPrice { get; set; }

    public int Adults { get; set; }

    public int Children { get; set; }

    public DateTime StartedAt { get; set; }

    public int SitMinutes { get; set; }

    public int MoreMinutes { get; set; }

    public int StopOrderAt { get; set; }

    public string QrCode { get; set; } = null!;

    public bool AskBill { get; set; }

    public bool BirthdayDiscount { get; set; }

    public bool Run5kmDiscount { get; set; }

    public string? MemberCode { get; set; }

    public virtual Bill? Bill { get; set; }

    public virtual Buffet? BuffetPriceNavigation { get; set; }

    public virtual Member? MemberCodeNavigation { get; set; }

    public virtual ICollection<OrderFood> OrderFoods { get; set; } = new List<OrderFood>();

    public virtual ICollection<ShopTable> ShopTables { get; set; } = new List<ShopTable>();

    public virtual ShopTable Table { get; set; } = null!;

    public virtual ICollection<ToKitchen> ToKitchens { get; set; } = new List<ToKitchen>();
}
