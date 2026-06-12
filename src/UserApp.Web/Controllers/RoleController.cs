using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Roles.Interfaces;
using UserApp.Application.Permissions.Interfaces;
using UserApp.Domain.Roles;
using UserApp.Web.Filters;
using UserApp.Web.ViewModels.Roles;
using UserApp.Web.ViewModels;
namespace UserApp.Web.Controllers;

[Route("Role/[action]")]
[Route("Roles/[action]")]
[TypeFilter(typeof(BasePermissionFilter), Arguments = new object[] { "Role" })]
public class RoleController : BaseController<Role, RoleViewModel>
{
    private readonly IRoleService _roleService;
    private readonly IPermissionService _permissionService;

    public RoleController(
        IRoleService roleService,
        IPermissionService permissionService,
        IMapper mapper)
        : base(roleService, mapper, "Role")
    {
        _roleService = roleService;
        _permissionService = permissionService;
    }

    // ======================================
    // GET: Manage Permissions
    // ======================================

    // ======================================
// GET: Role Dashboard (Overriding Base Index with Pagination Parameters)
// ======================================
[HttpGet]
public override async Task<IActionResult> Index(int page = 1, int size = 100) // Match base signature precisely
{
    // 1. Fetch paginated roles using the inherited service layer
    var roles = await _roleService.ListAsync((page - 1) * size, size);
    var totalCount = await _roleService.CountAsync();

    if (roles == null || !roles.Any())
    {
        // Wrap an empty list into the expected view model to prevent null reference breaks in the view
        return View("Index", new ListViewModel<RoleViewModel> { Items = new List<RoleViewModel>() });
    }

    // 2. Map data items into your RoleViewModels
    var roleVMs = _mapper.Map<List<RoleViewModel>>(roles);

    // 3. Populate permissions dynamically from the IPermissionService
    var allPermissions = await _permissionService.GetAll();

    foreach (var vm in roleVMs)
    {
        var assignedPermissionGuids = await _permissionService.GetRolePermissions(vm.Id);
        
        if (assignedPermissionGuids != null && assignedPermissionGuids.Any())
        {
            vm.Permissions = allPermissions
                .Where(p => assignedPermissionGuids.Contains(p.Id))
                .Select(p => p.Name)
                .Distinct() // Ensures no duplicate badge cards are created
                .ToList();
        }
    }

    // 4. Wrap everything up into your system's generic paginated container
    var listViewModel = new ListViewModel<RoleViewModel>
    {
        Page = page,
        PageSize = size,
        TotalCount = totalCount,
        Items = roleVMs
    };

    // Return explicitly to your view setup
    return View("Index", listViewModel);
}
    public async Task<IActionResult> ManagePermissions(Guid roleId)
    {
        var role = await _roleService.GetByIdAsync(roleId);
        if (role == null)
            return NotFound();

        var permissions = await _permissionService.GetAll();
        var assigned = await _permissionService.GetRolePermissions(roleId);

        var assignedSet = assigned?.ToHashSet() ?? new HashSet<Guid>();

        var vm = new RolePermissionAssignmentViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name,

            Permissions = permissions.Select(p => new PermissionCheckItem
            {
                PermissionId = p.Id,
                PermissionName = p.Name,
                IsAssigned = assignedSet.Contains(p.Id)
            }).ToList()
        };

        return View(vm);
    }

    // ======================================
    // POST: Save Permissions
    // ======================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManagePermissions(Guid roleId, List<Guid> permissionIds)
    {
        permissionIds ??= new List<Guid>();

        var role = await _roleService.GetByIdAsync(roleId);
        if (role == null)
            return NotFound();

        await _permissionService.UpdateRolePermissions(roleId, permissionIds);

        return RedirectToAction(nameof(Index));
    }
}