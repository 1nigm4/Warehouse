namespace Warehouse.Domain.Enums
{
    public enum DocumentState
    {
        /// <summary>
        ///     Неопределенный
        /// </summary>
        Undefined = 0,
        
        /// <summary>
        ///     Не подписан
        /// </summary>
        NotSigned,
        
        /// <summary>
        ///     Подписан
        /// </summary>
        Signed,
    }
}