using System;
using System.Collections.Generic;

namespace emps.Models;

public partial class GradeMaster
{
    public string GradeCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int MinSalary { get; set; }

    public int MaxSalary { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
