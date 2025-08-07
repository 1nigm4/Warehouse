namespace Warehouse.Core.Commands.CreateReceiptResource
{
    using Domain;
    using Domain.Models;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="CreateReceiptResourceCommand"/>
    /// </summary>
    public class CreateReceiptResourceCommandHandler : IRequestHandler<CreateReceiptResourceCommand>
    {
        private readonly IReceiptResourceRepository _receiptResourceRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReceiptDocumentRepository _receiptDocumentRepository;
        private readonly IResourceRepository _resourceRepository;
        private readonly IUnitRepository _unitRepository;
    
        public CreateReceiptResourceCommandHandler(
            IReceiptResourceRepository receiptResourceRepository,
            IUnitOfWork unitOfWork,
            IReceiptDocumentRepository receiptDocumentRepository,
            IResourceRepository resourceRepository,
            IUnitRepository unitRepository)
        {
            _receiptResourceRepository = receiptResourceRepository;
            _unitOfWork = unitOfWork;
            _receiptDocumentRepository = receiptDocumentRepository;
            _resourceRepository = resourceRepository;
            _unitRepository = unitRepository;
        }
    
        public async Task Handle(CreateReceiptResourceCommand request, CancellationToken cancellationToken)
        {
            var receiptDocument = await _receiptDocumentRepository.GetAsync(request.ReceiptDocumentId);
            if (receiptDocument == null)
            {
                throw new Exception($"Указанный документ поступления с идентификатором {request.ReceiptDocumentId} не найден");
            }
            
            var resource = await _resourceRepository.GetAsync(request.ResourceId);
            if (resource == null)
            {
                throw new Exception($"Указанный ресурс с идентификатором {request.ResourceId} не найден");
            }
            
            var unit = await _unitRepository.GetAsync(request.UnitId);
            if (unit == null)
            {
                throw new Exception($"Указанная единица измерения с идентификатором {request.UnitId} не найдена");
            }

            var receiptResource = new ReceiptResource
            {
                ReceiptDocument = receiptDocument,
                Resource = resource,
                Unit = unit,
                Quantity = request.Quantity
            };
            
            await _receiptResourceRepository.CreateAsync(receiptResource);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}