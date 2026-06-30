using UserApp.Domain.Common;

namespace UserApp.Domain.Appointments;

public class Appointment : Entity<Guid>
{
    public string AppointmentNo { get; set; } = string.Empty;

    // ✅ FIXED: Guid instead of int
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public string Status { get; set; } = string.Empty;
    public string VisitType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public decimal Fee { get; set; }
    public bool IsActive { get; set; }

    // ✅ FIXED (consistent with User system)
    public Guid CreatedBy { get; set; }
    public Guid UpdatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime AppointmentDate { get; set; }
}