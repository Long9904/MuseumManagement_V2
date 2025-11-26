using Domain.Interface.IRepository;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserSettingsRepository UserSettingsRepository { get; private set; }

        public IUserRepository UserRepository { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            UserRepository = new UserRepository(_context);
            UserSettingsRepository = new UserSettingsRepository(_context);
        }
        public async Task SaveChangeAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        // When using transactions, ensure to call SaveChangesAsync within the transaction scope
        // Using transactions when multiple operations need to be atomic (more than one table)
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }
    }
}
