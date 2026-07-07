using AutoMapper;
using UserApp.Domain.Users;
using UserApp.Domain.Products;
using UserApp.Web.ViewModels;
using UserApp.Application.Users.DTOs;
using UserApp.Domain.Funs;
using UserApp.Domain.Tables;
using UserApp.Domain.Roles;
using UserApp.Domain.Dashboards;
using UserApp.Domain.Permissions;
using UserApp.Web.ViewModels.Roles;
using System.Linq;
using System.Collections.Generic;

// ✅ FIX: resolve Profile conflict
using DomainProfile = UserApp.Domain.Profiles.Profile;
using UserApp.Domain.Patients;
using UserApp.Domain.Doctors;
using UserApp.Domain.Appointments;

namespace UserApp.Web.Mapping;

// ✅ FIX: explicitly inherit AutoMapper.Profile
public class MappingProfile : AutoMapper.Profile
{
    public MappingProfile()
    {
        // ==================== USER ====================
        CreateMap<User, UserDto>();
        CreateMap<User, UserViewModel>();
        CreateMap<User, EditUserViewModel>().ReverseMap();
        CreateMap<User, DeleteUserViewModel>();

        CreateMap<UserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<UserViewModel, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore());

        // ==================== PRODUCT ====================
        CreateMap<Product, ProductViewModel>();

        CreateMap<ProductViewModel, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // ================= AUTO =================
        CreateMap<Fun, FunViewModel>();
        CreateMap<FunViewModel, Fun>();

        CreateMap<Table, TableViewModel>();
        CreateMap<TableViewModel, Table>();

        // ================= ROLE =================

        // ✅ FIX: map Permission → string (Name)
        CreateMap<Role, RoleViewModel>()
            .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src =>
                src.RolePermissions != null
                    ? src.RolePermissions.Select(rp => rp.Permission.Name) // 🔥 FIX HERE
                    : new List<string>()
            ));

        // ✅ OPTIONAL (if saving back)
        CreateMap<RoleViewModel, Role>()
            .ForMember(dest => dest.RolePermissions, opt => opt.Ignore());
            // (You usually handle this manually in service layer)

        // ================= DASHBOARD =================
        CreateMap<Dashboard, DashboardViewModel>();
        CreateMap<DashboardViewModel, Dashboard>();

        // ================= PERMISSION =================
        CreateMap<Permission, PermissionViewModel>();
        CreateMap<PermissionViewModel, Permission>();

        // ================= PROFILE =================
        CreateMap<DomainProfile, ProfileViewModel>();
        CreateMap<ProfileViewModel, DomainProfile>();

        // ==================== PATIENT ====================
        CreateMap<Patient, PatientViewModel>().ReverseMap();

        // ==================== DOCTOR ====================
        // ✅ FIX: Appending '.Value' gets the actual underlying string from the Value Object
        CreateMap<Doctor, DoctorViewModel>()
            .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.User.FullName ?? "Unknown Doctor"))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email != null ? src.User.Email.Value : string.Empty));

        CreateMap<DoctorViewModel, Doctor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore());

        // ==================== APPOINTMENT ====================
        // Entity → ViewModel only (creates/updates use service methods with private setters)
        CreateMap<Appointment, AppointmentViewModel>();
    }
}