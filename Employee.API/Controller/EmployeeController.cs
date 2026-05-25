using AutoMapper;
using Employee.DAL.DTOs;
using Employee.DAL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service, IMapper mapper)
    {
        _service = service;
    }

    [HttpGet("GetEmployee")]
    public async Task<IActionResult> GetEmployee([FromQuery] int? id)
    {
        var result = await _service.GetEmployee(id);
        if(result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost("CreateEmployee")]
    public async Task<IActionResult> CreateEmployee(EmployeeCreateDTO emp)
    {
        await _service.CreateEmployee(emp);
        return Ok("Employee Created");
    }

    [HttpPut("UpdateEmployee")]
    public async Task<IActionResult> UpdateEmployee(EmployeeUpdateDTO emp)
    {
        await _service.UpdateEmployee(emp);
        return Ok("Employee Updated");
    }

    [HttpDelete("DeleteEmployee/{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        await _service.DeleteEmployee(id);
        return Ok("Employee Deleted");
    }
}