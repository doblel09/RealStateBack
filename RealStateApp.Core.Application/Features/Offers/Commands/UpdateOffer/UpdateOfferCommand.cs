using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Dtos.Offer;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Domain.Entities;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace RealStateApp.Core.Application.Features.Offers.Commands.UpdateOffer
{
    /// <summary>
    /// Actualizar oferta. El cliente dueño de la oferta solo puede cambiar el monto (mientras este Pending);
    /// el agente de la propiedad solo puede cambiar el estado.
    /// </summary>
    public class UpdateOfferCommand : IRequest<OfferDto>
    {
        /// <example>4</example>
        [SwaggerSchema(Description ="Id de la oferta")]
        public int Id { get; set; }
        /// <example>1500000.00</example>
        [SwaggerSchema(Description = "Monto de la oferta (solo cliente)")]
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        /// <example>2</example>
        [SwaggerSchema(Description = "Estado de la oferta (solo agente): 0 Pending, 1 Rejected, 2 Accepted")]
        public int Status { get; set; }
        /// <summary>Ignorado: no se puede cambiar.</summary>
        public int PropertyId { get; set; }
        /// <summary>Ignorado: no se puede cambiar.</summary>
        public string? CustomerId { get; set; }
        /// <summary>Ignorado: no se puede cambiar.</summary>
        public string? AgentId { get; set; }
    }

    public class UpdateOfferCommandHandler : IRequestHandler<UpdateOfferCommand, OfferDto>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public UpdateOfferCommandHandler(IOfferRepository offerRepository, IPropertyRepository propertyRepository, ICurrentUserService currentUser, IMapper mapper)
        {
            _offerRepository = offerRepository;
            _propertyRepository = propertyRepository;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<OfferDto> Handle(UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new ApiException("You must be logged in", (int)HttpStatusCode.Unauthorized);
            var offer = await _offerRepository.GetByIdAsync(request.Id) ?? throw new ApiException("Offer not found", (int)HttpStatusCode.NotFound);
            var property = await _propertyRepository.GetByIdAsync(offer.PropertyId) ?? throw new ApiException("Property not found", (int)HttpStatusCode.NotFound);

            var changedOffers = new List<Offer> { offer };

            if (_currentUser.IsInRole(Roles.Agent.ToString()) && property.AgentId == userId)
            {
                // The property's agent decides on the offer: only the status changes.
                var newStatus = (OfferStatus)request.Status;

                if (newStatus == OfferStatus.Accepted && offer.Status != OfferStatus.Accepted)
                {
                    var otherOffers = await _offerRepository.GetAllQuery()
                        .Where(o => o.PropertyId == offer.PropertyId && o.Id != offer.Id)
                        .ToListAsync(cancellationToken);

                    if (otherOffers.Any(o => o.Status == OfferStatus.Accepted))
                    {
                        throw new ApiException("Another offer for this property has already been accepted", (int)HttpStatusCode.BadRequest);
                    }

                    foreach (var other in otherOffers)
                    {
                        other.Status = OfferStatus.Rejected;
                    }
                    changedOffers.AddRange(otherOffers);
                }

                offer.Status = newStatus;
            }
            else if (_currentUser.IsInRole(Roles.Customer.ToString()) && offer.CustomerId == userId)
            {
                // The customer who made the offer can only change the amount, and only while it is pending.
                if (offer.Status != OfferStatus.Pending)
                {
                    throw new ApiException("Only pending offers can be changed", (int)HttpStatusCode.BadRequest);
                }

                offer.Amount = request.Amount;
            }
            else
            {
                throw new ApiException("You are not allowed to change this offer", (int)HttpStatusCode.Forbidden);
            }

            await _offerRepository.UpdateRangeAsync(changedOffers);
            return _mapper.Map<OfferDto>(offer);
        }
    }
}
