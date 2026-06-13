using UserApp.Application.Common;
using UserApp.Domain.Profiles;
using UserApp.Application.Profiles.Interfaces;

namespace UserApp.Application.Profiles;

public class ProfileService : BaseService<Profile>, IProfileService
{
    public ProfileService(IProfileRepository repo) : base(repo)
    {
    }
}
