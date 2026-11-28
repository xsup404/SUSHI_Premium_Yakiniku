using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class ShopTable
{
    public int Id { get; set; }

    public Guid? OpenId { get; set; }

    public virtual ICollection<CallStaff> CallStaffs { get; set; } = new List<CallStaff>();

    public virtual OpenTable? Open { get; set; }

    public virtual ICollection<OpenTable> OpenTables { get; set; } = new List<OpenTable>();

    public virtual ICollection<ToKitchen> ToKitchens { get; set; } = new List<ToKitchen>();
}
