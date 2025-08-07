namespace Warehouse.Core.Commands.CreateReceiptResource
{
    using Domain.Models;
    using MediatR;

    /// <summary>
    ///     Команда создания <see cref="ReceiptResource"/>
    /// </summary>
    public class CreateReceiptResourceCommand : IRequest
    {
        public CreateReceiptResourceCommand(
            long receiptDocumentId,
            long resourceId,
            long unitId,
            decimal quantity)
        {
            if (receiptDocumentId == default)
            {
                throw new Exception("Необходимо указать документ поступления");
            }
            
            if (resourceId == default)
            {
                throw new Exception("Необходимо указать ресурс");
            }
            
            if (unitId == default)
            {
                throw new Exception("Необходимо указать единицу измерения");
            }
            
            if (quantity <= 0)
            {
                throw new Exception("Необходимо указать количество");
            }
            
            this.ReceiptDocumentId = receiptDocumentId;
            this.ResourceId = resourceId;
            this.UnitId = unitId;
            this.Quantity = quantity;
        }

        /// <summary>
        ///     Идентификатор <see cref="ReceiptResource.ReceiptDocument"/>
        /// </summary>
        public long ReceiptDocumentId { get; }
        
        /// <summary>
        ///     Идентификатор <see cref="ReceiptResource.Resource"/>
        /// </summary>
        public long ResourceId { get; }
        
        /// <summary>
        ///     Идентификатор <see cref="ReceiptResource.Unit"/>
        /// </summary>
        public long UnitId { get; }
        
        /// <summary>
        ///     <inheritdoc cref="ReceiptResource.Quantity"/>
        /// </summary>
        public decimal Quantity { get; }
    }
}