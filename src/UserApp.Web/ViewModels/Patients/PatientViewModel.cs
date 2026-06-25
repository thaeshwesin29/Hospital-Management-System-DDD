namespace UserApp.Web.ViewModels;

using System.ComponentModel.DataAnnotations;

public class PatientViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Age is required")]
    [Range(0, 120, ErrorMessage = "Age must be between 0 and 120")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    public string Gender { get; set; } = string.Empty; // Male / Female

    [Required(ErrorMessage = "Blood Group is required")]
    public string BloodGroup { get; set; } = string.Empty;

    public string? MajorDisease { get; set; }

    [Required(ErrorMessage = "Phone is required")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(255)]
    public string Address { get; set; } = string.Empty;

    [StringLength(50)]
    public string NRC { get; set; } = string.Empty;
}