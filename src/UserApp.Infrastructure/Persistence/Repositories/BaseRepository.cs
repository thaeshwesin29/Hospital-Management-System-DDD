using Microsoft.EntityFrameworkCore;
using UserApp.Domain.Common;

namespace UserApp.Infrastructure.Persistence;

public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> Entities;

    public BaseRepository(AppDbContext db)
    {
        _db = db;
        Entities = db.Set<T>();
    }

    // ✅ Get by Id
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await Entities.FindAsync(new object[] { id }, ct);

    // ✅ List with pagination (FIXED)
    public virtual async Task<List<T>> ListAsync(int skip, int take, CancellationToken ct = default)
    {
        return await Entities
            .Where(x => EF.Property<DateTime?>(x, "DeletedAt") == null) // soft delete
            .OrderBy(x => EF.Property<object>(x, "Id")) // ✅ IMPORTANT FIX
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
    }

    // ✅ Count (FIXED for soft delete)
    public virtual async Task<int> CountAsync(CancellationToken ct = default)
    {
        return await Entities
            .Where(x => EF.Property<DateTime?>(x, "DeletedAt") == null)
            .CountAsync(ct);
    }

    // ✅ Add
    public virtual async Task AddAsync(T entity, CancellationToken ct = default)
        => await Entities.AddAsync(entity, ct);

    // ✅ Update
    public virtual void Update(T entity)
        => Entities.Update(entity);

    // ✅ Remove (soft delete recommended instead)
    public virtual void Remove(T entity)
        => Entities.Remove(entity);

    // ✅ Save changes
    public virtual Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);

    
}
