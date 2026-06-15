using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;

namespace StaffFlow.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class LeaveRequestsController(ILeaveRequestService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAll() =>
        Ok(ApiResponse<IEnumerable<LeaveRequestDto>>.Ok(await service.GetAllAsync()));

    [HttpGet("pending")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetPending() =>
        Ok(ApiResponse<IEnumerable<LeaveRequestDto>>.Ok(await service.GetPendingAsync()));

    [HttpGet("my")]
    public async Task<IActionResult> GetMine()
    {
        var employeeId = GetEmployeeId();
        var requests = await service.GetByEmployeeAsync(employeeId);
        return Ok(ApiResponse<IEnumerable<LeaveRequestDto>>.Ok(requests));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await service.GetByIdAsync(id);
        return request is null
            ? NotFound(ApiResponse<LeaveRequestDto>.Fail($"Leave request {id} not found."))
            : Ok(ApiResponse<LeaveRequestDto>.Ok(request));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLeaveRequestDto dto)
    {
        var employeeId = GetEmployeeId();
        var request = await service.CreateAsync(employeeId, dto);
        return CreatedAtAction(nameof(GetById), new { id = request.Id },
            ApiResponse<LeaveRequestDto>.Ok(request, "Leave request submitted."));
    }

    [HttpPut("{id:int}/review")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Review(int id, [FromBody] ReviewLeaveRequestDto dto)
    {
        var reviewerId = GetEmployeeId();
        var request = await service.ReviewAsync(id, reviewerId, dto);
        return request is null
            ? BadRequest(ApiResponse<LeaveRequestDto>.Fail("Cannot review this request."))
            : Ok(ApiResponse<LeaveRequestDto>.Ok(request, "Leave request reviewed."));
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var employeeId = GetEmployeeId();
        var cancelled = await service.CancelAsync(id, employeeId);
        return cancelled
            ? Ok(ApiResponse<bool>.Ok(true, "Leave request cancelled."))
            : BadRequest(ApiResponse<bool>.Fail("Cannot cancel this request."));
    }

    private int GetEmployeeId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
