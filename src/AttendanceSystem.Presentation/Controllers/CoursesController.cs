using AttendanceSystem.Application.Common;
using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Features;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Presentation.Controllers;

/// <summary>
/// Courses endpoints.
/// </summary>
[Tags("Courses")]
[Authorize]
public sealed class CoursesController(ISender sender) : BaseApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null,
        [FromQuery] string sortBy = "CreatedAt", [FromQuery] bool desc = false, CancellationToken cancellationToken = default)
        => Ok(await Sender.Send(new GetCoursesQuery(new QueryParameters { PageNumber = pageNumber, PageSize = pageSize, Search = search, SortBy = sortBy, Desc = desc }), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetCourseByIdQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateCourseDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new CreateCourseCommand(request), cancellationToken));

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new UpdateCourseCommand(id, request), cancellationToken));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new DeleteCourseCommand(id), cancellationToken));
}
