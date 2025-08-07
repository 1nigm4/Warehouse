namespace Warehouse.Core.Commands.CreateReceiptDocument
{
    using Domain.Models;
    using MediatR;

    /// <summary>
    ///     Команда создания <see cref="ReceiptDocument"/>
    /// </summary>
    public class CreateReceiptDocumentCommand : IRequest
    {
        public CreateReceiptDocumentCommand(string number, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                throw new Exception("Необходимо указать номер");
            }

            if (date == default)
            {
                throw new Exception("Необходимо указать дату");
            }
            
            this.Number = number;
            this.Date = date;
        }
        
        /// <summary>
        ///     <inheritdoc cref="ReceiptDocument.Number"/>
        /// </summary>
        public string Number { get; }
        
        /// <summary>
        ///     <inheritdoc cref="ReceiptDocument.Date"/>
        /// </summary>
        public DateTime Date { get; }
    }
}