using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;

namespace StaffFlow.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class EmployeesController(IEmployeeService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await service.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<EmployeeDto>>.Ok(employees));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await service.GetByIdAsync(id);
        return employee is null
            ? NotFound(ApiResponse<EmployeeDto>.Fail($"Employee {id} not found."))
            : Ok(ApiResponse<EmployeeDto>.Ok(employee));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var employee = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id },
            ApiResponse<EmployeeDto>.Ok(employee, "Employee created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var employee = await service.UpdateAsync(id, dto);
        return employee is null
            ? NotFound(ApiResponse<EmployeeDto>.Fail($"Employee {id} not found."))
            : Ok(ApiResponse<EmployeeDto>.Ok(employee, "Employee updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);
        return deleted
            ? Ok(ApiResponse<bool>.Ok(true, "Employee deleted."))
            : NotFound(ApiResponse<bool>.Fail($"Employee {id} not found."));
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentEmployee()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var employeeId))
            return Unauthorized();

        var employee = await service.GetByIdAsync(employeeId);
        return employee is null
            ? NotFound()
            : Ok(ApiResponse<EmployeeDto>.Ok(employee));
    }
}
