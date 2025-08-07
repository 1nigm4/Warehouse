namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="ReceiptDocument"/>
    /// </summary>
    public class ReceiptDocumentRepository(ApplicationDbContext context) : UniqueRepository<ReceiptDocument>(context), IReceiptDocumentRepository
    {
        public override async Task<bool> AnySameAsync(ReceiptDocument entity)
        {
            var receiptDocuments = await this.ListAsync();
            return receiptDocuments.Any(receiptDocument => receiptDocument.Number == entity.Number);
        }
    }
}