namespace Warehouse.Infrastructure.Adapters.Postgres.Repositories
{
    using Base;
    using Domain.Models;
    using Domain.Repositories;

    /// <summary>
    ///     Репозиторий сущности <see cref="Client"/>
    /// </summary>
    public class ClientRepository(ApplicationDbContext context) : UniqueRepository<Client>(context), IClientRepository
    {
        public override async Task<bool> AnySameAsync(Client entity)
        {
            var clients = await this.ListAsync();
            return clients.Any(client => client.Name == entity.Name);
        }
    }
}