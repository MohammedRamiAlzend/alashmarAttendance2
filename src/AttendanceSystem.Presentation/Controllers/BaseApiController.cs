using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Presentation.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseApiController(ISender sender) : ControllerBase
{
    protected ISender Sender { get; } = sender;
}
