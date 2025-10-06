using BLL.Controllers;
using DAL.Models.Shared;
using Demo.Presentation.ViewModels.AccountViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Demo.Presentation.Helper;
namespace Demo.Presentation.Controllers
{
    public class AccountController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager) : Controller
    {
        #region Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterViewModel registerView)
        {
            if (!ModelState.IsValid)
            {
                return View(registerView);
            }
            var User = new ApplicationUser()
            {
                FirstName = registerView.FirstName,
                LastName = registerView.LastName,
                UserName = registerView.UserName,
                Email = registerView.Email,

            };

            var result = _userManager.CreateAsync(User, registerView.Password).Result;
            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(registerView);
            }
        }
        #endregion
        #region Login
        [HttpGet]
        public IActionResult Login() => View();
        [HttpPost]
        public IActionResult Login(LoginViewModel loginView)
        {
            if (!ModelState.IsValid) return View(loginView);
            var user = _userManager.FindByEmailAsync(loginView.Email).Result;
            if (user is not null)
            {
                var result = _signInManager.PasswordSignInAsync(user, loginView.Password, loginView.RememberMe, false).Result;
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid Login Attempt:(");

                }

            }
            return View(loginView);
        }


        #endregion
        #region SignOut
        [HttpGet]
        public IActionResult SignOut()
        {
            _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));


        }
        #endregion
        #region ForgetPassword
        [HttpGet]
        public IActionResult ForgetPassword() => View();
        //------------------------------------------------------

        #endregion
        #region SendResetPasswordLink
        [HttpPost]
        public IActionResult SendResetPasswordLink(ForgetPasswordViewModel forgetPassword)
        {
            if (ModelState.IsValid)
            {
                var User = _userManager.FindByEmailAsync(forgetPassword.Email).Result;
                if (User is not null)
                {
                    //Send Email
                   
                    var email = new Email()
                    {
                        To = forgetPassword.Email,
                        Subject = "Reset Password",
                        Body = "Hell"
                    };

                    EmailSettings.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));

                }

            }
            ModelState.AddModelError(string.Empty, "Invalid  Operation");
            return View("ForgetPassword", forgetPassword);
        }
        #endregion

        #region Check Your Inbox
        [HttpGet]
        public IActionResult CheckYourInbox() => View();

        #endregion
     
    }
}
