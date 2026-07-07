using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Appointments.Interfaces;
using UserApp.Application.Doctors.Interfaces;
using UserApp.Application.Patients.Interfaces;
using UserApp.Application.Users.Interfaces;
using UserApp.Domain.Appointments;
using UserApp.Domain.Users;
using UserApp.Web.ViewModels.Dashboard;

namespace UserApp.Web.Controllers;

public class DashboardController : Controller
{
    private readonly IUserService _userService;
    private readonly IPatientService _patientService;
    private readonly IDoctorService _doctorService;
    private readonly IAppointmentService _appointmentService;

    public DashboardController(
        IUserService userService,
        IPatientService patientService,
        IDoctorService doctorService,
        IAppointmentService appointmentService)
    {
        _userService = userService;
        _patientService = patientService;
        _doctorService = doctorService;
        _appointmentService = appointmentService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard - HIMS";
        ViewData["Subtitle"] = "Manage your hospital operations, users, roles, and healthcare modules efficiently.";

        var totalUsers = await _userService.CountAsync();
        var totalPatients = await _patientService.CountAsync();
        var totalDoctors = await _doctorService.CountAsync();
        var totalAppointments = await _appointmentService.CountAsync();

        var allAppointments = await _appointmentService.ListAsync(0, 100);
        var allUsers = await _userService.ListAsync(0, 100);

        var totalFee = allAppointments?.Sum(a => a.Fee) ?? 0m;

        var recentAppts = allAppointments?
            .OrderByDescending(a => a.CreatedAt)
            .Take(5)
            .Select(a => new RecentAppointment
            {
                Id = a.Id,
                AppointmentNo = a.AppointmentNo,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            }).ToList() ?? new();

        var recentUsers = allUsers?
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .Select(u => new RecentUser
            {
                Id = u.Id,
                FullName = u.FullName,
                CreatedAt = u.CreatedAt
            }).ToList() ?? new();

        var vm = new DashboardViewModel
        {
            TotalUsers = totalUsers,
            TotalPatients = totalPatients,
            TotalDoctors = totalDoctors,
            TotalAppointments = totalAppointments,
            TotalRevenue = totalFee,
            RecentAppointments = recentAppts,
            RecentUsers = recentUsers
        };

        return View(vm);
    }
}
