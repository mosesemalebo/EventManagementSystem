
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Owin;
using EventManagementSystem.Models;

[assembly: OwinStartup(typeof(EventManagementSystem.Startup))]

namespace EventManagementSystem
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.CreatePerOwinContext(ApplicationDbContext.Create);

            app.CreatePerOwinContext<ApplicationUserManager>(
                ApplicationUserManager.Create);

            app.CreatePerOwinContext<ApplicationSignInManager>(
                ApplicationSignInManager.Create);

            app.UseCookieAuthentication(
     new Microsoft.Owin.Security.Cookies.CookieAuthenticationOptions
     {
         AuthenticationType =
             Microsoft.AspNet.Identity.DefaultAuthenticationTypes.ApplicationCookie,

         LoginPath = new PathString("/Account/Login"),

         Provider = new Microsoft.Owin.Security.Cookies.CookieAuthenticationProvider
         {
             OnApplyRedirect = context =>
             {
                 if (context.Request.User.Identity.IsAuthenticated)
                 {
                     context.Response.Redirect("/Account/AccessDenied");
                 }
                 else
                 {
                     context.Response.Redirect(context.RedirectUri);
                 }
             }
         }
     });
        }
    }
}
