namespace RealStateApp.Core.Application.Interfaces.Services
{
    /// <summary>
    /// The user making the current request, read from the JWT. Use this instead of
    /// trusting user or agent ids sent in the request body.
    /// </summary>
    public interface ICurrentUserService
    {
        /// <summary>The "uid" claim, or null for anonymous requests.</summary>
        string? UserId { get; }
        /// <summary>True when the request carries a valid token.</summary>
        bool IsAuthenticated { get; }
        /// <summary>Whether the current user has the given role.</summary>
        bool IsInRole(string role);
    }
}
