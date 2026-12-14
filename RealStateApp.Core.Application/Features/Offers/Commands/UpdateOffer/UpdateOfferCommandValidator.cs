using FluentValidation;
using RealStateApp.Core.Domain.Entities;

namespace RealStateApp.Core.Application.Features.Offers.Commands.UpdateOffer
{
    public class UpdateOfferCommandValidator : AbstractValidator<UpdateOfferCommand>
    {
        public UpdateOfferCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("El Id debe ser mayor que 0.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("El monto debe ser mayor que 0.");

            RuleFor(x => x.Status)
                .Must(status => Enum.IsDefined(typeof(OfferStatus), status))
                .WithMessage("El estado debe ser 'Pending', 'Rejected' o 'Accepted'.");

            // PropertyId, CustomerId and AgentId are ignored by the handler, so they are not validated.
        }
    }
}
