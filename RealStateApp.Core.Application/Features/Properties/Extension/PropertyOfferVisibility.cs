using RealStateApp.Core.Application.Dtos.Property;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Account;

namespace RealStateApp.Core.Application.Features.Properties.Extension
{
    /// <summary>
    /// Decides which offers a caller may see on a property, and fills in customer names.
    /// </summary>
    public static class PropertyOfferVisibility
    {
        /// <summary>
        /// The property's agent and Admins see every offer; a logged-in customer sees only their own;
        /// anyone else sees none. Customer names are loaded with a single query.
        /// </summary>
        public static async Task ApplyOfferVisibilityAsync(this IEnumerable<PropertyDto> properties, ICurrentUserService currentUser, IWebApiAccountService accountService)
        {
            var list = properties.ToList();
            var userId = currentUser.UserId;
            var isAdmin = currentUser.IsInRole(Roles.Admin.ToString());

            foreach (var property in list)
            {
                if (property.Offers == null) continue;

                if (isAdmin || (userId != null && property.AgentId == userId))
                {
                    continue; // full list
                }

                property.Offers = userId == null
                    ? []
                    : property.Offers.Where(o => o.CustomerId == userId).ToList();
            }

            var customerIds = list
                .Where(p => p.Offers != null)
                .SelectMany(p => p.Offers!)
                .Select(o => o.CustomerId)
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .ToList();

            if (customerIds.Count == 0) return;

            var customerNames = await accountService.GetCustomersNamesAsync(customerIds);
            foreach (var offer in list.Where(p => p.Offers != null).SelectMany(p => p.Offers!))
            {
                if (customerNames.TryGetValue(offer.CustomerId, out var name))
                {
                    offer.CustomerName = name;
                }
            }
        }

        /// <inheritdoc cref="ApplyOfferVisibilityAsync(IEnumerable{PropertyDto}, ICurrentUserService, IWebApiAccountService)"/>
        public static Task ApplyOfferVisibilityAsync(this PropertyDto property, ICurrentUserService currentUser, IWebApiAccountService accountService)
            => new[] { property }.ApplyOfferVisibilityAsync(currentUser, accountService);
    }
}
