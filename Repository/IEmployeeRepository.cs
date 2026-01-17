using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;

namespace EmployeeService.Repository
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> getEmployeesRepo();

        int createEmployeeRepo(Employee e);

        int updateEmployeeRepo(Employee e);

        int deleteEmployeeRepo(int Id);

        Employee searchEmployeeRepo(int Id);
    }
}