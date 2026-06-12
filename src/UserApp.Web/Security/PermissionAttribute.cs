using Microsoft.AspNetCore.Authorization;

namespace UserApp.Web.Security;

public class PermissionAttribute : AuthorizeAttribute
{
    public PermissionAttribute(string permission)
    {
        Policy = permission;
    }
}