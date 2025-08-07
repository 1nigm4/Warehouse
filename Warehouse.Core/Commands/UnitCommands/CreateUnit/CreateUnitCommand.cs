namespace Warehouse.Core.Commands.UnitCommands.CreateUnit
{
    using MediatR;
    using Unit = Domain.Models.Unit;

    /// <summary>
    ///     Команда создания <see cref="Unit"/>
    /// </summary>
    public class CreateUnitCommand : IRequest
    {
        public CreateUnitCommand(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Необходимо указать наименование");
            }
            
            this.Name = name;
        }
        
        /// <summary>
        ///     <inheritdoc cref="Unit.Name"/>
        /// </summary>
        public string Name { get; }
    }
}