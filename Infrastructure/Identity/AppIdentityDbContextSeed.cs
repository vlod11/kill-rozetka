using System.Linq;
using System.Threading.Tasks;
using Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{
    public class AppIdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<AppUser> userManager)
        {
            if(!userManager.Users.Any())
            {
                var user = new AppUser
                {
                    DisplayName = "Pavel Pavel",
                    Email = "Pavel@Pavel.com",
                    UserName = "Pavel@Pavel.com",
                    Address = new Address
                    {
                        FirstName = "Pavel",
                        LastName = "Pavel",
                        Street = "Pavel Pavel",
                        City = "Dnipro",
                        State = "Karnataka",
                        Zipcode = "560012"
                    }
                };

                await userManager.CreateAsync(user, "Pa$$w0rd");
            }
        }
    }
}