namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="Unit"/>
    /// </summary>
    public class UnitRepository(ApplicationDbContext context) : UniqueRepository<Unit>(context), IUnitRepository
    {
        public override async Task<bool> AnySameAsync(Unit entity)
        {
            var units = await this.ListAsync();
            return units.Any(unit => unit.Name == entity.Name);
        }
    }
}