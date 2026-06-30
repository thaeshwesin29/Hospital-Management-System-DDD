using UserApp.Application.Common;
using UserApp.Domain.Appointments;
using UserApp.Application.Appointments.Interfaces;

namespace UserApp.Application.Appointments;

public class AppointmentService : BaseService<Appointment>, IAppointmentService
{
    public AppointmentService(IAppointmentRepository repo) : base(repo)
    {
    }
}
