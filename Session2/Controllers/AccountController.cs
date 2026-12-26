using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC.ViewModel.Accounts;
using MVC.Entities.Identity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using MVC.MailHelpers;
//using MailKit;
using MVC.Services.Interfaces;

namespace MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager , IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }

        public IActionResult login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> login (LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null) {

                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut) {

                    ModelState.AddModelError("", "Account is locked, Try again later");
                    return View();
                
                }
            
            }
            ModelState.AddModelError("", "Invaild Email or Password");
            return View(model);

        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(login));
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) {
                return View(model);
            }
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null) {

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);


                var resetLink = Url.ActionLink("ResetPassword", "Account", new
                {
                    email = model.Email,
                    token
                });

                await _mailService.SendEmail(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailTemplates.ResetPassword(user.FirstName, resetLink!)

                });

            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        public IActionResult CheckYourInbox()
        {
            return View();
        }

        public IActionResult ResetPassword (string email, string token)
        {
            if (email is null || token is null)
            {
                return BadRequest();
            }

            return View(new ResetPasswordViewModel()
            {
                Email = email,
                Token = token
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> resetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null) {

                return RedirectToAction(nameof(login));
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded) {
                TempData["SuccessMessage"] = "Password Changed, Please Log in";

                return RedirectToAction(nameof(login));
            
            }
            foreach(var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!RegisterViewModel.AvailableRoles.Contains(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Please choose a valid role.");
                return View(model);
            }

            var user = new ApplicationUser()
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email,
                UserName = await GenerateUserNameAsync(model.FirstName, model.LastName)
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);  
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        private async Task<string> GenerateUserNameAsync(string firstName, string lastName)
        {
            var baseName = new string($"{firstName}{lastName}".Where(char.IsAsciiLetterOrDigit).ToArray());
            if (baseName.Length == 0)
            {
                baseName = "user";
            }

            var userName = baseName;
            while (await _userManager.FindByNameAsync(userName) is not null)
            {
                userName = $"{baseName}{Random.Shared.Next(100, 1000)}";
            }
            return userName;
        }
    }
}
