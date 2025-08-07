namespace Warehouse.Core.Commands.CreateResource
{
    using Domain.Models;
    using MediatR;

    /// <summary>
    ///     Команда создания <see cref="Resource"/>
    /// </summary>
    public class CreateResourceCommand : IRequest
    {
        public CreateResourceCommand(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Необходимо указать наименование");
            }
            
            this.Name = name;
        }
        
        /// <summary>
        ///     <inheritdoc cref="Resource.Name"/>
        /// </summary>
        public string Name { get; }
    }
}