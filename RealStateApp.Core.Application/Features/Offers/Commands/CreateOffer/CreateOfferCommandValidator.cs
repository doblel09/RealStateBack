using FluentValidation;

namespace RealStateApp.Core.Application.Features.Offers.Commands.CreateOffer
{
    public class CreateOfferCommandValidator : AbstractValidator<CreateOfferCommand>
    {
        public CreateOfferCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("El monto de la oferta debe ser mayor a 0.");

            RuleFor(x => x.PropertyId)
                .GreaterThan(0).WithMessage("El Id de la propiedad debe ser mayor a 0.");

            // CustomerId and AgentId are set by the handler from the token and the property.
        }
    }
}
