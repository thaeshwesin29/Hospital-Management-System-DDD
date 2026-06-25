using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Patients.Interfaces;
using UserApp.Domain.Patients;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

public class PatientController : BaseController<Patient, PatientViewModel>
{
    public PatientController(IPatientService service, IMapper mapper)
        : base(service, mapper, "Patient") // ✅ ADD THIS
    {
    }
}