using Linkdev.IkEA.PL.Models.AccountModels;
using Linkdev.IkEA.PL.Services;
using Linkdev.IKEA.DAL.DomainModel;
using Linkdev.IKEA.DAL.DomainModel.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Policy;

namespace Linkdev.IkEA.PL.Controllers
{
    public class AccountController : Controller
    {
		private readonly UserManager<AppUser> _userManager;
		private readonly SignInManager<AppUser> _signInManager;
		private readonly IMailService _mailService;

		public AccountController(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager , IMailService mailService )
        {
			_userManager = userManager;
			_signInManager = signInManager;
            _mailService = mailService;
		}


        [HttpGet]
        public IActionResult SignUp() 
        {

		
			return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {

            if (!ModelState.IsValid)
                return BadRequest();

            var user = new AppUser()
            {
                UserName = model.UserName,
                Email = model.Email,
                IsAgree = model.IsAgree,

            };

            //Adding for user with pass
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded) 
            RedirectToAction(nameof(SignIn));

            foreach (var Error in result.Errors) 
            {
                ModelState.AddModelError(string.Empty, Error.Description);
            }

            return View(model);



        }

        [HttpGet]
        public IActionResult SignIn() 
        {

            return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(SignInViewModel model)
        {

            if (!ModelState.IsValid)
                return BadRequest();

           var Result= await _userManager.FindByEmailAsync(model.Email);
            if (Result is { })
            {

                var flag = await _userManager.CheckPasswordAsync(Result, model.Password);
                if (flag)
                {
                    var val = await _signInManager.PasswordSignInAsync(Result, model.Password, model.RemmemberMe, false);

                    if (val.IsNotAllowed)
                    {
                        ModelState.AddModelError(string.Empty, "not allowed");
                    }

                    if (val.IsLockedOut)
                    {
                        ModelState.AddModelError(string.Empty, "is locked");
                    }
                    if (val.Succeeded)
                    {
                        return RedirectToAction(nameof(Index), "Home");

                    }

                }

                ModelState.AddModelError(string.Empty, "Invalid Email or Password");







            }
                return View(model);

        }

        public new IActionResult SignOut()
        {
            _signInManager.SignOutAsync();
            return RedirectToAction(nameof(SignIn));
        }


        [HttpGet]
        public IActionResult ForgetPassword()
		{
			return View();
		}

        [HttpPost]
        public async Task<IActionResult> SendResetPasswordLink(ForgetPassViewModel forgetPass)
        {

            if (ModelState.IsValid)
            {

                var User = await _userManager.FindByEmailAsync(forgetPass.Email);

                if (User is not null)
                {


                    var Token = await _userManager.GeneratePasswordResetTokenAsync(User);


                    var url = Url.Action("ResetPassword", "Account", new { nemail = forgetPass.Email, token =Token }, Request.Scheme);

                    var email = new Email()
                    {
                        To = forgetPass.Email,
                        Subject = "Reset Password",
                        Body = url /*?? "Error in url"*/
                    };
                    _mailService.SendEmail(email);

                    return RedirectToAction(nameof(CheckUrInbox));
                };

                ModelState.AddModelError(string.Empty, "Check your email!!!!! Some Thing Went Wrong");
                return RedirectToAction(nameof(ForgetPassword));

            }
			return BadRequest();
		}


		public IActionResult CheckUrInbox() => View();

        public IActionResult ResetPassword(ResetPasswordViewModel resetPassword)
		{
			
			return View();
		}

	}
}
