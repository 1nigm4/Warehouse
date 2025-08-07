namespace Warehouse.Core.Commands.UnitCommands.CreateUnit
{
    using MediatR;
    using Warehouse.Domain;
    using Warehouse.Domain.Repositories;
    using Unit = Domain.Models.Unit;

    /// <summary>
    ///     Обработчик команды <see cref="CreateUnitCommand"/>
    /// </summary>
    public class CreateUnitCommandHandler : IRequestHandler<CreateUnitCommand>
    {
        private readonly IUnitRepository _unitRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUnitCommandHandler(IUnitRepository unitRepository, IUnitOfWork unitOfWork)
        {
            _unitRepository = unitRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(CreateUnitCommand request, CancellationToken cancellationToken)
        {
            var unit = new Unit
            {
                Name = request.Name,
            };
            
            await _unitRepository.CreateAsync(unit);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}