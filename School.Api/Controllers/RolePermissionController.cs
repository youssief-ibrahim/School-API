using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.Basics;
using School.Core.DTO.Role;
using School.Core.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IStringLocalizer<RoleController> localizer;


        public RolePermissionController(RoleManager<IdentityRole> roleManager, IStringLocalizer<RoleController> localizer, UserManager<ApplicationUser> userManager)
        {
            this.roleManager = roleManager;
            this.localizer = localizer;
            this.userManager = userManager;
        }

        [HttpGet("{roleId}")]
        public async Task<IActionResult> GetPermissions(string roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null) return NotFound(localizer["rolenotfound"].Value);

            var roleClaims = await roleManager.GetClaimsAsync(role);
            var allPermissions = await Permission.GetAllPermissions(roleManager);

            var response = allPermissions.Select(p => new PermetionProperties
            {
                PermetionName = p,
                isselected = roleClaims.Any(c => c.Type == "Permission" && c.Value == p)
            });

            return Ok(new
            {
                roleId = role.Id,
                roleName = role.Name,
                permissions = response
            });
        }

        [HttpPost("{roleId}")]
        public async Task<IActionResult> UpdatePermissions(string roleId, [FromBody] List<PermetionProperties> permissions)
        {
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null) return NotFound(localizer["rolenotfound"].Value);

            // Remove all old claims
            var currentClaims = await roleManager.GetClaimsAsync(role);
            foreach (var claim in currentClaims.Where(c => c.Type == "Permission"))
                await roleManager.RemoveClaimAsync(role, claim);

            // Add only selected permissions
            var selectedPermissions = permissions
                .Where(p => p.isselected)
                .Select(p => p.PermetionName)
                .ToList();

            foreach (var perm in selectedPermissions)
                await roleManager.AddClaimAsync(role, new Claim("Permission", perm));

            return Ok(new
            {
                message = localizer["permissionsupdated"].Value,
                roleId = role.Id,
                roleName = role.Name,
                appliedPermissions = selectedPermissions
            });
        }

    }
}
