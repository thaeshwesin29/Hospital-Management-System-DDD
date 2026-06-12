using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UserApp.Application.Users;
using UserApp.Application.Roles.Interfaces; // ✅ ADD

namespace UserApp.Web.Pages.Users;

public class CreateModel : PageModel
{
    private readonly UserService _svc;
    private readonly IRoleService _roleService; // ✅ ADD

    public CreateModel(UserService svc, IRoleService roleService) // ✅ UPDATE
    {
        _svc = svc;
        _roleService = roleService;
    }

    [BindProperty] public InputModel Input { get; set; } = new();

    public string? Error { get; private set; }

    public class InputModel
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(200)] public string FullName { get; set; } = "";
        [Required, StringLength(100, MinimumLength = 6)] public string Password { get; set; } = "";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            // ✅ FIX: get role from DB
            var role = await _roleService.GetByNameAsync("User");

            if (role == null)
                throw new Exception("Role 'User' not found in database");

            await _svc.CreateAsync(
                Input.Email,
                Input.FullName,
                Input.Password,
                role.Id
            );

            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            Error = ex.Message;
            return Page();
        }
    }
}