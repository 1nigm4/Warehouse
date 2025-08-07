namespace Warehouse.Core.Commands.ClientCommands.RemoveClient
{
    using Domain.Models;
    using MediatR;
    
    /// <summary>
    ///     Команда удаления <see cref="Client"/>
    /// </summary>
    public class RemoveClientCommand : IRequest
    {
        public RemoveClientCommand(long id)
        {
            if (id == default)
            {
                throw new Exception("Необходимо передать идентификатор");
            }
            
            this.Id = id;
        }
        
        public long Id { get; }
    }
}