using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Permissions.Interfaces;
using UserApp.Domain.Permissions;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PermissonApiController : BaseApiController<Permission, PermissionViewModel>
{
    public PermissonApiController(IPermissionService service, IMapper mapper) : base(service, mapper)
    {
    }
}
