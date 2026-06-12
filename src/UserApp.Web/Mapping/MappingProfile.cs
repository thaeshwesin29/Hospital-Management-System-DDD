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
using System.Linq; // 🚀 Added to allow the .Select() expression below

namespace UserApp.Web.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ==================== USER MAPPINGS ====================
        CreateMap<User, UserDto>();
        CreateMap<User, UserViewModel>();
        CreateMap<User, EditUserViewModel>().ReverseMap();
        CreateMap<User, DeleteUserViewModel>();

        CreateMap<UserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // When mapping from the view model during edits, avoid overwriting the
        // domain `Status` enum (default 0) with an empty or invalid string.
        CreateMap<UserViewModel, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore());

        // ==================== PRODUCT MAPPINGS ====================
        CreateMap<Product, ProductViewModel>();

        CreateMap<ProductViewModel, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // ================= AUTO MAPPINGS =================
        // <AUTO-MAPPINGS-START>
        CreateMap<Fun, FunViewModel>();
        CreateMap<FunViewModel, Fun>();
        CreateMap<Table, TableViewModel>();
        CreateMap<TableViewModel, Table>();
        
        // ----------------------------------------------------------------------
        // 🔥 CRITICAL FIX: Flatten the Role -> RolePermissions -> Permission chain
        // ----------------------------------------------------------------------
        CreateMap<Role, RoleViewModel>()
            .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src => 
                src.RolePermissions != null 
                    ? src.RolePermissions.Select(rp => rp.Permission) 
                    : new List<Permission>()));

        CreateMap<RoleViewModel, Role>();
        
        CreateMap<Dashboard, DashboardViewModel>();
        CreateMap<DashboardViewModel, Dashboard>();

        CreateMap<Permission, PermissionViewModel>();
        CreateMap<PermissionViewModel, Permission>();
        // <AUTO-MAPPINGS-END>
    }
}