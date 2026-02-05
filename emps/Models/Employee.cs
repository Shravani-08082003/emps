using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace emps.Models;

public partial class Employee
{
    
    public string EmpId { get; set; } = null!;

    public string EmpFirstName { get; set; } = null!;

    public string? EmpLastName { get; set; }

    public DateOnly EmpDateOfBirth { get; set; }

    public DateOnly EmpDateOfJoining { get; set; }

    public int? EmpDeptId { get; set; }

    public string EmpGrade { get; set; } = null!;

    public string? EmpDesignation { get; set; }

    public int EmpBasic { get; set; }

    public string EmpGender { get; set; } = null!;

    public string EmpMaritalStatus { get; set; } = null!;

    public string? EmpHomeAddress { get; set; }

    public string? EmpContactNum { get; set; }

    public virtual Department? EmpDept { get; set; }

    public virtual GradeMaster EmpGradeNavigation { get; set; } = null!;
}
