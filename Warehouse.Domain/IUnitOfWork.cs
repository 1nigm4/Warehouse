namespace Warehouse.Domain
{
    /// <summary>
    ///     Единица задачи
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        ///     Сохранить изменения
        /// </summary>
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}