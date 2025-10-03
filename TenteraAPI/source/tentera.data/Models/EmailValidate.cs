using System;
using System.Collections.Generic;

namespace tentera.data.Models;

public partial class EmailValidate
{
    public long Id { get; set; }

    public string Email { get; set; } = null!;

    public int? Otp { get; set; }

    public long ValidTill { get; set; }
}
