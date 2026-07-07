using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;
using UserApp.Application.Appointments.Interfaces;
using UserApp.Application.Patients.Interfaces;
using UserApp.Application.Doctors.Interfaces;
using UserApp.Domain.Appointments;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

public class AppointmentController : BaseController<Appointment, AppointmentViewModel>
{
    private readonly IAppointmentService _appointmentService;
    private readonly IPatientService _patientService;
    private readonly IDoctorService _doctorService;

    public AppointmentController(
        IAppointmentService service,
        IPatientService patientService,
        IDoctorService doctorService,
        IMapper mapper)
        : base(service, mapper, "Appointment")
    {
        _appointmentService = service;
        _patientService = patientService;
        _doctorService = doctorService;
    }

    public override async Task<IActionResult> Index(int page = 1, int size = 10)
    {
        var data = await _service.ListAsync(0, 5000);

        if (data == null || !data.Any())
            return View("Index", new ListViewModel<AppointmentViewModel> { Items = new List<AppointmentViewModel>() });

        var items = _mapper.Map<List<AppointmentViewModel>>(data);

        var patientIds = data.Select(a => a.PatientId).Distinct().ToList();
        var doctorIds = data.Select(a => a.DoctorId).Distinct().ToList();

        var patients = await _patientService.ListAsync(0, 5000);
        var doctors = await _doctorService.ListAsync(0, 1000);

        var patientLookup = patients?
            .Where(p => p != null)
            .ToDictionary(p => p.Id, p => p.Name ?? "Unknown Patient") ?? new Dictionary<Guid, string>();

        var doctorLookup = doctors?
            .Where(d => d != null)
            .ToDictionary(d => d.Id, d => d.User?.FullName ?? "Unknown Doctor") ?? new Dictionary<Guid, string>();

        for (int i = 0; i < items.Count; i++)
        {
            var vm = items[i];
            vm.PatientName = patientLookup.TryGetValue(vm.PatientId, out var pn) ? pn : "Unknown Patient";
            vm.DoctorName = doctorLookup.TryGetValue(vm.DoctorId, out var dn) ? dn : "Unknown Doctor";
        }

        var result = new ListViewModel<AppointmentViewModel>
        {
            Page = 1,
            PageSize = items.Count,
            TotalCount = items.Count,
            Items = items
        };

        return View("Index", result);
    }

    public override IActionResult Create()
    {
        var vm = BuildDropdowns().GetAwaiter().GetResult();
        vm.AppointmentNo = "";
        vm.StartTime = DateTime.Today.AddHours(9);
        vm.EndTime = DateTime.Today.AddHours(10);
        vm.AppointmentDate = DateTime.Today;
        return View("Create", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public override async Task<IActionResult> Create(AppointmentViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm = await BuildDropdowns(vm);
            return View("Create", vm);
        }

        if (vm.StartTime >= vm.EndTime)
        {
            ModelState.AddModelError("EndTime", "End time must be after start time");
            vm = await BuildDropdowns(vm);
            return View("Create", vm);
        }

        var appointmentNo = string.IsNullOrWhiteSpace(vm.AppointmentNo)
            ? await _appointmentService.GenerateAppointmentNoAsync()
            : vm.AppointmentNo;

        var createdBy = GetCurrentUserId();
        vm.AppointmentDate = vm.AppointmentDate == default ? vm.StartTime.Date : vm.AppointmentDate;

        await _appointmentService.CreateAppointmentAsync(
            appointmentNo, vm.PatientId, vm.DoctorId,
            vm.StartTime, vm.EndTime, vm.VisitType, vm.Reason, vm.Fee, createdBy,
            vm.AppointmentDate);

        return RedirectToAction(nameof(Index));
    }

    public override async Task<IActionResult> Edit(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var vm = _mapper.Map<AppointmentViewModel>(entity);
        vm = await BuildDropdowns(vm);

        return View("Edit", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public override async Task<IActionResult> Edit(Guid id, AppointmentViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm = await BuildDropdowns(vm);
            return View("Edit", vm);
        }

        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var updatedBy = GetCurrentUserId();
        entity.UpdateDetails(vm.VisitType, vm.Reason, vm.Notes, vm.Fee, updatedBy);
        entity.Reschedule(vm.StartTime, vm.EndTime, updatedBy);
        entity.SetActive(vm.IsActive, updatedBy);

        if (vm.Status?.ToLower() == "cancelled")
            entity.Cancel(updatedBy);
        else if (vm.Status?.ToLower() == "completed")
            entity.Complete(updatedBy);

        await _service.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<AppointmentViewModel> BuildDropdowns(AppointmentViewModel? vm = null)
    {
        vm ??= new AppointmentViewModel();

        var patients = await _patientService.ListAsync(0, 1000);
        var doctors = await _doctorService.ListAsync(0, 1000);

        vm.Patients = (patients ?? new List<UserApp.Domain.Patients.Patient>())
            .Where(x => x != null)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name ?? "Unknown Patient"
            })
            .ToList();

        vm.Doctors = (doctors ?? new List<UserApp.Domain.Doctors.Doctor>())
            .Where(x => x != null)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.User != null ? x.User.FullName : "Unknown Doctor"
            })
            .ToList();

        if (vm.AppointmentNo == null)
            vm.AppointmentNo = "";

        return vm;
    }

    private Guid GetCurrentUserId()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(idClaim, out var userId))
            return userId;
        return Guid.Empty;
    }

}
