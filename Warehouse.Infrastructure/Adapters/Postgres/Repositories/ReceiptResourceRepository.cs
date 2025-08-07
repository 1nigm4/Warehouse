namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="ReceiptResource"/>
    /// </summary>
    public class ReceiptResourceRepository(ApplicationDbContext context) : Repository<ReceiptResource>(context), IReceiptResourceRepository;
}