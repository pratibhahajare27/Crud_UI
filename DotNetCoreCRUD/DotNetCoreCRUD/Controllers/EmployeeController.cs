using DotNetCoreCRUD.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotNetCoreCRUD.Controllers
{
  
    [ApiController]
    [Route("api/[controller]")]

    public class EmployeeController : ControllerBase
    {
        private readonly CRUDDBContext context;

        public EmployeeController(CRUDDBContext context)
        {
            this.context = context;
        }
        [HttpGet]
        //[Route("api/Employee/GetEmployee")]
        public async Task<ActionResult<List<Employee>>> GetEmployee()
        {
            var data = await context.Employees.ToListAsync();
            return Ok(data);
        }
        [HttpGet("{id}")]
        //[Route("api/Employee/GetEmployeeById")]
        public async Task<ActionResult<List<Employee>>> GetEmployeeById(int id)
        {
            var emp = await context.Employees.FindAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost]
        //[Route("api/Employee/CreateEmployee")]
        public async Task<ActionResult<List<Employee>>> CreateEmployee(Employee emp)
        {
            await context.Employees.AddAsync(emp);
            await context.SaveChangesAsync();
        
            return Ok(emp);
          
        }

        [HttpPut("{id}")]
       // [Route("api/Employee/UpdateEmployee")]
        public  async Task<ActionResult<Employee>> UpdateEmployee(int id, Employee emp)
        {
           
            if (id !=emp.EmployeeId)
            {
                return BadRequest();
            }
            context.Entry(emp).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(emp);
        }
        [HttpDelete("{id}")]
      //  [Route("api/Employee/DeleteEmployee")]
        public async Task<ActionResult<List<Employee>>> DeleteEmployee(int id)
        {
            var employee = await context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            context.Employees.Remove(employee);
            await context.SaveChangesAsync();
            return Ok();
        }


    }
}
