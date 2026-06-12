using UserApp.Application.Common;
using UserApp.Domain.Dashboards;
using UserApp.Application.Dashboards.Interfaces;

namespace UserApp.Application.Dashboards;

public class DashboardService : BaseService<Dashboard>, IDashboardService
{
    public DashboardService(IDashboardRepository repo) : base(repo)
    {
    }
}
