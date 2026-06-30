namespace UserApp.Web.ViewModels;

using System;
using System.ComponentModel.DataAnnotations;

public class DoctorViewModel
{
    public Guid Id { get; set; }
    
    [Required(ErrorMessage = "UserId is required")] 
    public Guid UserId { get; set; }

    // Added for human-readable display on grid views
    public string DoctorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialization is required")] 
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Specialization length must be between 2 and 100")] 
    public string Specialization { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required")] 
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Department length must be between 2 and 100")] 
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "LicenseNumber is required")] 
    [StringLength(50, MinimumLength = 5, ErrorMessage = "LicenseNumber length must be between 5 and 50")] 
    public string LicenseNumber { get; set; } = string.Empty;

    [Range(0, 50, ErrorMessage = "ExperienceYears must be between 0 and 50")] 
    public int? ExperienceYears { get; set; }

    [StringLength(10, MinimumLength = 0, ErrorMessage = "Gender length must be between 0 and 10")] 
    public string Gender { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [StringLength(255, MinimumLength = 0, ErrorMessage = "Address length must be between 0 and 255")] 
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "IsActive is required")] 
    public bool IsActive { get; set; }

    [Required(ErrorMessage = "CreatedAt is required")] 
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }
}