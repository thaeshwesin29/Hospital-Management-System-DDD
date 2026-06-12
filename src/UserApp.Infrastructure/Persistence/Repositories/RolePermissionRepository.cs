using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserApp.Domain.Roles; // Links up your IRolePermissionRepository interface

namespace UserApp.Infrastructure.Persistence; 

public class RolePermissionRepository : BaseRepository<RolePermission>, IRolePermissionRepository
{
    private readonly AppDbContext _dbContext; // 🔥 FIXED: Changed from DbContext to AppDbContext

    // 🔥 FIXED: Constructor parameter changed to AppDbContext to match BaseRepository requirements
    public RolePermissionRepository(AppDbContext context) : base(context)
    {
        _dbContext = context;
    }

    // =======================================================================
    // BYPASS CRASH WORKFLOW: Strips out global "DeletedAt" filtering on this query
    // =======================================================================
    public async Task<List<RolePermission>> GetAssignmentsWithNoFiltersAsync()
    {
        // 🚀 THE MAGIC TRICK: 
        // 1. .IgnoreQueryFilters() strips out the broken "DeletedAt IS NULL" logic 
        // 2. .AsNoTracking() keeps it ultra-fast and lightweight in-memory
        return await _dbContext.Set<RolePermission>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(rp => rp.Role)
            .Include(rp => rp.Permission)
            .ToListAsync();
    }
}