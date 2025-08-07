namespace Warehouse.Core.Commands.CreateReceiptDocument
{
    using Domain;
    using Domain.Models;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="CreateReceiptDocumentCommand"/>
    /// </summary>
    public class CreateReceiptDocumentCommandHandler : IRequestHandler<CreateReceiptDocumentCommand>
    {
        private readonly IReceiptDocumentRepository _receiptDocumentRepository;
        private readonly IUnitOfWork _unitOfWork;
    
        public CreateReceiptDocumentCommandHandler(
            IReceiptDocumentRepository receiptDocumentRepository,
            IUnitOfWork unitOfWork)
        {
            _receiptDocumentRepository = receiptDocumentRepository;
            _unitOfWork = unitOfWork;
        }
    
        public async Task Handle(CreateReceiptDocumentCommand request, CancellationToken cancellationToken)
        {
            var receiptDocument = new ReceiptDocument
            {
                Number = request.Number,
                Date = request.Date,
            };
            
            await _receiptDocumentRepository.CreateAsync(receiptDocument);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}