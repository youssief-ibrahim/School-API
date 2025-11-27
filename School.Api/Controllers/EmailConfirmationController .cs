using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.DTO.Auth;
using School.Core.IRebosatory;
using School.Core.Models;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailConfirmationController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IStringLocalizer<EmailConfirmationController> localizer;
        private readonly IEmailService emailService;
        public EmailConfirmationController(UserManager<ApplicationUser> userManager, IStringLocalizer<EmailConfirmationController> localizer, IEmailService emailService)
        {
            this.userManager = userManager;
            this.localizer = localizer;
            this.emailService = emailService;
        }

        [HttpGet("confirm")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return NotFound(localizer["usernotfound"].Value);

            token = Uri.UnescapeDataString(token);
            var result = await userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded) return Ok(localizer["confirmemail"].Value);

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        [HttpGet("Reset")]
        public async Task<IActionResult> ResetPassword(string mail)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var user = await userManager.FindByEmailAsync(mail);
            if (user == null) return NotFound(localizer["usernotfound"].Value);
            Random genetaror = new Random();
            string code = genetaror.Next(0, 1000000).ToString("D6");
            user.Code = code;
            var res = await userManager.UpdateAsync(user);

            if (res.Succeeded)
            {
                await emailService.SendEmailAsync(
                    mail,
                    "Reset Password",
                    $"Your reset code is: {code}"
                 );
                return Ok(localizer["codesend"].Value);
            }
            foreach (var error in res.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }
        [HttpPost("ConfirmPassword")]
        public async Task<IActionResult> ConfirmPassword( ResetPassword dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null) return NotFound(localizer["usernotfound"].Value);
            if (user.Code != dto.Code)
                return BadRequest(localizer["invalidcode"].Value);
            await userManager.RemovePasswordAsync(user);
            var result = await userManager.AddPasswordAsync(user,dto.NewPassword);
            if (result.Succeeded)
            {
                await userManager.UpdateAsync(user);
                return Ok(localizer["passwordreset"].Value);
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }
    }
}
