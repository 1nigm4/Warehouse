namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="Resource"/>
    /// </summary>
    public class ResourceRepository(ApplicationDbContext context) : UniqueRepository<Resource>(context), IResourceRepository
    {
        public override async Task<bool> AnySameAsync(Resource entity)
        {
            var resources = await this.ListAsync();
            return resources.Any(resource => resource.Name == entity.Name);
        }
    }
}