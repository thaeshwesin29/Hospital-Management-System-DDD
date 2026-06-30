using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Appointments.Interfaces;
using UserApp.Domain.Appointments;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentApiController : BaseApiController<Appointment, AppointmentViewModel>
{
    public AppointmentApiController(IAppointmentService service, IMapper mapper) : base(service, mapper)
    {
    }
}
