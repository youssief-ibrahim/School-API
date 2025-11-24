using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using School.Core.Basics;
using School.Core.DTO.Role;
using School.Core.IRebosatory;
using School.Core.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IStringLocalizer<RoleController> localizer;


        public RoleController(RoleManager<IdentityRole> roleManager, IStringLocalizer<RoleController> localizer, UserManager<ApplicationUser> userManager)
        {
            this.roleManager = roleManager;
            this.localizer = localizer;
            this.userManager = userManager;
        }
        [HttpGet]
        public IActionResult GetAllRoles()
        {
            var roles = roleManager.Roles.ToList();
            List<Role> roleDTOs = new List<Role>();
            foreach (var role in roles)
            {
                roleDTOs.Add(new Role
                {
                    Id = role.Id,
                    Name = role.Name!
                });
            }
            return Ok(roleDTOs);
        }
        [HttpPost]
        public async Task<IActionResult>  CreateRole(RoleDTO role)
        {
            if (ModelState.IsValid)
            {
                if (await roleManager.RoleExistsAsync(role.Name)) return BadRequest(localizer["roleexists"].Value);
                IdentityRole roleuser = new IdentityRole()
                {
                    Name = role.Name,
                };
                var result = await roleManager.CreateAsync(roleuser);
                if (result.Succeeded)
                {
                    var admin = await userManager.FindByNameAsync("Admin");
                    if (admin != null)
                    {
                        await userManager.AddToRoleAsync(admin, role.Name);
                    }

                    return Ok(localizer["rolecreated"].Value);

                }
            }
            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditRole(string id,Role role)
        {
            if (ModelState.IsValid)
            {
                
                var existingRole = await roleManager.FindByIdAsync(id);
                if (existingRole == null)
                {
                    return NotFound(localizer["rolenotfound"].Value);
                }
               if (role.Id != id) return BadRequest("Shoud match id with the curent filed");
                existingRole.Name = role.Name;
                var result = await roleManager.UpdateAsync(existingRole);
                if (result.Succeeded)
                {
                    return Ok(localizer["roleupdated"].Value);
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return BadRequest(ModelState);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var existingRole = await roleManager.FindByIdAsync(id); // get role
            if (existingRole == null)
            {
                return NotFound(localizer["rolenotfound"].Value);
            }
            // Check if any user uses this role
            var usersInRole = await userManager.GetUsersInRoleAsync(existingRole.Name!);
            var usersExceptAdmin = usersInRole.Where(u => u.UserName != "Admin"); // case admin get all roles
            if (usersExceptAdmin.Any())
            {
                return BadRequest(localizer["roleinuse"].Value);
            }

            var result = await roleManager.DeleteAsync(existingRole);
            if (result.Succeeded)
            {
                return Ok(localizer["roledeleted"].Value);
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }
    }
}
