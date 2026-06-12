using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UserApp.Application.Permissions.Interfaces;

namespace UserApp.Web.Filters;

public class BasePermissionFilter : IAsyncActionFilter
{
    private readonly IPermissionService _permissionService;
    private readonly string _moduleName;

    public BasePermissionFilter(IPermissionService permissionService, string moduleName)
    {
        _permissionService = permissionService;
        _moduleName = moduleName;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = context.HttpContext.User;

        // 1. Ensure user is logged in
        if (user.Identity == null || !user.Identity.IsAuthenticated)
        {
            context.Result = new ChallengeResult();
            return;
        }

        // 🚀 MASTER BYPASS: If the user is a global Admin or SuperAdmin, 
        // grant access immediately. This stops you from getting locked out!
        if (user.IsInRole("Admin") || user.IsInRole("SuperAdmin"))
        {
            await next();
            return;
        }

        // 2. Extract standard ASP.NET Core Role Name claim ("Doctor", "Patient", etc.)
        var roleName = user.FindFirst(ClaimTypes.Role)?.Value;
        if (string.IsNullOrEmpty(roleName))
        {
            context.Result = new ForbidResult();
            return;
        }

        // 3. Map the Controller Actions to your standard CRUD Suffix names
        string actionName = context.RouteData.Values["action"]?.ToString() ?? "";
        string permissionSuffix = actionName.ToLower() switch
        {
            "index" => "Read",
            "details" => "Read",
            "create" => "Create",
            "edit" => "Update",
            "delete" => "Delete",
            "deleteconfirmed" => "Delete",
            _ => "Read" 
        };

        // 4. Validate against your service layer database check
        // Check both underscore (User_Create) and dot notation (User.Create) variations for safety
        string requiredPermissionUnderscore = $"{_moduleName}_{permissionSuffix}";
        string requiredPermissionDot = $"{_moduleName}.{permissionSuffix}";

        bool hasAccess = await _permissionService.RoleHasPermission(roleName, requiredPermissionUnderscore) 
                         || await _permissionService.RoleHasPermission(roleName, requiredPermissionDot);

        if (!hasAccess)
        {
            // Redirects gracefully to an access denied or custom error page instead of a blank 403 screen
            context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
            return;
        }

        await next();
    }
}