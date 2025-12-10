using System.Linq.Expressions;
using HCafe.Data.DbContxt;
using HCafe.Data.Entities.Base;
using HCafe.Data.Repositiry;
using Microsoft.EntityFrameworkCore;

namespace HCafe.Data.Repository;

public class Repository<T> (ApplicationDbContext _contaxt) : IRepository<T> where T : BaseEntity
{
    public async Task AddAsync(T entity)
    {
       await _contaxt
            .Set<T>()
            .AddAsync(entity);
         await _contaxt
            .SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _contaxt
            .Set<T>()
            .Remove(entity);
        await _contaxt
            .SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _contaxt
            .Set<T>()
            .Update(entity);
        await _contaxt
            .SaveChangesAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
      return await _contaxt
          .Set<T>()
          .SingleOrDefaultAsync(x=> x.Id == id);
      
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _contaxt
            .Set<T>()
            .ToListAsync();
    }

    public List<T> GetWithInclude(params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _contaxt.Set<T>();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return  query.ToList();
    }
}

