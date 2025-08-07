namespace Warehouse.Domain.Models
{
    using Base;

    /// <summary>
    ///     Баланс
    /// </summary>
    public class Balance : Entity
    {
        /// <summary>
        ///     Ресурс
        /// </summary>
        public Resource Resource { get; set; }
        
        /// <summary>
        ///     Единица измерения
        /// </summary>
        public Unit Unit { get; set; }
        
        /// <summary>
        ///     Количество
        /// </summary>
        public decimal Quantity { get; set; }
    }
}