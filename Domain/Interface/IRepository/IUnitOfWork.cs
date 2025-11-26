using Microsoft.EntityFrameworkCore.Storage;

namespace Domain.Interface.IRepository
{
    public interface IUnitOfWork
    {
        public IUserSettingsRepository UserSettingsRepository { get; }
        public IUserRepository UserRepository { get; }
        public Task SaveChangeAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
