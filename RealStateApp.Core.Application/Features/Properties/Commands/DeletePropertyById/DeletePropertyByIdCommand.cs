using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;

using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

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
        private readonly IMapper _mapper;
        private readonly IImageManagerService _imageManagerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeletePropertyByIdCommandHandler(IPropertyRepository propertyRepository, IMapper mapper, IImageManagerService imageManagerService, IHttpContextAccessor httpContextAccessor)
        {
            _propertyRepository = propertyRepository;
            _mapper = mapper;
            _imageManagerService = imageManagerService;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<bool> Handle(DeletePropertyByIdCommand request, CancellationToken cancellationToken)
        {
            var property = await _propertyRepository.GetByIdAsync(request.Id) ?? throw new ApiException("Property not found",(int)HttpStatusCode.BadRequest);

            var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirst("uid")?.Value;

            if (property.AgentId != currentUserId)
            {
                throw new ApiException("You are not the owner of this property", (int)HttpStatusCode.Forbidden);
            }

            foreach (var image in property.Images)
            {
                await _imageManagerService.DeleteAsync(image);
            }

            await _propertyRepository.DeleteAsync(property);
            return true;
        }
    }
}
