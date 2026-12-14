using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RealStateApp.Infrastructure.Identity.Entities;

namespace RealStateApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        private IMediator _mediator;
        protected IMediator Mediator => _mediator ?? HttpContext.RequestServices.GetService<IMediator>();
        protected IEnumerable<string> CurrentUserRoles => User?.Claims.Where(c=> c.Type == ClaimTypes.Role).Select(c=> c.Value) ?? Enumerable.Empty<string>() ;

    }
}
