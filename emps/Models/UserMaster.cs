using System;
using System.Collections.Generic;

namespace emps.Models;

public partial class UserMaster
{
    public string UserId { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public string UserType { get; set; } = null!;
}
