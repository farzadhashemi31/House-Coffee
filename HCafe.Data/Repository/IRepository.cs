using System.Linq.Expressions;

namespace HCafe.Data.Repositiry;

public interface IRepository<T>
{
    Task AddAsync(T entity);
    Task DeleteAsync(T entity);
    Task UpdateAsync(T entity);
    Task<T?> GetByIdAsync(int id); 
    Task<List<T>> GetAllAsync();
    List<T> GetWithInclude(params Expression<Func<T, object>>[] includes);
}