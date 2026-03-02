using System.Linq.Expressions;

namespace FakeBook.Application.Interfaces;

public interface IGenericRepository<TEntity> where TEntity : class 
{
    Task<TEntity> AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entity, int id);
    Task DeleteAsync(TEntity entity);
    Task<TEntity> GetByIdAsync(int id);
    Task<List<TEntity>> GetAllAsync();
    Task<List<TEntity>> GetAllWithIncludeAsync(List<string> properties);
    Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> filter);
    Task<TEntity> FindFirstAsync(Expression<Func<TEntity, bool>> filter);
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> filter);
}