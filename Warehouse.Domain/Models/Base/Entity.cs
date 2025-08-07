namespace Warehouse.Domain.Models.Base
{
    /// <summary>
    ///     Базовая сущность
    /// </summary>
    public abstract class Entity
    {
        /// <summary>
        ///     Идентификатор
        /// </summary>
        public long Id { get; set; }
    }
}