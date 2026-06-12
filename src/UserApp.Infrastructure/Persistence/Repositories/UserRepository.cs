using Microsoft.EntityFrameworkCore;
using UserApp.Domain.Users;
using UserApp.Infrastructure.Persistence;



namespace UserApp.Infrastructure.Persistence.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public async Task<User?> GetByEmailAsync(string email)
{
    return await _db.Set<User>()
        .Include(x => x.Role)   // 🔥 THIS FIXES YOUR ERROR
        .FirstOrDefaultAsync(x => x.Email.Value == email);
}


}