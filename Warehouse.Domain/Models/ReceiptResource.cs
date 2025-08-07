namespace Warehouse.Domain.Models
{
    using Base;

    /// <summary>
    ///     Ресурс поступления
    /// </summary>
    public class ReceiptResource : Entity
    {
        /// <summary>
        ///     Документ поступления
        /// </summary>
        public ReceiptDocument ReceiptDocument { get; set; }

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