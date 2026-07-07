using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using UserApp.Application.AuditLogs.Interfaces;
using UserApp.Domain.AuditLogs;
using UserApp.Web.ViewModels;
using UserApp.Web.ViewModels.AuditLogs;

namespace UserApp.Web.Controllers;

public class AuditLogController : Controller
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task<IActionResult> Index(int page = 1, int size = 5000)
    {
        var data = await _auditLogService.ListAsync(0, size);

        var items = data?
            .OrderByDescending(x => x.CreatedAt)
            .Select(MapToViewModel)
            .ToList() ?? new List<AuditLogViewModel>();

        var result = new ListViewModel<AuditLogViewModel>
        {
            Page = 1,
            PageSize = items.Count,
            TotalCount = items.Count,
            Items = items
        };

        return View("Index", result);
    }

    private static AuditLogViewModel MapToViewModel(AuditLog log)
    {
        return new AuditLogViewModel
        {
            Id = log.Id,
            EntityName = log.EntityName,
            EntityId = log.EntityId,
            Action = log.Action,
            Changes = log.Changes,
            ChangedBy = log.ChangedBy,
            ChangedByUserName = log.ChangedByUserName,
            CreatedAt = log.CreatedAt
        };
    }
}
