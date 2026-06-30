using Microsoft.EntityFrameworkCore;
using UserApp.Infrastructure;
using UserApp.Infrastructure.Persistence;
using UserApp.Web.Mapping;
using UserApp.Infrastructure.Persistence.Repositories;

using UserApp.Domain.Common;
using UserApp.Domain.Users;
using UserApp.Domain.Products;
using UserApp.Domain.Funs;
using UserApp.Domain.Tables;
using UserApp.Domain.Roles;

using UserApp.Application.Common;
using UserApp.Application.Common.Interfaces;
using UserApp.Application.Users;
using UserApp.Application.Users.Interfaces;
using UserApp.Application.Products;
using UserApp.Application.Products.Interfaces;
using UserApp.Application.Funs;
using UserApp.Application.Funs.Interfaces;
using UserApp.Application.Tables;
using UserApp.Application.Tables.Interfaces;
using UserApp.Application.Roles;
using UserApp.Application.Roles.Interfaces;
using UserApp.Application.Profiles;
using UserApp.Application.Profiles.Interfaces;
using UserApp.Infrastructure.Security;
using UserApp.Domain.Patients;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using UserApp.Domain.Doctors; // Or wherever IDoctorRepository / Doctor lives
using UserApp.Application.Doctors.Interfaces;
using UserApp.Application.Doctors;
using UserApp.Application.Appointments.Interfaces;
using UserApp.Application.Appointments.Interfaces; // For your IAppointmentService
using UserApp.Application.Appointments;            // For your AppointmentService class
// Make sure to include the namespace where your concrete "AppointmentService" class lives:
using System.Text;
using System.Security.Claims;
using UserApp.Application.Permissions.Interfaces;
using UserApp.Application.Permissions;
using UserApp.Domain.Permissions;
using UserApp.Application.Patients.Interfaces;
using UserApp.Application.Patients;
var builder = WebApplication.CreateBuilder(args);

// ======================================================
// MVC + GLOBAL AUTHORIZATION (RBAC)
// ======================================================
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.Filters.Add(new AuthorizeFilter(policy));
});

// ======================================================
// INFRASTRUCTURE (DbContext, etc.)
// ======================================================
builder.Services.AddInfrastructure(builder.Configuration);

// ======================================================
// AUTOMAPPER
// ======================================================
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ======================================================
// REPOSITORIES
// ======================================================
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IFunRepository, FunRepository>();
builder.Services.AddScoped<ITableRepository, TableRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IBaseRepository<RolePermission>, BaseRepository<RolePermission>>();
// ✅ Explicitly tell the DI container exactly where both the interface and class live
builder.Services.AddScoped<UserApp.Domain.Profiles.IProfileRepository, UserApp.Infrastructure.Persistence.Repositories.ProfileRepository>();
// 🔥 AUTO-GENERATOR BLOCK (DO NOT REMOVE)
// <AUTO-REPOSITORIES-START>
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>(); // ➕ ADD THIS LINE
// <AUTO-REPOSITORIES-END>

// ======================================================
// SERVICES (APPLICATION LAYER)
// ======================================================
builder.Services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IFunService, FunService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IModuleGeneratorService, UserApp.Infrastructure.Services.ModuleGeneratorService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

       // ➕ ADD THIS LINE

// 🔥 AUTO-GENERATOR BLOCK (DO NOT REMOVE)
// <AUTO-SERVICES-START>
builder.Services.AddScoped<IPermissionService, PermissionService>();
// <AUTO-SERVICES-END>

// ======================================================
// AUTHENTICATION (COOKIE + JWT)
// ======================================================
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey))
{
    throw new Exception("JWT Key is missing in appsettings.json");
}

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    // Default for MVC (cookies)
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };
});

builder.Services.AddHttpContextAccessor();

// ======================================================
// AUTHORIZATION
// ======================================================
builder.Services.AddAuthorization();

// ======================================================
// CORS
// ======================================================
var corsPolicy = "AllowFrontend";

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseStaticFiles();
// ======================================================
// AUTO MIGRATION
// ======================================================


// ======================================================
// MIDDLEWARE
// ======================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors(corsPolicy);

// 🔥 IMPORTANT ORDER
app.UseAuthentication();
app.UseAuthorization();

// ======================================================
// ROUTES
// ======================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"
);

app.Run();
