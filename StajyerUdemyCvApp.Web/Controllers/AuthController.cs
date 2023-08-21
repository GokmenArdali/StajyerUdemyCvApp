using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.Web.Models;
using System.Security.Claims;

namespace StajyerUdemyCvApp.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AuthController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult Login()
        {
            return View(new AppUserLoginModel());
            //var model=new AppUserLoginModel();
            //return View(model);
        }

        public IActionResult Logout()
        {
             HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
            return RedirectToAction("Index","Home",new {@area=""});
        }

        [HttpPost]
        public async Task <IActionResult> Login(AppUserLoginModel model)
            {
            if(ModelState.IsValid)
            {
                if(_appUserService.CheckUser(model.UserName, model.Password))
                {
                    //Giriş başarılı

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, model.UserName),
                        new Claim(ClaimTypes.Role, "Admin"),
                    };

                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        

                        IsPersistent = model.RememberMe
                        
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);


                    return RedirectToAction("Index", "Home", new {@area="Admin"});

                }
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı");
            }

            return View(model);
        }
    }
}
