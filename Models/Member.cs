using System;
using System.Collections.Generic;

namespace CSI402.Model;

public partial class Member
{
    public string Code { get; set; } = null!;

    public string NameTh { get; set; } = null!;

    public string Contact { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public sbyte BirthMonth { get; set; }

    public string Password { get; set; } = null!;

    public bool Agree { get; set; }

    public DateTime CreatedOn { get; set; }

    public virtual ICollection<OpenTable> OpenTables { get; set; } = new List<OpenTable>();
}
