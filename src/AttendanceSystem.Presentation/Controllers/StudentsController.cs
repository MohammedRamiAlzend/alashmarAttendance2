using AttendanceSystem.Application.Common;
using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Features;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Presentation.Controllers;

/// <summary>
/// Students endpoints.
/// </summary>
[Tags("Students")]
[Authorize(Policy = "AdminOnly")]
public sealed class StudentsController(ISender sender) : BaseApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null,
        [FromQuery] string sortBy = "UserName", [FromQuery] bool desc = false, CancellationToken cancellationToken = default)
        => Ok(await Sender.Send(new GetStudentsQuery(new QueryParameters { PageNumber = pageNumber, PageSize = pageSize, Search = search, SortBy = sortBy, Desc = desc }), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetStudentByIdQuery(id), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new CreateStudentCommand(request), cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new UpdateStudentCommand(id, request), cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new DeleteStudentCommand(id), cancellationToken));
}
