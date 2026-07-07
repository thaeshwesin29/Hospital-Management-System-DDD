using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Appointments.Interfaces;
using UserApp.Application.Common;
using UserApp.Domain.Appointments;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentApiController : BaseApiController<Appointment, AppointmentViewModel>
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentApiController(IAppointmentService service, IMapper mapper)
        : base(service, mapper)
    {
        _appointmentService = service;
    }

    [HttpPost]
    public override async Task<ActionResult<ApiResponse<AppointmentViewModel>>> Create([FromBody] AppointmentViewModel vm)
    {
        var appointmentNo = string.IsNullOrWhiteSpace(vm.AppointmentNo)
            ? await _appointmentService.GenerateAppointmentNoAsync()
            : vm.AppointmentNo;

        vm.AppointmentDate = vm.AppointmentDate == default ? vm.StartTime.Date : vm.AppointmentDate;

        var entity = await _appointmentService.CreateAppointmentAsync(
            appointmentNo, vm.PatientId, vm.DoctorId,
            vm.StartTime, vm.EndTime, vm.VisitType, vm.Reason, vm.Fee, Guid.Empty,
            vm.AppointmentDate);

        var resultVm = _mapper.Map<AppointmentViewModel>(entity);

        return CreatedAtAction(
            nameof(Get),
            new { id = entity.Id },
            ApiResponse<AppointmentViewModel>.Ok(resultVm, "Created successfully")
        );
    }

    [HttpPut("{id}")]
    public override async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] AppointmentViewModel vm)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null)
            return NotFound(ApiResponse<object>.Fail("Data not found"));

        entity.UpdateDetails(vm.VisitType, vm.Reason, vm.Notes, vm.Fee, Guid.Empty);
        entity.Reschedule(vm.StartTime, vm.EndTime, Guid.Empty);
        entity.SetActive(vm.IsActive, Guid.Empty);

        if (vm.Status?.ToLower() == "cancelled")
            entity.Cancel(Guid.Empty);
        else if (vm.Status?.ToLower() == "completed")
            entity.Complete(Guid.Empty);

        await _service.SaveAsync();

        return Ok(ApiResponse<object>.Ok(null!, "Updated successfully"));
    }
}
