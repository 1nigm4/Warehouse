namespace Warehouse.Core.Queries.ClientQueries.ClientsList
{
    using Domain.Repositories;
    using FluentResults;
    using MediatR;
    using Models;

    /// <summary>
    ///     Обработчик запроса <see cref="ClientsListClientCommand"/>
    /// </summary>
    public class ClientsListQueryHandler : IRequestHandler<ClientsListClientCommand, Result<ClientDto[]>>
    {
        private readonly IClientRepository _clientRepository;
    
        public ClientsListQueryHandler(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }
    
        public async Task<Result<ClientDto[]>> Handle(ClientsListClientCommand request, CancellationToken cancellationToken)
        {
            var query = await _clientRepository.ListAsync();
            var clients = query
                .
                .Select(client => new ClientDto
                {
                    Id = client.Id,
                    Name = client.Name,
                    Address = client.Address,
                })
                .ToArray();
            
            return Result.Ok(clients);
        }
    }
}