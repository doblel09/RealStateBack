using Microsoft.AspNetCore.Identity;
using RealStateApp.Core.Application.Interfaces.Services.Account;


namespace RealStateApp.Infrastructure.Identity.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string? ProfilePicture { get; set; }
        public string Cedula { get; set; }

        public UpdateUserResponse ToDto()
        {
            return new UpdateUserResponse
            {
                FirstName = this.FirstName,
                LastName = this.LastName,
                Cedula = this.Cedula,
                PhoneNumber = this.PhoneNumber,
                Email = this.Email,
                UserName = this.UserName,
                ProfilePicture = this.ProfilePicture
            };
        }
    }
}
