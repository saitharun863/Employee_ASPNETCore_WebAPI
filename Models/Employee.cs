using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeService.Models
{
    public class Employee
    {
        public int employeeId { get; set;}
        public string Name { get; set;} = string.Empty;
        public int Age {get; set;}
        public string Email {get; set;} = string.Empty;
    }
}