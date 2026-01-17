using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;
using EmployeeService.Database;

namespace EmployeeService.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private EmpDbContext edb;
        public EmployeeRepository(EmpDbContext context)
        {
            edb = context;
        }

        IEnumerable<Employee> IEmployeeRepository.getEmployeesRepo()
        {
            return edb.Employees.ToList();
        }

        int IEmployeeRepository.createEmployeeRepo(Employee e)
        {
            edb.Employees.Add(e);
            return edb.SaveChanges();
        }

        int IEmployeeRepository.updateEmployeeRepo(Employee e)
        {
            var existingEmployee = edb.Employees.Find(e.employeeId);
            if (existingEmployee != null)
            {
                // Manually assign properties
                existingEmployee.Name = e.Name;
                existingEmployee.Age = e.Age;
                existingEmployee.Email = e.Email;
                return edb.SaveChanges();
            }
            return 0;
        }

        int IEmployeeRepository.deleteEmployeeRepo(int Id)
        {
            var existingEmployee = edb.Employees.Find(Id);
            if (existingEmployee != null)
            {
                edb.Employees.Remove(existingEmployee);
                return edb.SaveChanges();
            }
            return 0;
        }

        Employee IEmployeeRepository.searchEmployeeRepo(int Id)
        {
            // return edb.Employees.Where(u => u.employeeId == Id).First();
            return edb.Employees.Find(Id);
        }
    }
}