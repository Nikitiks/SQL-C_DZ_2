using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL_C_DZ_2
{
    public class DbAcademyContext : DbContext
    {

        public DbSet<Group> Groups { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculteties { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-EAQLDKO\\SQLEXPRESS;Database=AcademyInC;TrustServerCertificate=true;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new GroupConfig());
        }
    }

    public class GroupConfig : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> tb)
        {
            tb.Property(p => p.Id).HasColumnName("Products_Id");

            tb.Property(p => p.Name).IsUnicode().IsRequired().HasColumnName("Products_Name").HasMaxLength(10);

            tb.Property(p => p.Rating).IsRequired().HasColumnName("Products_Rating");

            tb.Property(p => p.Year).IsRequired().HasColumnName("Products_Year");

            tb.ToTable(t => t.HasCheckConstraint("CK_Products_Name", "LEN(Products_Name)>0"));

            tb.ToTable(t => t.HasCheckConstraint("CK_Products_Rating", "Products_Rating BETWEEN 0 AND 5"));
        }
    }

    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> tb)
        {
            tb.Property(d => d.Id).HasColumnName("Departments_Id");
            tb.Property(d => d.Financing).HasDefaultValue(0).HasColumnType("money").HasColumnName("Departments_Financing");
            tb.Property(d => d.Name).IsUnicode().IsRequired().HasColumnName("Departments_Name").HasMaxLength(100);

            tb.ToTable(t => t.HasCheckConstraint("CK_Departments_Financing", "Departments_Financing >= 0"));
            tb.ToTable(t => t.HasCheckConstraint("CK_Departments_Name", "LEN(Departments_Name)>0"));
        }
    }

    public class FacultyConfig : IEntityTypeConfiguration<Faculty>
    {
        public void Configure(EntityTypeBuilder<Faculty> tb)
        {
            tb.Property(f => f.Id).HasColumnName("Faculties_Id");
            tb.Property(f => f.Name).IsUnicode().IsRequired().HasColumnName("Faculties_Name").HasMaxLength(100);

            tb.ToTable(t => t.HasCheckConstraint("CK_Faculties_Name", "LEN(Faculties_Name)>0"));
        }
    }

    public class TeacherConfig : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> tb)
        {
            tb.Property(t => t.Id).HasColumnName("Teachers_Id");
            tb.Property(t => t.EmploymentDate).IsRequired().HasColumnType("date").HasColumnName("Teachers_EmploymentDate");
            tb.Property(t => t.Name).IsRequired().HasColumnName("Teachers_Name");
            tb.Property(t => t.Premium).IsRequired().HasDefaultValue(0).HasColumnType("money").HasColumnName("Teacher_Premium");
            tb.Property(t => t.Salary).IsRequired().HasColumnType("money").HasColumnName("Teacher_Salary");
            tb.Property(t => t.Surname).IsRequired().HasColumnName("Teachers_Surname");

            tb.ToTable(t => t.HasCheckConstraint("CK_Teachers_EmploymentDate", "Teachers_EmploymentDate > '1990-01-01' "));
            tb.ToTable(t => t.HasCheckConstraint("CK_Teachers_Name", "LEN(Teachers_Name) > 0 "));
            tb.ToTable(t => t.HasCheckConstraint("CK_Teachers_Premium", "Teachers_Premium > 0 "));
            tb.ToTable(t => t.HasCheckConstraint("CK_Teachers_Surname", "LEN(Teachers_Surname) > 0 "));
        }
    }
}
