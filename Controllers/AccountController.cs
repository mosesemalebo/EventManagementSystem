
using EventManagementSystem.Models;
using EventManagementSystem.Services;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace EventManagementSystem.Controllers
{

    public class AccountController : Controller
    {

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ApplicationUserManager _userManager;

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext()
                    .GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName
                };

                var result = await UserManager.CreateAsync(
                    user, model.Password);

                if (result.Succeeded)
                {
                    var roleResult = await UserManager.AddToRoleAsync(
                        user.Id, "StandardUser");

                    if (!roleResult.Succeeded)
                    {
                        foreach (var error in roleResult.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }

                        await UserManager.DeleteAsync(user);
                        return View(model);
                    }

                    // Send welcome email to the newly registered user
                    try
                    {
                        string subject = "Welcome to Event Management System!";

                        string emailBody =
                            "Hello " + user.FullName + ",\n\n" +
                            "Thank you for registering with Event Management System!\n\n" +
                            "Your account has been successfully created. " +
                            "You can now log in and explore upcoming events, " +
                            "manage your bookings and stay updated on your reservations.\n\n" +
                            "Thank you for joining us!\n\n" +
                            "Kind regards,\n" +
                            "Event Management System Team";

                        var emailService = new EmailService();

                        emailService.SendEmail(
                            user.Email,
                            subject,
                            emailBody
                        );
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError(
                            "Welcome email failed: " + ex.ToString());
                    }

                    var identity = await UserManager.CreateIdentityAsync(
                        user, DefaultAuthenticationTypes.ApplicationCookie);

                    HttpContext.GetOwinContext().Authentication.SignIn(
                        new Microsoft.Owin.Security.AuthenticationProperties(),
                        identity);

                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error);
                }
            }

            return View(model);
        }


        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindAsync(
                model.Email, model.Password);

            if (user != null)
            {
                var identity = await UserManager.CreateIdentityAsync(
                    user, DefaultAuthenticationTypes.ApplicationCookie);

                HttpContext.GetOwinContext().Authentication.SignIn(
                    new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe
                    }, identity);

                if (await UserManager.IsInRoleAsync(user.Id, "Admin"))
                {
                    return RedirectToAction("Dashboard", "Home");
                }

                if (await UserManager.IsInRoleAsync(user.Id, "StandardUser"))
                {
                    return RedirectToAction("UserDashboard", "Home");
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }


        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindByNameAsync(model.Email);

            if (user == null)
            {
                return RedirectToAction("ForgotPasswordConfirmation");
            }

            string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);

            var callbackUrl = Url.Action(
       "ResetPassword",
       "Account",
       new { email = user.Email, code = code },
       protocol: Request.Url.Scheme
   );

            try
            {
                var emailService = new EmailService();

                string subject = "Reset Your Event Management System Password";

                string emailBody =
                    "Hello " + user.FullName + ",\n\n" +
                    "We received a request to reset your password.\n\n" +
                    "Please use the link below to reset your password:\n\n" +
                    callbackUrl + "\n\n" +
                    "If you did not request a password reset, please ignore this email.\n\n" +
                    "Kind regards,\n" +
                    "Event Management System Team";

                emailService.SendEmail(
                    user.Email,
                    subject,
                    emailBody
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Password reset email failed: " + ex.ToString());

                ModelState.AddModelError(
                    "",
                    "We could not send the password reset email. Please try again later."
                );

                return View(model);
            }

            return RedirectToAction("ForgotPasswordConfirmation");
        }

        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }


        [AllowAnonymous]
        public ActionResult ResetPassword(string code, string email)
        {
            if (code == null || email == null)
            {
                return View("Error");
            }

            return View(new ResetPasswordViewModel
            {
                Code = code,
                Email = email
            });
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindByNameAsync(model.Email);

            if (user == null)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            AddErrors(result);

            return View(model);
        }

        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult AccessDenied()
        {
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        [Authorize]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie);

            return RedirectToAction("Index", "Home");
        }
    }
}
