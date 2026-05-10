using AttendanceSystem.Application.Common;
using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Features;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Presentation.Controllers;

/// <summary>
/// Sessions endpoints.
/// </summary>
[Tags("Sessions")]
[Authorize]
public sealed class SessionsController(ISender sender) : BaseApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid? courseId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null, [FromQuery] string sortBy = "StartTime", [FromQuery] bool desc = false,
        CancellationToken cancellationToken = default)
        => Ok(await Sender.Send(new GetSessionsQuery(new QueryParameters { PageNumber = pageNumber, PageSize = pageSize, Search = search, SortBy = sortBy, Desc = desc }, courseId), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetSessionByIdQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateSessionDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new CreateSessionCommand(request), cancellationToken));

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSessionDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new UpdateSessionCommand(id, request), cancellationToken));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new DeleteSessionCommand(id), cancellationToken));

    [HttpGet("{id:guid}/qr")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetQr(Guid id, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new GetSessionQrQuery(id), cancellationToken));

    [HttpPost("{id:guid}/regenerate-qr")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RegenerateQr(Guid id, [FromQuery] int qrExpiryMinutes = 30, CancellationToken cancellationToken = default)
        => Ok(await Sender.Send(new RegenerateSessionQrCommand(id, qrExpiryMinutes), cancellationToken));
}
