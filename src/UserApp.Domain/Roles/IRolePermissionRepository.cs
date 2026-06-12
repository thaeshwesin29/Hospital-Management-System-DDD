using System.Collections.Generic;
using System.Threading.Tasks;
using UserApp.Domain.Common;
using UserApp.Domain.Roles;
// 🧠 ADD THIS LINE BELOW: Change this path to wherever your IBaseRepository.cs file lives.
// If it lives in Application, it might be: UserApp.Application.Common.Interfaces
using UserApp.Application.Common; 

namespace UserApp.Domain.Roles;

public interface IRolePermissionRepository : IBaseRepository<RolePermission>
{
    // 🔥 Added our filter-bypassing method contract right here
    Task<List<RolePermission>> GetAssignmentsWithNoFiltersAsync();
}