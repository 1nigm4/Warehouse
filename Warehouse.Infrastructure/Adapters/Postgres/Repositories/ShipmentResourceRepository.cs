namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="ShipmentResource"/>
    /// </summary>
    public class ShipmentResourceRepository(ApplicationDbContext context) : Repository<ShipmentResource>(context), IShipmentResourceRepository;
}