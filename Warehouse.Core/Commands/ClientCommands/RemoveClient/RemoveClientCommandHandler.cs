namespace Warehouse.Core.Commands.ClientCommands.RemoveClient
{
    using Domain;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="RemoveClientCommand"/>
    /// </summary>
    public class RemoveClientCommandHandler : IRequestHandler<RemoveClientCommand>
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUnitOfWork _unitOfWork;
    
        public RemoveClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
        {
            _clientRepository = clientRepository;
            _unitOfWork = unitOfWork;
        }
    
        public async Task Handle(RemoveClientCommand request, CancellationToken cancellationToken)
        {
            var hasBeenRemoved = await _clientRepository.DeleteAsync(request.Id);
            if (!hasBeenRemoved)
            {
                throw new Exception($"Клиент с идентификатором {request.Id} не был удален");
            }
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}