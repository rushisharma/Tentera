using System;
using System.Collections.Generic;

namespace tentera.data.Models;

public partial class MobileValidate
{
    public long Id { get; set; }

    public long MobNum { get; set; }

    public int? Otp { get; set; }

    public long ValidTill { get; set; }
}
