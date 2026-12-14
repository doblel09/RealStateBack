using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Dtos.Offer;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace RealStateApp.Core.Application.Features.Offers.Queries.GetAllOffers
{
    /// <summary>
    /// Obtiene todas las ofertas hechas a una propiedad con el id de la propiedad.
    /// Solo el agente de la propiedad o un Admin.
    /// </summary>
    public class GetAllOffersQuery : IRequest<List<OfferDto>>
    {
        /// <example>2</example>
        [SwaggerParameter(Description ="Id de la propiedad")]
        public required int PropertyId { get; set; }
    }

    public class GetAllOffersQueryHandler : IRequestHandler<GetAllOffersQuery, List<OfferDto>>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public GetAllOffersQueryHandler(IOfferRepository offerRepository, IPropertyRepository propertyRepository, ICurrentUserService currentUser, IMapper mapper)
        {
            _offerRepository = offerRepository;
            _propertyRepository = propertyRepository;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<List<OfferDto>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
        {
            var property = await _propertyRepository.GetByIdAsync(request.PropertyId) ?? throw new ApiException("Property not found", (int)HttpStatusCode.NotFound);

            if (property.AgentId != _currentUser.UserId && !_currentUser.IsInRole(Roles.Admin.ToString()))
            {
                throw new ApiException("You are not allowed to see the offers of this property", (int)HttpStatusCode.Forbidden);
            }

            var offers = await _offerRepository.GetAllQuery()
                .Where(o => o.PropertyId == request.PropertyId)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<OfferDto>>(offers);
        }
    }
}
