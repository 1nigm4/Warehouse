namespace Warehouse.Core.Commands.CreateShipmentDocument
{
    using Domain.Models;
    using MediatR;
    
    /// <summary>
    ///     Команда создания <see cref="ShipmentDocument"/>
    /// </summary>
    public class CreateShipmentDocumentCommand : IRequest
    {
        public CreateShipmentDocumentCommand(string number, long clientId, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                throw new Exception("Необходимо указать номер");
            }

            if (clientId == default)
            {
                throw new Exception("Необходимо указать клиента");
            }

            if (date == default)
            {
                throw new Exception("Необходимо указать дату");
            }
            
            this.Number = number;
            this.ClientId = clientId;
            this.Date = date;
        }
        
        /// <summary>
        ///     <inheritdoc cref="ShipmentDocument.Number"/>
        /// </summary>
        public string Number { get; }
        
        /// <summary>
        ///     Идентификатор <see cref="ShipmentDocument.Client"/>
        /// </summary>
        public long ClientId { get; }
        
        /// <summary>
        ///     <inheritdoc cref="ShipmentDocument.Date"/>
        /// </summary>
        public DateTime Date { get; }
    }
}