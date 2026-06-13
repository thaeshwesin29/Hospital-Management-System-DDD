using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Profiles.Interfaces;
using UserApp.Web.ViewModels;

// ✅ FIX: Alias to avoid conflict
using DomainProfile = UserApp.Domain.Profiles.Profile;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileApiController : BaseApiController<DomainProfile, ProfileViewModel>
{
    public ProfileApiController(IProfileService service, IMapper mapper)
        : base(service, mapper)
    {
    }
}