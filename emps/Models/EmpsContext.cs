using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace emps.Models;

public partial class EmpsContext : DbContext
{
    public EmpsContext()
    {
    }

    public EmpsContext(DbContextOptions<EmpsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<GradeMaster> GradeMasters { get; set; }

    public virtual DbSet<UserMaster> UserMasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=INBLRVM26590142;Database=emps;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__Departme__72ABC12C1DF751AC");

            entity.ToTable("Department");

            entity.Property(e => e.DeptId)
                .ValueGeneratedNever()
                .HasColumnName("Dept_ID");
            entity.Property(e => e.DeptName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Dept_Name");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK__Employee__2623598BE4AA82FD");

            entity.ToTable("Employee");

            entity.Property(e => e.EmpId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("Emp_ID");
            entity.Property(e => e.EmpBasic).HasColumnName("Emp_Basic");
            entity.Property(e => e.EmpContactNum)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("Emp_Contact_Num");
            entity.Property(e => e.EmpDateOfBirth).HasColumnName("Emp_Date_of_Birth");
            entity.Property(e => e.EmpDateOfJoining).HasColumnName("Emp_Date_of_Joining");
            entity.Property(e => e.EmpDeptId).HasColumnName("Emp_Dept_ID");
            entity.Property(e => e.EmpDesignation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Designation");
            entity.Property(e => e.EmpFirstName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("Emp_First_Name");
            entity.Property(e => e.EmpGender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("Emp_Gender");
            entity.Property(e => e.EmpGrade)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("Emp_Grade");
            entity.Property(e => e.EmpHomeAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Emp_Home_Address");
            entity.Property(e => e.EmpLastName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("Emp_Last_Name");
            entity.Property(e => e.EmpMaritalStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("Emp_Marital_Status");

            entity.HasOne(d => d.EmpDept).WithMany(p => p.Employees)
                .HasForeignKey(d => d.EmpDeptId)
                .HasConstraintName("FK_Emp_Dept");

            entity.HasOne(d => d.EmpGradeNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.EmpGrade)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Emp_Grade");
        });

        modelBuilder.Entity<GradeMaster>(entity =>
        {
            entity.HasKey(e => e.GradeCode).HasName("PK__Grade_Ma__B0442F21A2B154D0");

            entity.ToTable("Grade_Master");

            entity.Property(e => e.GradeCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("Grade_Code");
            entity.Property(e => e.Description)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaxSalary).HasColumnName("Max_Salary");
            entity.Property(e => e.MinSalary).HasColumnName("Min_Salary");
        });

        modelBuilder.Entity<UserMaster>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User_Mas__1788CCAC3BB4BF7D");

            entity.ToTable("User_Master");

            entity.Property(e => e.UserId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("UserID");
            entity.Property(e => e.UserName)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.UserPassword)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserType)
                .HasMaxLength(2)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
