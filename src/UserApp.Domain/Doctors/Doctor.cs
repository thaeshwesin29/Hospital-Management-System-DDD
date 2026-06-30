using UserApp.Domain.Common;

namespace UserApp.Domain.Doctors;
using UserApp.Domain.Users;

public class Doctor : Entity<Guid>
{
    public Guid UserId { get; set; }   // ✅ FIXED (int → Guid)

    public User? User { get; set; }    // ✅ navigation

    public string Specialization { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public int? ExperienceYears { get; set; }
    public string Gender { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

}
