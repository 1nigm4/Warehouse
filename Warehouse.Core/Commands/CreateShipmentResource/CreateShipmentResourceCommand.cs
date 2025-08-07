namespace Warehouse.Core.Commands.CreateShipmentResource
{
    using Domain.Models;
    using MediatR;

    /// <summary>
    ///     Команда создания <see cref="ShipmentResource"/>
    /// </summary>
    public class CreateShipmentResourceCommand : IRequest
    {
        public CreateShipmentResourceCommand(
            long shipmentDocumentId,
            long resourceId,
            long unitId,
            decimal quantity)
        {
            if (shipmentDocumentId == default)
            {
                throw new Exception("Необходимо указать документ отгрузки");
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
            
            this.ShipmentDocumentId = shipmentDocumentId;
            this.ResourceId = resourceId;
            this.UnitId = unitId;
            this.Quantity = quantity;
        }

        /// <summary>
        ///     Идентификатор <see cref="ShipmentResource.ShipmentDocument"/>
        /// </summary>
        public long ShipmentDocumentId { get; }
        
        /// <summary>
        ///     Идентификатор <see cref="ShipmentResource.Resource"/>
        /// </summary>
        public long ResourceId { get; }
        
        /// <summary>
        ///     Идентификатор <see cref="ShipmentResource.Unit"/>
        /// </summary>
        public long UnitId { get; }
        
        /// <summary>
        ///     <inheritdoc cref="ShipmentResource.Quantity"/>
        /// </summary>
        public decimal Quantity { get; }
    }
}