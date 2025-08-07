namespace Warehouse.Core.Commands.CreateResource
{
    using Domain;
    using Domain.Enums;
    using Domain.Models;
    using Domain.Repositories;
    using MediatR;

    /// <summary>
    ///     Обработчик команды <see cref="CreateResourceCommand"/>
    /// </summary>
    public class CreateResourceCommandHandler : IRequestHandler<CreateResourceCommand>
    {
        private readonly IResourceRepository _resourceRepository;
        private readonly IUnitOfWork  _unitOfWork;

        public CreateResourceCommandHandler(
            IResourceRepository resourceRepository,
            IUnitOfWork unitOfWork)
        {
            _resourceRepository = resourceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(CreateResourceCommand request, CancellationToken cancellationToken)
        {
            var resource = new Resource
            {
                Name = request.Name,
                State = State.InWork,
            };
            
            await _resourceRepository.CreateAsync(resource);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}