using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Users.Interfaces;
using UserApp.Domain.Users;
using UserApp.Web.Filters;      // 🧠 Enforces access to your BasePermissionFilter
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

// 🔄 REMOVED: [Authorize(Roles = "Admin")]
// 🚀 ADDED: This dynamically calculates and runs "User_Read", "User_Create", etc., from your DB.
 [TypeFilter(typeof(BasePermissionFilter), Arguments = new object[] { "User" })]
public class UsersController : BaseController<User, UserViewModel>
{
    public UsersController(IUserService service, IMapper mapper)
        : base(service, mapper, "User") 
    {
        // Everything else is cleanly inherited!
    }
}