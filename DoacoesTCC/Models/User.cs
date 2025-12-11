using Microsoft.AspNetCore.Identity;

namespace DoacoesTCC.Models
{
    public class User : IdentityUser
    {
        public string FullName { get; internal set; }
    }
}
