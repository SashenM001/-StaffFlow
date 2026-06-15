using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;

namespace StaffFlow.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DepartmentsController(IDepartmentService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(ApiResponse<IEnumerable<DepartmentDto>>.Ok(await service.GetAllAsync()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dept = await service.GetByIdAsync(id);
        return dept is null
            ? NotFound(ApiResponse<DepartmentDto>.Fail($"Department {id} not found."))
            : Ok(ApiResponse<DepartmentDto>.Ok(dept));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        var dept = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = dept.Id },
            ApiResponse<DepartmentDto>.Ok(dept, "Department created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDepartmentDto dto)
    {
        var dept = await service.UpdateAsync(id, dto);
        return dept is null
            ? NotFound(ApiResponse<DepartmentDto>.Fail($"Department {id} not found."))
            : Ok(ApiResponse<DepartmentDto>.Ok(dept, "Department updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);
        return deleted
            ? Ok(ApiResponse<bool>.Ok(true, "Department deleted."))
            : NotFound(ApiResponse<bool>.Fail($"Department {id} not found."));
    }
}
