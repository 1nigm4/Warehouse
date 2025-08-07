namespace Warehouse.Core.Commands.CreateShipmentResource
{
    using Domain;
    using Domain.Models;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="CreateShipmentResourceCommand"/>
    /// </summary>
    public class CreateShipmentResourceCommandHandler : IRequestHandler<CreateShipmentResourceCommand>
    {
        private readonly IShipmentResourceRepository _shipmentResourceRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IShipmentDocumentRepository _shipmentDocumentRepository;
        private readonly IResourceRepository _resourceRepository;
        private readonly IUnitRepository _unitRepository;
    
        public CreateShipmentResourceCommandHandler(
            IShipmentResourceRepository shipmentResourceRepository,
            IUnitOfWork unitOfWork,
            IShipmentDocumentRepository shipmentDocumentRepository,
            IResourceRepository resourceRepository,
            IUnitRepository unitRepository)
        {
            _shipmentResourceRepository = shipmentResourceRepository;
            _unitOfWork = unitOfWork;
            _shipmentDocumentRepository = shipmentDocumentRepository;
            _resourceRepository = resourceRepository;
            _unitRepository = unitRepository;
        }
    
        public async Task Handle(CreateShipmentResourceCommand request, CancellationToken cancellationToken)
        {
            var shipmentDocument = await _shipmentDocumentRepository.GetAsync(request.ShipmentDocumentId);
            if (shipmentDocument == null)
            {
                throw new Exception($"Указанный документ отгрузки с идентификатором {request.ShipmentDocumentId} не найден");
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

            var shipmentResource = new ShipmentResource
            {
                ShipmentDocument = shipmentDocument,
                Resource = resource,
                Unit = unit,
                Quantity = request.Quantity,
            };
            
            await _shipmentResourceRepository.CreateAsync(shipmentResource);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}