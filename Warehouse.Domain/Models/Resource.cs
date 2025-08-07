namespace Warehouse.Domain.Models
{
    using Base;
    using Enums;

    /// <summary>
    ///     Ресурс
    /// </summary>
    public class Resource : Entity
    {
        /// <summary>
        ///     Наименование
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        ///     Состояние
        /// </summary>
        public State State { get; set; }
    }
}