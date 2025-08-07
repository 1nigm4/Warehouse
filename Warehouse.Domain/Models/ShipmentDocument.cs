namespace Warehouse.Domain.Models
{
    using Base;
    using Enums;

    /// <summary>
    ///     Документ отгрузки
    /// </summary>
    public class ShipmentDocument : Entity
    {
        /// <summary>
        ///     Номер
        /// </summary>
        public string Number { get; set; }
        
        /// <summary>
        ///     Клиент
        /// </summary>
        public Client Client { get; set; }
        
        /// <summary>
        ///     Дата
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        ///     Состояние
        /// </summary>
        public DocumentState State { get; set; }
    }
}