using UserApp.Application.Common;
using UserApp.Domain.Appointments;
using UserApp.Application.Appointments.Interfaces;

namespace UserApp.Application.Appointments;

public class AppointmentService : BaseService<Appointment>, IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepo;

    public AppointmentService(IAppointmentRepository repo) : base(repo)
    {
        _appointmentRepo = repo;
    }

    public async Task<Appointment> CreateAppointmentAsync(string appointmentNo, Guid patientId, Guid doctorId,
        DateTime startTime, DateTime endTime, string visitType, string reason, decimal fee, Guid createdBy,
        DateTime? appointmentDate = null)
    {
        var appointment = Appointment.Create(
            appointmentNo, patientId, doctorId, startTime, endTime, visitType, reason, fee, createdBy, appointmentDate);

        await _appointmentRepo.AddAsync(appointment);
        await _appointmentRepo.SaveChangesAsync();

        return appointment;
    }

    public async Task CancelAppointmentAsync(Guid id, Guid updatedBy)
    {
        var appointment = await _appointmentRepo.GetByIdAsync(id);
        if (appointment == null)
            throw new InvalidOperationException("Appointment not found");

        appointment.Cancel(updatedBy);
        await _appointmentRepo.SaveChangesAsync();
    }

    public async Task CompleteAppointmentAsync(Guid id, Guid updatedBy)
    {
        var appointment = await _appointmentRepo.GetByIdAsync(id);
        if (appointment == null)
            throw new InvalidOperationException("Appointment not found");

        appointment.Complete(updatedBy);
        await _appointmentRepo.SaveChangesAsync();
    }

    public async Task RescheduleAppointmentAsync(Guid id, DateTime startTime, DateTime endTime, Guid updatedBy)
    {
        var appointment = await _appointmentRepo.GetByIdAsync(id);
        if (appointment == null)
            throw new InvalidOperationException("Appointment not found");

        appointment.Reschedule(startTime, endTime, updatedBy);
        await _appointmentRepo.SaveChangesAsync();
    }

    public async Task<string> GenerateAppointmentNoAsync()
    {
        var count = await _appointmentRepo.CountAsync();
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        return $"APT-{datePart}-{(count + 1):D4}";
    }
}
