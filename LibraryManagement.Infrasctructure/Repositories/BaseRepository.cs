using DnsClient.Internal;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrasctructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Infrasctructure.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
        private readonly ILogger<BaseRepository<T>> _logger;


        protected BaseRepository(ApplicationDbContext context, ILogger<BaseRepository<T>> logger)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _logger = logger;
        }
        public virtual async Task AddAsync(T entity)
        {
            _logger.LogInformation("Exec Repository [AddAsync] for entity: {EntityType}", typeof(T).Name);
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _logger.LogInformation("Exec Repository [UpdateAsync] for entity: {EntityType}", typeof(T).Name);
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Exec Repository [GetByIdAsync] for entity: {EntityType} with ID: {Id}",
                typeof(T).Name, id);

            return await _dbSet.FindAsync(id);
        }
    }
}
