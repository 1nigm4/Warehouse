namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories.Base
{
    using Domain.Models.Base;
    using Domain.Repositories.Base;

    /// <summary>
    ///     Репозиторий уникальных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности</typeparam>
    public abstract class UniqueRepository<TEntity>(ApplicationDbContext context)
        : Repository<TEntity>(context), IUniqueRepository<TEntity>
        where TEntity : Entity
    {
        public override async Task CreateAsync(TEntity entity)
        {
            if (await this.AnySameAsync(entity))
            {
                throw new Exception("Невозможно создать сущность идентичную с другой");
            }
            
            await base.CreateAsync(entity);
        }

        public override async Task UpdateAsync(TEntity entity)
        {
            if (await this.AnySameAsync(entity))
            {
                throw new Exception("Невозможно редактировать сущность идентичную с другой");
            }
            
            await base.UpdateAsync(entity);
        }

        public abstract Task<bool> AnySameAsync(TEntity entity);
    }
}