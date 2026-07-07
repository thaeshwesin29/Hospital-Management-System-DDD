using UserApp.Domain.Common;

namespace UserApp.Domain.Appointments;

public class Appointment : Entity<Guid>, IAggregateRoot
{
    public string AppointmentNo { get; private set; } = string.Empty;
    public Guid PatientId { get; private set; }
    public Guid DoctorId { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime EndTime { get; private set; }
    public string Status { get; private set; } = "Pending";
    public string VisitType { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public decimal Fee { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime AppointmentDate { get; private set; }
    public Guid CreatedBy { get; private set; }
    public Guid UpdatedBy { get; private set; }

    private Appointment() { }

    public static Appointment Create(
        string appointmentNo,
        Guid patientId,
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        string visitType,
        string reason,
        decimal fee,
        Guid createdBy,
        DateTime? appointmentDate = null)
    {
        if (string.IsNullOrWhiteSpace(appointmentNo))
            throw new ArgumentException("Appointment number is required");
        if (patientId == Guid.Empty)
            throw new ArgumentException("Patient is required");
        if (doctorId == Guid.Empty)
            throw new ArgumentException("Doctor is required");
        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time");
        if (fee < 0)
            throw new ArgumentException("Fee cannot be negative");

        return new Appointment
        {
            Id = Guid.NewGuid(),
            AppointmentNo = appointmentNo.Trim(),
            PatientId = patientId,
            DoctorId = doctorId,
            StartTime = startTime,
            EndTime = endTime,
            AppointmentDate = appointmentDate ?? startTime.Date,
            VisitType = visitType.Trim(),
            Reason = reason.Trim(),
            Fee = fee,
            IsActive = true,
            Status = "Pending",
            CreatedBy = createdBy,
            UpdatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Reschedule(DateTime startTime, DateTime endTime, Guid updatedBy)
    {
        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time");
        StartTime = startTime;
        EndTime = endTime;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel(Guid updatedBy)
    {
        Status = "Cancelled";
        IsActive = false;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete(Guid updatedBy)
    {
        Status = "Completed";
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string visitType, string reason, string notes, decimal fee, Guid updatedBy)
    {
        VisitType = visitType.Trim();
        Reason = reason.Trim();
        Notes = notes?.Trim() ?? string.Empty;
        Fee = fee;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetActive(bool isActive, Guid updatedBy)
    {
        IsActive = isActive;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}
