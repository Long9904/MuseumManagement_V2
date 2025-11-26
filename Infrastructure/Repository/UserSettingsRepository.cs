
using Domain.Entities;
using Domain.Interface.IRepository;

namespace Infrastructure.Repository
{
    public class UserSettingsRepository : GenericRepository<UserSettings>,IUserSettingsRepository
    {
        public UserSettingsRepository(AppDbContext context) : base(context)
        {
        }
    }
}
