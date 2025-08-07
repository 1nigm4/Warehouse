namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="ShipmentDocument"/>
    /// </summary>
    public class ShipmentDocumentRepository(ApplicationDbContext context) : UniqueRepository<ShipmentDocument>(context), IShipmentDocumentRepository
    {
        public override async Task<bool> AnySameAsync(ShipmentDocument entity)
        {
            var shipmentDocuments = await this.ListAsync();
            return shipmentDocuments.Any(shipmentDocument => shipmentDocument.Number == entity.Number);
        }
    }
}