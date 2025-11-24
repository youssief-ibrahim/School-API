using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.DTO.Role;
using School.Core.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleForUserController : ControllerBase
    {

        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IStringLocalizer<RoleController> localizer;


        public RoleForUserController(RoleManager<IdentityRole> roleManager, IStringLocalizer<RoleController> localizer, UserManager<ApplicationUser> userManager)
        {
            this.roleManager = roleManager;
            this.localizer = localizer;
            this.userManager = userManager;
        }


        [HttpGet("{userId}")]
        public async Task<IActionResult> ManageUserRoles(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(localizer["usernotfound"].Value);

            var allRoles = roleManager.Roles.ToList(); // get all roles in the system

            var userRoles = await userManager.GetRolesAsync(user); // get roles for specific user admin for exmple taken all roles

            var roleProps = allRoles.Select(r => new Rolepropertie
            {
                Id = r.Id,
                RoleName = r.Name,
                isselected = userRoles.Contains(r.Name)
            }).ToList();

            var response = new UserRoleClams
            {
                UserId = user.Id,
                UserName = user.UserName!,
                Roleproperties = roleProps
            };

            return Ok(response);
        }


        [HttpPost("{userId}")]
        public async Task<IActionResult> ManageUserRoles(string userId, [FromBody] UserRoleClamsUpdate dto)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(localizer["usernotfound"].Value);
            var userRoles = await userManager.GetRolesAsync(user);
            var result = await userManager.RemoveFromRolesAsync(user, userRoles);
            if (!result.Succeeded)
            {
                return BadRequest(localizer["cannotremoveroles"].Value);
            }
            var selectedRoles = dto.Roleproperties.Where(r => r.isselected).Select(r => r.RoleName).ToList();
            result = await userManager.AddToRolesAsync(user, selectedRoles);
            if (!result.Succeeded)
            {
                return BadRequest(localizer["cannotaddroles"].Value);
            }
            return Ok(localizer["rolesupdated"].Value);
        }
    }
}
