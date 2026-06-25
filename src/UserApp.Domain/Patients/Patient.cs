using UserApp.Domain.Common;

namespace UserApp.Domain.Patients;

public class Patient : Entity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    public string Gender { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = string.Empty;
    public string? MajorDisease { get; set; }

    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string NRC { get; set; } = string.Empty;
}