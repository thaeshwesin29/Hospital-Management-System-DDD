using UserApp.Application.Common;
using UserApp.Domain.Doctors;
using UserApp.Application.Doctors.Interfaces;

namespace UserApp.Application.Doctors;

public class DoctorService : BaseService<Doctor>, IDoctorService
{
    public DoctorService(IDoctorRepository repo) : base(repo)
    {
    }
}
