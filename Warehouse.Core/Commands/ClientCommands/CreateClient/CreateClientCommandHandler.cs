namespace Warehouse.Core.Commands.ClientCommands.CreateClient
{
    using MediatR;
    using Warehouse.Domain;
    using Warehouse.Domain.Models;
    using Warehouse.Domain.Repositories;

    /// <summary>
    ///     Обработчик команды <see cref="CreateClientCommand"/>
    /// </summary>
    public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand>
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
        {
            this._clientRepository = clientRepository;
            this._unitOfWork = unitOfWork;
        }

        public async Task Handle(CreateClientCommand request, CancellationToken cancellationToken)
        {
            var client = new Client
            {
                Name = request.Name,
                Address = request.Address,
            };
            
            await this._clientRepository.CreateAsync(client);
            await this._unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}