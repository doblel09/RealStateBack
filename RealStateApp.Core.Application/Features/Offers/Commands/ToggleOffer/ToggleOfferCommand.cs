using MediatR;
using RealStateApp.Core.Application.Dtos.Offer;

namespace RealStateApp.Core.Application.Features.Offers.Commands.ToggleOffer
{
    public class ToggleOfferCommand : IRequest<OfferDto>
    {
        public int OfferId { get; set; }
        public string AgentId { get; set; }
        public bool Accepted { get; set; }
    }
}
