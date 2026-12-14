using MediatR;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Domain.Entities;
using System.Net;

namespace RealStateApp.Core.Application.Features.Offers.Commands.DeleteOfferById
{
    public class DeleteOfferByIdCommand : IRequest<bool>
    {
        public required int Id { get; set; }
    }

    public class DeleteOfferByIdCommandHandler : IRequestHandler<DeleteOfferByIdCommand, bool>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly ICurrentUserService _currentUser;

        public DeleteOfferByIdCommandHandler(IOfferRepository offerRepository, ICurrentUserService currentUser)
        {
            _offerRepository = offerRepository;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(DeleteOfferByIdCommand request, CancellationToken cancellationToken)
        {
            var offer = await _offerRepository.GetByIdAsync(request.Id) ?? throw new ApiException("Offer not found", (int)HttpStatusCode.NotFound);

            if (offer.CustomerId != _currentUser.UserId)
            {
                throw new ApiException("You are not allowed to delete this offer", (int)HttpStatusCode.Forbidden);
            }
            if (offer.Status != OfferStatus.Pending)
            {
                throw new ApiException("Only pending offers can be deleted", (int)HttpStatusCode.BadRequest);
            }

            await _offerRepository.DeleteAsync(offer);
            return true;
        }
    }
}
