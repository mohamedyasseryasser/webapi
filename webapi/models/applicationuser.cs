using Microsoft.AspNetCore.Identity;

namespace webapi.models
{
    public class applicationuser:IdentityUser
    {
        public string? address { get; set; }
    }
}
