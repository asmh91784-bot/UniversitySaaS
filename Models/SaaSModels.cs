using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace UniversitySaaS.Models
{
    public class Tenant
    {
        [Key]
        public int TenantId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [Required, StringLength(50)]
        public string Code { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class User
    {
        [Key]
        public int UserId { get; set; }

        public int? TenantId { get; set; }

        [Required, StringLength(120)]
        public string FullName { get; set; }

        [Required, StringLength(150)]
        public string Email { get; set; }

        [Required, StringLength(255)]
        public string PasswordHash { get; set; }

        [Required, StringLength(50)]
        public string Role { get; set; }

        public bool IsActive { get; set; } = true;

        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; }
    }

    public class College
    {
        [Key]
        public int CollegeId { get; set; }

        public int TenantId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [Required, StringLength(30)]
        public string Code { get; set; }

        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; }
    }

    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        public int TenantId { get; set; }

        public int CollegeId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; }

        [ForeignKey("CollegeId")]
        public virtual College College { get; set; }
    }

    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        public int TenantId { get; set; }

        public int DepartmentId { get; set; }

        [Required, StringLength(50)]
        public string StudentNumber { get; set; }

        [Required, StringLength(150)]
        public string FullName { get; set; }

        [StringLength(150)]
        public string Email { get; set; }

        public int EnrollmentYear { get; set; }

        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; }

        [ForeignKey("DepartmentId")]
        public virtual Department Department { get; set; }
    }

    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        public int TenantId { get; set; }

        public int DepartmentId { get; set; }

        [Required, StringLength(30)]
        public string Code { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        public int CreditHours { get; set; }

        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; }

        [ForeignKey("DepartmentId")]
        public virtual Department Department { get; set; }
    }

    public class UniversitySaaSContext : DbContext
    {
        public UniversitySaaSContext() : base("name=UniversitySaaSContext") { }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.ManyToManyCascadeDeleteConvention>();
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<College> Colleges { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}