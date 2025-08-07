namespace Warehouse.Domain.Enums
{
    /// <summary>
    ///     Состояние
    /// </summary>
    public enum State
    {
        /// <summary>
        ///     Неопределенный
        /// </summary>
        Undefined = 0,
        
        /// <summary>
        ///     В работе
        /// </summary>
        InWork = 1,
        
        /// <summary>
        ///     В архиве
        /// </summary>
        Archived = 2,
    }
}