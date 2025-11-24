using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;


namespace School.EF.Seeds
{
    public static class DefaultRoles
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            // Add roles only if it doesn't exist
            
            var roles = new List<string> { "Admin", "User"};

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
    //public static class DefultRole
    //{
    //    public static async Task seedRole(RoleManager<IdentityRole> rolemanger)
    //    {
    //        if (!(rolemanger.Roles.Any()))
    //        {
    //            await rolemanger.CreateAsync(new IdentityRole("Admin"));
    //            await rolemanger.CreateAsync(new IdentityRole("User"));
    //        }
    //    }
    //}
}
