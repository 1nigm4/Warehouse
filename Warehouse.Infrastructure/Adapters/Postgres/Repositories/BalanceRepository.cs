namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="Balance"/>
    /// </summary>
    public class BalanceRepository(ApplicationDbContext context) : Repository<Balance>(context), IBalanceRepository;
}