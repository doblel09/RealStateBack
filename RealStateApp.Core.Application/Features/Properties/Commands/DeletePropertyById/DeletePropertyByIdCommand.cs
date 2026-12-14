using MediatR;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace RealStateApp.Core.Application.Features.Properties.Commands.DeletePropertyById
{
    /// <summary>
    /// Parametros para eliminar una propiedad
    /// </summary>
    public class DeletePropertyByIdCommand : IRequest<bool>
    {
        /// <example>2</example>
        [SwaggerParameter(Description = "Id de propiedad")]
        public required int Id { get; set; }
    }

    public class DeletePropertyByIdCommandHandler : IRequestHandler<DeletePropertyByIdCommand, bool>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IImageManagerService _imageManagerService;
        private readonly ICurrentUserService _currentUser;

        public DeletePropertyByIdCommandHandler(IPropertyRepository propertyRepository, IImageManagerService imageManagerService, ICurrentUserService currentUser)
        {
            _propertyRepository = propertyRepository;
            _imageManagerService = imageManagerService;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(DeletePropertyByIdCommand request, CancellationToken cancellationToken)
        {
            var property = await _propertyRepository.GetByIdAsync(request.Id) ?? throw new ApiException("Property not found", (int)HttpStatusCode.NotFound);

            // Only the listing's agent or an Admin may delete it.
            if (property.AgentId != _currentUser.UserId && !_currentUser.IsInRole(Roles.Admin.ToString()))
            {
                throw new ApiException("You are not the owner of this property", (int)HttpStatusCode.Forbidden);
            }

            foreach (var image in property.Images ?? [])
            {
                await _imageManagerService.DeleteAsync(image);
            }

            await _propertyRepository.DeleteAsync(property);
            return true;
        }
    }
}
