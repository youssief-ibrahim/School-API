using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.DTO.Auth;
using School.Core.IRebosatory;
using School.Core.Models;
using School.EF.Seeds;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole>roleManager;
        private readonly IStringLocalizer<AccountController> localizer;
        private readonly IEmailService emailService;


        public AccountController(UserManager<ApplicationUser> userManager,IStringLocalizer<AccountController> localizer, RoleManager<IdentityRole> roleManager, IEmailService emailService)
        {
            this.userManager = userManager;
            this.localizer = localizer;
            this.roleManager = roleManager;
            this.emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO register)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await userManager.FindByNameAsync(register.UserName) != null)
                return BadRequest(localizer["username"].Value);

            if (await userManager.FindByEmailAsync(register.Email) != null)
                return BadRequest(localizer["email"].Value);

            ApplicationUser user = new ApplicationUser()
            {
                UserName = register.UserName,
                Email = register.Email,
            };

            IdentityResult result = await userManager.CreateAsync(user, register.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "User");
                //send email confirmation
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var confirmationLink =
     $"{Request.Scheme}://{Request.Host}/api/EmailConfirmation/confirm?userId={user.Id}&token={Uri.EscapeDataString(token)}";

                //message service to send the email
                await emailService.SendEmailAsync(
                  //"test@gmail.com",
                  register.Email,
                   "Confirm your email",
                   $"{confirmationLink}"
                  );

                return Ok(localizer["register"].Value);
            }

            foreach (var item in result.Errors)
                ModelState.AddModelError("Password", item.Description);

            return BadRequest(ModelState);
        }
    }
}
