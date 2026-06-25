using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Doctors.Interfaces;
using UserApp.Domain.Doctors;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorApiController : BaseApiController<Doctor, DoctorViewModel>
{
    public DoctorApiController(IDoctorService service, IMapper mapper) : base(service, mapper)
    {
    }
}
