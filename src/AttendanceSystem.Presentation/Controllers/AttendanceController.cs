using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Features;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AttendanceSystem.Presentation.Controllers;

/// <summary>
/// Attendance endpoints.
/// </summary>
[Tags("Attendance")]
[Authorize]
public sealed class AttendanceController(ISender sender) : BaseApiController(sender)
{
    [HttpPost("scan")]
    [Authorize(Policy = "StudentOnly")]
    public async Task<IActionResult> Scan([FromBody] AttendanceScanRequestDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new ScanAttendanceCommand(request), cancellationToken));

    [HttpGet("session/{sessionId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetBySession(Guid sessionId, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetAttendanceBySessionQuery(sessionId), cancellationToken));

    [HttpGet("student/{studentId:guid}")]
    public async Task<IActionResult> GetByStudent(Guid studentId, CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole("Admin");
        if (!isAdmin && currentUserId != studentId.ToString()) return Forbid();
        return Ok(await Sender.Send(new GetAttendanceByStudentQuery(studentId), cancellationToken));
    }
}
