using UserApp.Application.Common;
using UserApp.Domain.Patients;
using UserApp.Application.Patients.Interfaces;

namespace UserApp.Application.Patients;

public class PatientService : BaseService<Patient>, IPatientService
{
    public PatientService(IPatientRepository repo) : base(repo)
    {
    }
}
