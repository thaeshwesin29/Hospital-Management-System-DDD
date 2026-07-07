using UserApp.Application.Common;
using UserApp.Domain.Appointments;

namespace UserApp.Application.Appointments.Interfaces;

public interface IAppointmentService : IBaseService<Appointment>
{
    Task<Appointment> CreateAppointmentAsync(string appointmentNo, Guid patientId, Guid doctorId,
        DateTime startTime, DateTime endTime, string visitType, string reason, decimal fee, Guid createdBy,
        DateTime? appointmentDate = null);

    Task CancelAppointmentAsync(Guid id, Guid updatedBy);
    Task CompleteAppointmentAsync(Guid id, Guid updatedBy);
    Task RescheduleAppointmentAsync(Guid id, DateTime startTime, DateTime endTime, Guid updatedBy);
    Task<string> GenerateAppointmentNoAsync();
}
