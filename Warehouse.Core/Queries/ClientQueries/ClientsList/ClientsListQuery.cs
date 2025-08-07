namespace Warehouse.Core.Queries.ClientQueries.ClientsList
{
    using Domain;
    using Domain.Models;

    /// <summary>
    ///     Запрос списка <see cref="Client"/>
    /// </summary>
    public class ClientsListClientCommand(int pageIndex, int pageSize) : ListQuery(pageIndex, pageSize);
}