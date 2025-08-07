namespace Warehouse.Core.Commands.CreateShipmentDocument
{
    using Domain;
    using Domain.Enums;
    using Domain.Models;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="CreateShipmentDocumentCommand"/>
    /// </summary>
    public class CreateShipmentDocumentCommandHandler : IRequestHandler<CreateShipmentDocumentCommand>
    {
        private readonly IShipmentDocumentRepository _shipmentDocumentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClientRepository _clientRepository;
    
        public CreateShipmentDocumentCommandHandler(
            IShipmentDocumentRepository shipmentDocumentRepository,
            IUnitOfWork unitOfWork,
            IClientRepository clientRepository)
        {
            _shipmentDocumentRepository = shipmentDocumentRepository;
            _unitOfWork = unitOfWork;
            _clientRepository = clientRepository;
        }
    
        public async Task Handle(CreateShipmentDocumentCommand request, CancellationToken cancellationToken)
        {
            var client = await _clientRepository.GetAsync(request.ClientId);
            if (client == null)
            {
                throw new Exception($"Указанный клиент с идентификатором {request.ClientId} не найден");
            }

            var shipmentDocument = new ShipmentDocument
            {
                Number = request.Number,
                Client = client,
                Date = request.Date,
                State = DocumentState.NotSigned,
            };
            
            await _shipmentDocumentRepository.CreateAsync(shipmentDocument);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}