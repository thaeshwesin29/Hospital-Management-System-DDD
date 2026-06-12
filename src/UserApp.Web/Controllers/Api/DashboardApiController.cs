using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Dashboards.Interfaces;
using UserApp.Domain.Dashboards;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardApiController : BaseApiController<Dashboard, DashboardViewModel>
{
    public DashboardApiController(IDashboardService service, IMapper mapper) : base(service, mapper)
    {
    }
}
