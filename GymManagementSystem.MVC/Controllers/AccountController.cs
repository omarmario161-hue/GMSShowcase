using GymManagementSystem.BLL.Services.Account;
using GymManagementSystem.DAL.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly SignInManager<ApplicationUser> _SignInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager, ILogger<AccountController> log)
        {
            _userManager = userManager;
            _SignInManager = signInManager;
            _logger = log;
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null) 
            {
                ModelState.AddModelError("InvalidLogin", " User Not Found! ");  // In View @Html.ValidationMessage("InvalidLogin", new { @class = "text-danger" })
                return View(model);
            }

            var result = await _SignInManager.PasswordSignInAsync(user, model.Password, model.RememberMe,false);

            if (result.Succeeded)
            {
                _logger.LogInformation("Sign In Successfully");
                return RedirectToAction("Index", "Home");
            }

            else if (result.IsLockedOut){
                _logger.LogWarning("User Account Locked Out");
                ModelState.AddModelError("InvalidLogin", "This Account Is Locked");
                return View(model);
            }

            else
            {
                _logger.LogWarning("User Attempt Failed");
                ModelState.AddModelError("InvalidLogin", "Password Incorrect");
                return View(model);
            }
        }

        public async Task<IActionResult> Logout()
        {
            await _SignInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
