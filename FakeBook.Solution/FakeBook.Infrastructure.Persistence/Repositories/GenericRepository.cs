using System.Linq.Expressions;
using FakeBook.Application.Interfaces;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Repositorio genérico que implementa operaciones básicas de persistencia (CRUD)
    /// sobre cualquier entidad del contexto <see cref="FakeBookDbContext"/>.
    /// </summary>
    /// <typeparam name="TEntity">Tipo de entidad sobre la cual opera el repositorio.</typeparam>
    public class GenericRepository<TEntity>(FakeBookDbContext context) : IGenericRepository<TEntity>
        where TEntity : class
    {
        protected readonly DbSet<TEntity> _entities = context.Set<TEntity>();

        /// <summary>
        /// Agrega una nueva entidad a la base de datos.
        /// </summary>
        /// <param name="entity">Entidad a insertar.</param>
        /// <returns>La entidad agregada.</returns>
        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            await _entities.AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// Actualiza una entidad existente en la base de datos.
        /// </summary>
        /// <param name="entity">Entidad con los nuevos valores.</param>
        /// <param name="id">Identificador de la entidad a actualizar.</param>
        public virtual async Task UpdateAsync(TEntity entity, int id)
        {
            var entry = await _entities.FindAsync(id);
            if (entry != null)
            {
                context.Entry(entry).CurrentValues.SetValues(entity);
                await context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Elimina una entidad de la base de datos.
        /// </summary>
        /// <param name="entity">Entidad a eliminar.</param>
        public virtual async Task DeleteAsync(TEntity entity)
        {
            _entities.Remove(entity);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene una entidad por su identificador.
        /// </summary>
        /// <param name="id">Identificador único de la entidad.</param>
        /// <returns>Entidad encontrada o null si no existe.</returns>
        public virtual async Task<TEntity> GetByIdAsync(int id)
        {
            return (await _entities.FindAsync(id))!;
        }

        /// <summary>
        /// Obtiene todas las entidades del tipo especificado.
        /// </summary>
        /// <returns>Lista con todas las entidades.</returns>
        public virtual async Task<List<TEntity>> GetAllAsync()
        {
            return await _entities.ToListAsync();
        }

        /// <summary>
        /// Obtiene todas las entidades incluyendo las propiedades de navegación especificadas.
        /// </summary>
        /// <param name="properties">Lista de nombres de propiedades de navegación a incluir.</param>
        /// <returns>Lista de entidades con sus relaciones cargadas.</returns>
        public virtual async Task<List<TEntity>> GetAllWithIncludeAsync(List<string> properties)
        {
            var query = _entities.AsQueryable();

            foreach (var property in properties)
            {
                query = query.Include(property);
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Busca entidades que cumplan con una condición específica.
        /// </summary>
        /// <param name="filter">Expresión lambda que define el criterio de búsqueda.</param>
        /// <returns>Lista de entidades que coinciden con el filtro.</returns>
        public virtual async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> filter)
        {
            return await _entities.Where(filter).ToListAsync();
        }

        /// <summary>
        /// Busca la primera entidad que cumpla con una condición específica.
        /// </summary>
        /// <param name="filter">Expresión lambda que define el criterio de búsqueda.</param>
        /// <returns>Primera entidad encontrada o null si no existe.</returns>
        public virtual async Task<TEntity> FindFirstAsync(Expression<Func<TEntity, bool>> filter)
        {
            return (await _entities.FirstOrDefaultAsync(filter))!;
        }

        /// <summary>
        /// Verifica si existe alguna entidad que cumpla con una condición específica.
        /// </summary>
        /// <param name="filter">Expresión lambda que define el criterio de búsqueda.</param>
        /// <returns>True si existe al menos una coincidencia; de lo contrario, False.</returns>
        public virtual async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> filter)
        {
            return await _entities.AnyAsync(filter);
        }
    }
}
