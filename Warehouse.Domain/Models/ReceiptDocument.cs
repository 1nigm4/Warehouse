namespace Warehouse.Domain.Models
{
    using Base;

    /// <summary>
    ///     Документ поступления
    /// </summary>
    public class ReceiptDocument : Entity
    {
        /// <summary>
        ///     Номер
        /// </summary>
        public string Number { get; set; }
        
        /// <summary>
        ///     Дата
        /// </summary>
        public DateTime Date { get; set; }
    }
}