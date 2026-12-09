using Microsoft.AspNetCore.Identity;

namespace Domain
{
    public class User : IdentityUser
    {
        public required String FirstName { get; set; }
        public required String LastName { get; set; }
    }
}
