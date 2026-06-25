using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Patients.Interfaces;
using UserApp.Domain.Patients;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientApiController : BaseApiController<Patient, PatientViewModel>
{
    public PatientApiController(IPatientService service, IMapper mapper) : base(service, mapper)
    {
    }
}
