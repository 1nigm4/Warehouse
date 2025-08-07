namespace Warehouse.Domain.Repositories.Base
{
    using Warehouse.Domain.Models.Base;

    /// <summary>
    ///     Базовый репозиторий
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности</typeparam>
    public interface IRepository<TEntity> where TEntity : Entity
    {
        /// <summary>
        ///     Получить сущности
        /// </summary>
        Task<IQueryable<TEntity>> ListAsync();
        
        /// <summary>
        ///     Получить сущность по идентификатору
        /// </summary>
        /// <param name="entityId">Идентификатор сущности</param>
        /// <returns></returns>
        Task<TEntity?> GetAsync(long entityId);
        
        /// <summary>
        ///     Создать сущность
        /// </summary>
        /// <param name="entity">Сущность</param>
        Task CreateAsync(TEntity entity);
        
        /// <summary>
        ///     Обновить сущность
        /// </summary>
        /// <param name="entity">Сущность</param>
        Task UpdateAsync(TEntity entity);
        
        /// <summary>
        ///     Удалить сущность
        /// </summary>
        /// <param name="entityId">Идентификатор сущности</param>
        /// <returns>True, если сущность удалена, иначе - False</returns>
        Task<bool> DeleteAsync(long entityId);
    }
}