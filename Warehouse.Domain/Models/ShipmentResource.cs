namespace Warehouse.Domain.Models
{
    using Base;

    /// <summary>
    ///     Ресурс отгрузки
    /// </summary>
    public class ShipmentResource : Entity
    {
        /// <summary>
        ///     Документ отгрузки
        /// </summary>
        public ShipmentDocument ShipmentDocument { get; set; }
        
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