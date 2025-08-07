namespace Warehouse.Domain.Models
{
    using Base;
    using Enums;

    /// <summary>
    ///     Клиент
    /// </summary>
    public class Client : Entity
    {
        /// <summary>
        ///     Наименование
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        ///     Адрес
        /// </summary>
        public string Address { get; set; }
        
        /// <summary>
        ///     Состояние
        /// </summary>
        public State State { get; set; }
    }
}