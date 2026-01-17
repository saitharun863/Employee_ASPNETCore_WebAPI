using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EmployeeService.Repository;
using EmployeeService.Models;

namespace EmployeeService.Controllers
{
    [ApiController]
    [Route("Employee")]
    public class EmployeeController : ControllerBase
    {
        // IEmployeeRepository ier = new EmployeeRepository();

        private IEmployeeRepository ier;
        public EmployeeController(IEmployeeRepository _ier)
        {
            ier = _ier;
        }

        //Now create the end point for get,post,put,delete. strongly recommended attribute routing
        [HttpGet]   // Http verbs or selector => HttpPost,HttpPut
        [Route("Fetch")]
        public IActionResult FetchEmployee()
        {
            var x = ier.getEmployeesRepo();
            return Ok(x);
        }

        [HttpGet]   // Http verbs or selector => HttpPost,HttpPut
        [Route("FetchById/{Id}")]
        public IActionResult FetchEmployeeById(int Id)
        {
            var x = ier.searchEmployeeRepo(Id);
            return Ok(x);
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult CreateEmployee([FromBody] Employee e)
        {
            ier.createEmployeeRepo(e);
            return Ok("Employee created successfully");
        }

        [HttpPut]
        [Route("Edit")]
        public IActionResult EditEmployee([FromBody] Employee e)
        {
            var i = ier.updateEmployeeRepo(e);
            if(i >= 0)
            {
                return Ok("Employee Updated Successfully!");
            }
            return BadRequest("Failed to Update!"); 
        }

        [HttpDelete]
        [Route("Delete/{Id}")]
        public IActionResult DeleteEmployee(int Id)
        {
            var i = ier.deleteEmployeeRepo(Id);
            if(i >= 0)
            {
                return Ok("Employee Deleted Successfully!");
            }
            return BadRequest("Failed to Delete!"); 
        }
    }
}