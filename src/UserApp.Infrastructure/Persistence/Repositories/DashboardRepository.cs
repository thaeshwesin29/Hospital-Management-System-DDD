using UserApp.Domain.Dashboards;
using UserApp.Infrastructure.Persistence;

namespace UserApp.Infrastructure.Persistence.Repositories;

public class DashboardRepository : BaseRepository<Dashboard>, IDashboardRepository
{
    public DashboardRepository(AppDbContext db) : base(db)
    {
    }
}
