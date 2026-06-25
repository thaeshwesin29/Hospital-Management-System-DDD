using AutoMapper;
using UserApp.Domain.Patients;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Mappings;

public class PatientProfile : Profile
{
    public PatientProfile()
    {
        CreateMap<Patient, PatientViewModel>();
        CreateMap<PatientViewModel, Patient>();
    }
}