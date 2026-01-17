using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Database
{
    public class EmpDbContext : DbContext
    {
        public EmpDbContext(DbContextOptions d) : base(d)
        {

        }

        // Tight Coupling by overriding when we dont know the IOC + DI concept. way-1 : same like MVC
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     optionsBuilder.UseSqlServer("Data Source=872b45dad6b7540;Initial Catalog=CoreEmployeeDB;Integrated Security=True;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");
        // }

        public DbSet<Employee> Employees { get; set; }
    }
}