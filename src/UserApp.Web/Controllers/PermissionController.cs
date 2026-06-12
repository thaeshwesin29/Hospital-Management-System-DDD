using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Permissions.Interfaces;
using UserApp.Application.Roles.Interfaces;
using UserApp.Domain.Permissions;
using UserApp.Web.Filters;
using UserApp.Web.ViewModels;
using UserApp.Web.ViewModels.Roles;

namespace UserApp.Web.Controllers;

[TypeFilter(typeof(BasePermissionFilter), Arguments = new object[] { "Permission" })]
public class PermissionController : BaseController<Permission, PermissionViewModel>
{
    private readonly IPermissionService _permissionService;
    private readonly IRoleService _roleService;
    private readonly IMapper _mapper;

    public PermissionController(
        IPermissionService permissionService,
        IRoleService roleService,
        IMapper mapper)
        : base(permissionService, mapper, "Permission")
    {
        _permissionService = permissionService;
        _roleService = roleService;
        _mapper = mapper;
    }
    

    // ===========================
    // CREATE (GET)
    // ===========================
    public override IActionResult Create()
    {
        var roles = _roleService.GetAll().GetAwaiter().GetResult();

        var vm = new PermissionViewModel
        {
            AvailableRoles = _mapper.Map<List<RoleLookupViewModel>>(roles),
            SelectedRoleIds = new List<Guid>()
        };

        return View("Create", vm);
    }

    // ===========================
    // CREATE (POST)
    // ===========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public override async Task<IActionResult> Create(PermissionViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            var roles = await _roleService.GetAll();

            vm.AvailableRoles = _mapper.Map<List<RoleLookupViewModel>>(roles);

            return View("Create", vm);
        }

        var permission = _mapper.Map<Permission>(vm);

        if (permission.Id == Guid.Empty)
            permission.Id = Guid.NewGuid();

        // ===========================
        // SAVE PERMISSION (use service from BaseController)
        // ===========================
        await _service.AddAsync(permission);
        await _service.SaveAsync();

        // ===========================
        // ROLE ASSIGNMENT
        // ===========================
        if (vm.SelectedRoleIds?.Any() == true)
        {
            foreach (var roleId in vm.SelectedRoleIds)
            {
                await _permissionService.AssignToRole(roleId, permission.Id);
            }
        }

        return RedirectToAction(nameof(Index));
    }
}