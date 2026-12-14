using AutoMapper;
using MediatR;
using RealStateApp.Core.Application.Dtos.Offer;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using System.Net;

namespace RealStateApp.Core.Application.Features.Offers.Queries.GetOfferById
{
    /// <summary>
    /// Obtiene una oferta con el id de la oferta.
    /// Solo el cliente que la hizo, el agente de la propiedad o un Admin.
    /// </summary>
    public class GetOfferByIdQuery : IRequest<OfferDto>
    {
        /// <example>2</example>
        public required int Id { get; set; }
    }

    public class GetOfferByIdQueryHandler : IRequestHandler<GetOfferByIdQuery, OfferDto>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public GetOfferByIdQueryHandler(IOfferRepository offerRepository, ICurrentUserService currentUser, IMapper mapper)
        {
            _offerRepository = offerRepository;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<OfferDto> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
        {
            var offer = await _offerRepository.GetByIdAsync(request.Id) ?? throw new ApiException("Offer not found", (int)HttpStatusCode.NotFound);

            var userId = _currentUser.UserId;
            var canSee = offer.CustomerId == userId
                || offer.AgentId == userId
                || _currentUser.IsInRole(Roles.Admin.ToString());

            if (!canSee)
            {
                throw new ApiException("You are not allowed to see this offer", (int)HttpStatusCode.Forbidden);
            }

            return _mapper.Map<OfferDto>(offer);
        }
    }
}
