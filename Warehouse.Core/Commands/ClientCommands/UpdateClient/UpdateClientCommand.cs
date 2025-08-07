namespace Warehouse.Core.Commands.ClientCommands.UpdateClient
{
    using Domain.Enums;
    using Domain.Models;
    using MediatR;
    
    /// <summary>
    ///     Команда редактирования <see cref="Client"/>
    /// </summary>
    public class UpdateClientCommand : IRequest
    {
        public UpdateClientCommand(long id, string name, string address, State state)
        {
            if (id == default)
            {
                throw new Exception("Необходимо передать идентификатор");
            }
            
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Необходимо указать наименование");
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                throw new Exception("Необходимо указать адрес");
            }

            if (state == State.Undefined)
            {
                throw new Exception("Необходимо указать статус");
            }
            
            this.Id = id;
            this.Name = name;
            this.Address = address;
            this.State = state;
        }
        
        /// <summary>
        ///     <inheritdoc cref="Client.Id"/>
        /// </summary>
        public long Id { get; }
        
        /// <summary>
        ///     <inheritdoc cref="Client.Name"/>
        /// </summary>
        public string Name { get; }
        
        /// <summary>
        ///     <inheritdoc cref="Client.Address"/>
        /// </summary>
        public string Address { get; }
        
        /// <summary>
        ///     <inheritdoc cref="Client.State"/>
        /// </summary>
        public State State { get; }
    }
}