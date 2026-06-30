using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UserApp.Domain.Doctors;
using UserApp.Infrastructure.Persistence;

namespace UserApp.Infrastructure.Persistence.Repositories;

public class DoctorRepository : BaseRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(AppDbContext db) : base(db)
    {
    }

    // ✅ OVERRIDE: Eager loads the User table while matching the exact signature of your BaseRepository
    public override async Task<List<Doctor>> ListAsync(int skip, int take, CancellationToken ct = default)
    {
        return await Entities
            .Include(d => d.User) // 🔥 Eager load User (FullName, Email)
            .Where(x => EF.Property<DateTime?>(x, "DeletedAt") == null) // Keeps shadow-property soft delete
            .OrderBy(x => EF.Property<object>(x, "Id"))                 // Keeps your fixed tracking sort
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
    }

    // ✅ OVERRIDE: Optional, but highly recommended so Doctor Names show up in Details/Edit modes too
    public override async Task<Doctor?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await Entities
            .Include(d => d.User) // 🔥 Eager load User details
            .FirstOrDefaultAsync(x => EF.Property<Guid>(x, "Id") == id, ct);
    }
}