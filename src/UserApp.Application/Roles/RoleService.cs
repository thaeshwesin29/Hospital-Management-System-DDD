using UserApp.Application.Common;
using UserApp.Domain.Roles;
using UserApp.Application.Roles.Interfaces;

namespace UserApp.Application.Roles;

public class RoleService : BaseService<Role>, IRoleService
{
    private readonly IRoleRepository _roleRepo;

    public RoleService(IRoleRepository repo) : base(repo)
    {
        _roleRepo = repo;
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _roleRepo.GetByNameAsync(name);
    }
}