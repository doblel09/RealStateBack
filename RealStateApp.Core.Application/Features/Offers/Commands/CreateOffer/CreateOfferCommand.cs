using AutoMapper;
using MediatR;
using RealStateApp.Core.Application.Dtos.Offer;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Domain.Entities;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace RealStateApp.Core.Application.Features.Offers.Commands.CreateOffer
{
    /// <summary>Hacer oferta a una propiedad</summary>
    public class CreateOfferCommand : IRequest<OfferDto>
    {
        /// <example>1500000.00</example>
        [SwaggerSchema(Description ="Monto de la oferta")]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; }
        /// <example>Pending</example>
        [SwaggerSchema(Description = "Estado de la oferta - siempre se crea Pending", ReadOnly = true)]
        public OfferStatus Status { get; set; }

        /// <example>2</example>
        [SwaggerSchema(Description = "Id de la propiedad que se hace la oferta")]
        public int PropertyId { get; set; }
        /// <summary>Ignorado: se toma del token del usuario autenticado.</summary>
        [SwaggerSchema(Description = "Ignorado: se toma del usuario autenticado", ReadOnly = true)]
        public string? CustomerId { get; set; }
        /// <summary>Ignorado: se toma del agente de la propiedad.</summary>
        [SwaggerSchema(Description = "Ignorado: se toma del agente de la propiedad", ReadOnly = true)]
        public string? AgentId { get; set; }
    }

    public class CreateOfferCommandHandler : IRequestHandler<CreateOfferCommand, OfferDto>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public CreateOfferCommandHandler(IOfferRepository offerRepository, IPropertyRepository propertyRepository, ICurrentUserService currentUser, IMapper mapper)
        {
            _offerRepository = offerRepository;
            _propertyRepository = propertyRepository;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<OfferDto> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
        {
            var customerId = _currentUser.UserId ?? throw new ApiException("You must be logged in to make an offer", (int)HttpStatusCode.Unauthorized);
            var property = await _propertyRepository.GetByIdAsync(request.PropertyId) ?? throw new ApiException("Property not found", (int)HttpStatusCode.BadRequest);

            // Never trust ids from the body: the offer belongs to the caller and to the property's agent.
            request.CustomerId = customerId;
            request.AgentId = property.AgentId;

            var offer = await _offerRepository.AddAsync(_mapper.Map<Offer>(request));
            return _mapper.Map<OfferDto>(offer);
        }
    }
}
