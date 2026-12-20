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
    }
}
