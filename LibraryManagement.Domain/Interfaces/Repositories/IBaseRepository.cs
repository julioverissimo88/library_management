namespace LibraryManagement.Domain.Interfaces.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task<T?> GetByIdAsync(Guid id);
    }
}
