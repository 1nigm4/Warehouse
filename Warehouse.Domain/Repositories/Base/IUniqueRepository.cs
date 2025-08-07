namespace Warehouse.Domain.Repositories.Base
{
    using Models.Base;

    /// <summary>
    ///     Интерфейс репозитория с уникальными сущностями
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности</typeparam>
    public interface IUniqueRepository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        /// <summary>
        ///     Содержит ли такую же сущность
        /// </summary>
        /// <param name="entity">Сущность</param>
        /// <returns>True, если содержит такую же сущность, иначе False</returns>
        Task<bool> AnySameAsync(TEntity entity);
    }
}