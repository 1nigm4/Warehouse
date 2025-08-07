namespace Warehouse.Core.Commands.ClientCommands.UpdateClient
{
    using Domain;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="UpdateClientCommand"/>
    /// </summary>
    public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand>
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUnitOfWork _unitOfWork;
    
        public UpdateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
        {
            _clientRepository = clientRepository;
            _unitOfWork = unitOfWork;
        }
    
        public async Task Handle(UpdateClientCommand request, CancellationToken cancellationToken)
        {
            var client = await _clientRepository.GetAsync(request.Id);
            if (client == null)
            {
                throw new Exception($"Указанный клиент с идентификатором {request.Id} не найден");
            }
            
            client.Name = request.Name;
            client.Address = request.Address;
            client.State = request.State;
            
            await _clientRepository.UpdateAsync(client);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}