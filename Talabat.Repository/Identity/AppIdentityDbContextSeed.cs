using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Talabat.Core.Entities.Identity;

namespace Talabat.Repository.Identity
{
    public static class AppIdentityDbContextSeed
    {
        public static async Task SeedUsersAsync(UserManager<AppUser> _userManager)
        {
            if (_userManager.Users.Count() == 0)
            {
                var user = new AppUser()
                {
                    DisplayName = "Mohamed Said",
                    Email = "mohamedsaidghll51@gmail.com",
                    UserName = "mohamed_said",
                    PhoneNumber = "01005768909"
                };

                await _userManager.CreateAsync(user, "Pa$$w0rd");
            }

        }
    }
}
