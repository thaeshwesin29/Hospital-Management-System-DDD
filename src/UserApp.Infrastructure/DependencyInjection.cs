using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserApp.Application.Users;
using UserApp.Application.Common.Interfaces;
using UserApp.Domain.Users;
using UserApp.Infrastructure.Identity;
using UserApp.Infrastructure.Persistence;
using UserApp.Infrastructure.Persistence.Repositories;
using UserApp.Application.Common.Interfaces;
using UserApp.Infrastructure.Identity;
using UserApp.Domain.Users;
using UserApp.Domain.Roles;
using UserApp.Domain.Permissions;
using UserApp.Domain.Common;
using UserApp.Application.Appointments;
using UserApp.Application.Appointments.Interfaces;
using UserApp.Domain.Appointments;
using UserApp.Infrastructure.Persistence.Repositories;
namespace UserApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config.GetConnectionString("MySql")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:MySql");

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseMySql(connStr, ServerVersion.AutoDetect(connStr)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<UserService>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        
        return services;
    }
}
