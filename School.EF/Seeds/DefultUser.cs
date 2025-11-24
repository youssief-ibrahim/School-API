using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using School.Core.Basics;
using School.Core.Models;

namespace School.EF.Seeds
{
    public static class DefultUser
    {
        public static async Task GenerateAdmin(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            ApplicationUser user = new ApplicationUser()
            {
                UserName = "Admin",
                Email = "Admin@gmail.com",
            };
            var userExists = await userManager.FindByNameAsync(user.UserName);
            if (userExists == null)
            {
                await userManager.CreateAsync(user, "Admin@123");
            }
            //  Give the admin ALL roles(always)
            var allRoles = (await roleManager.Roles
           .Select(r => r.Name)
           .ToListAsync());

            foreach (var role in allRoles)
            {
                if (!(await userManager.IsInRoleAsync(user, role)))
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }

            // Give admin ALL PERMISSIONS Claims
            var adminClaims = await userManager.GetClaimsAsync(user);
            var allPermissions =await Permission.GetAllPermissions(roleManager);

            foreach (var perm in allPermissions)
            {
                if (!adminClaims.Any(c => c.Type == "Permission" && c.Value == perm))
                {
                    await userManager.AddClaimAsync(user,new("Permission", perm));
                }
            }
        }
    }
}
