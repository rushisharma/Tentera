using System;
using System.Collections.Generic;

namespace tentera.data.Models;

public partial class Account
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long IcNum { get; set; }

    public long MobNum { get; set; }

    public string Email { get; set; } = null!;

    public int? Pin { get; set; }

    public bool? IsBiometric { get; set; }
}
