namespace Warehouse.Domain.Models
{
    using Base;
    using Enums;

    /// <summary>
    ///     Единица измерения
    /// </summary>
    public class Unit : Entity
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