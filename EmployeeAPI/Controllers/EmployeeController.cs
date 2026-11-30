using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Models;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee>employees=new ()
        {
            new Employee
            {
                Id=1,
                Name="Ananya",
                Department="IT",
                Designation="Developer",
                Salary=123980
            },
            new Employee
            {
                Id=1,
                Name="Ananya",
                Department="IT",
                Designation="Developer",
                Salary=123980
            },
            new Employee
            {
                Id=1,
                Name="Ananya",
                Department="IT",
                Designation="Developer",
                Salary=123980
            }
        };
        [HttpGet]
        public ActionResult<List<Employee>>GetEmployees(){
            return Ok(employees);
        }
        [HttpGet("id")]
        public ActionResult<List<Employee>>GetEmployeeById(int id){
            var employee=employees.FirstOrDefault(t=>t.Id==id);
            if(employee==null){
                return NotFound("Employee Not Found");
            }
            return Ok(employee);
        }
    }
}
//https://github.com/Ananya0826Singh/EmployeeManagement.git