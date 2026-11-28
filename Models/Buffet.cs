using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Buffet
{
    public int Price { get; set; }

    public string Code { get; set; } = null!;

    public string NameTh { get; set; } = null!;

    public string NameEn { get; set; } = null!;

    public string HeadlineTh { get; set; } = null!;

    public virtual ICollection<BuffetText> BuffetTexts { get; set; } = new List<BuffetText>();

    public virtual ICollection<OpenTable> OpenTables { get; set; } = new List<OpenTable>();
}
