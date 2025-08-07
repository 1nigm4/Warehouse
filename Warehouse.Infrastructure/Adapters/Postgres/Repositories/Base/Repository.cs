namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories.Base
{
    using Domain.Models.Base;
    using Domain.Repositories.Base;

    /// <summary>
    ///     <inheritdoc cref="IRepository{TEntity}"/>
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности</typeparam>
    public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        protected Repository(ApplicationDbContext context)
        {
            this.Context = context;
        }
        
        /// <summary>
        ///     Контекст базы данных
        /// </summary>
        protected ApplicationDbContext Context { get; }

        public Task<IQueryable<TEntity>> ListAsync()
        {
            var query = this.Context.Set<TEntity>()
                .AsQueryable();
            
            return Task.FromResult(query);
        }

        public async Task<TEntity?> GetAsync(long entityId)
        {
            return await this.Context.Set<TEntity>()
                .FindAsync(entityId);
        }

        public virtual async Task CreateAsync(TEntity entity)
        {
            await this.Context.AddAsync(entity);
        }

        public virtual Task UpdateAsync(TEntity entity)
        {
            this.Context.Update(entity);
            return Task.CompletedTask;
        }

        public async Task<bool> DeleteAsync(long entityId)
        {
            var entity = await this.GetAsync(entityId);
            if (entity == null)
            {
                return false;
            }
            
            this.Context.Remove(entity);
            return true;
        }
    }
}