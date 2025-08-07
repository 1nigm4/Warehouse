namespace Warehouse.Core.Commands.ClientCommands.CreateClient
{
    using MediatR;
    using Warehouse.Domain.Models;

    /// <summary>
    ///     Команда создания <see cref="Client"/>
    /// </summary>
    public class CreateClientCommand : IRequest
    {
        public CreateClientCommand(string name, string address)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Необходимо указать наименование");
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                throw new Exception("Необходимо указать адрес");
            }
            
            this.Name = name;
            this.Address = address;
        }
        
        /// <summary>
        ///     <inheritdoc cref="Client.Name"/>
        /// </summary>
        public string Name { get; }
        
        /// <summary>
        ///     <inheritdoc cref="Client.Address"/>
        /// </summary>
        public string Address { get; }
    }
}