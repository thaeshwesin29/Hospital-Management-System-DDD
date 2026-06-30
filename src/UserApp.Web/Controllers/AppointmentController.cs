using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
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

    // ==========================================
    // OVERRIDE INDEX: Fetches All for Client-Side DataTables
    // ==========================================
  public override async Task<IActionResult> Index(int page = 1, int size = 10)
{
    // 1. Fetch appointments using your base service list
    var data = await _service.ListAsync(0, 5000);

    if (data == null || !data.Any())
        return View("Index", new ListViewModel<AppointmentViewModel> { Items = new List<AppointmentViewModel>() });

    // 2. Map standard fields to your ViewModels first
    var items = _mapper.Map<List<AppointmentViewModel>>(data);

    // 3. Fetch doctor records explicitly
    var doctorsList = await _doctorService.ListAsync(0, 1000);
    doctorsList ??= new List<UserApp.Domain.Doctors.Doctor>();

    // 4. Manually bind names to the view model array items securely
    for (int i = 0; i < data.Count; i++)
    {
        var currentEntity = data[i];
        var currentViewModel = items[i];

        // Resolve Patient Name
        var pRecord = await _patientService.GetByIdAsync(currentEntity.PatientId);
        if (pRecord != null)
        {
            currentViewModel.PatientName = pRecord.Name ?? "Unknown Patient";
        }

        // Match using lowercase string GUID keys to defeat MySQL tracking issues
        var matchedDoctor = doctorsList.FirstOrDefault(d => 
            d.Id.ToString().ToLower() == currentEntity.DoctorId.ToString().ToLower());

        if (matchedDoctor != null && matchedDoctor.User != null)
        {
            currentViewModel.DoctorName = matchedDoctor.User.FullName ?? "Name is Blank";
        }
        else
        {
            currentViewModel.DoctorName = "Unknown Doctor";
        }
    }

    var vm = new ListViewModel<AppointmentViewModel>
    {
        Page = 1,
        PageSize = items.Count,
        TotalCount = items.Count,
        Items = items
    };

    return View("Index", vm);
}
    // =========================
    // CREATE (GET)
    // =========================
    public override IActionResult Create()
    {
        var vm = BuildDropdowns().GetAwaiter().GetResult();
        return View("Create", vm);
    }

    // =========================
    // CREATE (POST)
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public override async Task<IActionResult> Create(AppointmentViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm = await BuildDropdowns(vm);
            return View("Create", vm);
        }

        var entity = _mapper.Map<Appointment>(vm);

        await _service.AddAsync(entity);
        await _service.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================
    // EDIT (GET)
    // =========================
    public override async Task<IActionResult> Edit(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var vm = _mapper.Map<AppointmentViewModel>(entity);
        vm = await BuildDropdowns(vm); 

        return View("Edit", vm);
    }

    // =========================
    // EDIT (POST)
    // =========================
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

        _mapper.Map(vm, entity);

        await _service.UpdateAsync(entity);
        await _service.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================
    // DROPDOWN BUILDER
    // =========================
    private async Task<AppointmentViewModel> BuildDropdowns(AppointmentViewModel? vm = null)
    {
        vm ??= new AppointmentViewModel();

        var patients = await _patientService.ListAsync(0, 1000);
        var doctors = await _doctorService.ListAsync(0, 1000);

        patients ??= new List<UserApp.Domain.Patients.Patient>();
        doctors ??= new List<UserApp.Domain.Doctors.Doctor>();

        vm.Patients = patients
            .Where(x => x != null)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name ?? "Unknown Patient"
            })
            .ToList();

        vm.Doctors = doctors
            .Where(x => x != null)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.User != null ? x.User.FullName : "Unknown Doctor"
            })
            .ToList();

        return vm;
    }
}