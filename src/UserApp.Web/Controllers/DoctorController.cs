using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Doctors.Interfaces;
using UserApp.Domain.Doctors;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

public class DoctorController : BaseController<Doctor, DoctorViewModel>
{
    public DoctorController(IDoctorService service, IMapper mapper) : base(service, mapper, "Doctor")
    {
    }
}
