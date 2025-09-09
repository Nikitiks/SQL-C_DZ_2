using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL_C_DZ_2
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Rating { get; set; }
        public int Year { get; set; }

        public Group( string name, int rating, int year)
        {
            
            Name = name;
            Rating = rating;
            Year = year;
        }

        public Group()
        {
            
        }
    }

    public class Department
    {
        public int Id { get; set; }
        public decimal Financing { get; set; }
        public string Name { get; set; } = null!;

        public Department( decimal financing, string name)
        {
            
            Financing = financing;
            Name = name;
        }
        public Department()
        {
            
        }
    }

    public class Faculty
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public Faculty(string name)
        {
            
            Name = name;
        }
        public Faculty()
        {
            
        }
    }

    public class Teacher
    {
        public int Id { get; set; }
        public DateOnly EmploymentDate { get; set; }
        public string Name { get; set; } = null!;
        public decimal Premium { get; set; }
        public decimal Salary { get; set; }
        public string Surname { get; set; } = null!;

        public Teacher(DateOnly employmentDate, string name, decimal premium, decimal salary, string surname)
        {
            
            EmploymentDate = employmentDate;
            Name = name;
            Premium = premium;
            Salary = salary;
            Surname = surname;
        }
        public Teacher()
        {
            
        }
    }
}
