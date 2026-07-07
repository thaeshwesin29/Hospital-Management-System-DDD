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

    [Required(ErrorMessage = "Patient is required")]
    public Guid PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doctor is required")]
    public Guid DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start time is required")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "End time is required")]
    public DateTime EndTime { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    [StringLength(50)]
    public string VisitType { get; set; } = string.Empty;

    [StringLength(255)]
    public string Reason { get; set; } = string.Empty;

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    [Range(0, 999999)]
    public decimal Fee { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime AppointmentDate { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<SelectListItem> Patients { get; set; } = new();
    public List<SelectListItem> Doctors { get; set; } = new();
}
