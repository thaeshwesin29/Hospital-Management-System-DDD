namespace UserApp.Web.ViewModels;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

public class AppointmentViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "AppointmentNo is required")]
    [StringLength(50)]
    public string AppointmentNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "PatientId is required")]
    public Guid PatientId { get; set; }

    // Added for human-readable display on grid views
    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "DoctorId is required")]
    public Guid DoctorId { get; set; }

    // Added for human-readable display on grid views
    public string DoctorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "StartTime is required")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "EndTime is required")]
    public DateTime EndTime { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = string.Empty;

    [StringLength(50)]
    public string VisitType { get; set; } = string.Empty;

    [StringLength(255)]
    public string Reason { get; set; } = string.Empty;

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    public decimal Fee { get; set; }

    [Required]
    public bool IsActive { get; set; }

    public Guid CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    public List<SelectListItem> Patients { get; set; } = new();
    public List<SelectListItem> Doctors { get; set; } = new();
}