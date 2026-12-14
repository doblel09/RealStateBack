using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RealStateApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        private IMediator _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();
        protected IEnumerable<string> CurrentUserRoles => User?.Claims.Where(c=> c.Type == ClaimTypes.Role).Select(c=> c.Value) ?? Enumerable.Empty<string>() ;
        protected string? CurrentUserId => User?.FindFirst("uid")?.Value;
    }
}
