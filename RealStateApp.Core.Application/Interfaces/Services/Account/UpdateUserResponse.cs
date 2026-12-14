namespace RealStateApp.Core.Application.Interfaces.Services.Account
{
    public class UpdateUserResponse
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Cedula { get; set; }
        public string? PhoneNumber { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string ProfilePicture { get; set; }
    }
}