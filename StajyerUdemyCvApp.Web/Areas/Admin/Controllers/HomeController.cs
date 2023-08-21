using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;
using StajyerUdemyCvApp.Web.Models;

namespace StajyerUdemyCvApp.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class HomeController : Controller
    {
        private readonly IAppUserService _appUserService;

        public HomeController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult Index()
        {
            TempData["active"]="bilgilerim";
            var user = _appUserService.FindByName(User.Identity.Name);
            var appUserUpdateModel = new AppUserUpdateModel                      //AppUserListDtos
            {
                Email = user.Email,
                Address = user.Address,
                FirstName = user.FirstName,
                Id = user.Id,
                ImageUrl = user.ImageUrl,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                ShortDescription = user.ShortDescription,
                
            };
            return View(appUserUpdateModel);
        }

        [HttpPost]
        public IActionResult Index(AppUserUpdateModel model)
        {
            TempData["active"] = "bilgilerim";
            if (ModelState.IsValid)
            {
                var updatedAppUser = _appUserService.GetById(model.Id);
                if (model.Picture != null)
                {

                    var imgName = Guid.NewGuid() + Path.GetExtension(model.Picture.FileName);
                    var path = Directory.GetCurrentDirectory() + "/wwwroot/img" + imgName ;
                    var stream = new FileStream(path, FileMode.Create);
                    model.Picture.CopyTo(stream);
                    updatedAppUser.ImageUrl= imgName;
                }
                updatedAppUser.LastName=model.LastName;
                updatedAppUser.FirstName=model.FirstName;
                updatedAppUser.Email=model.Email;
                updatedAppUser.Address=model.Address;
                updatedAppUser.PhoneNumber=model.PhoneNumber;
                updatedAppUser.ShortDescription = model.ShortDescription;

                _appUserService.Update(updatedAppUser);
                TempData["message"] = "İşleminiz başarı ile gerçekleşti";

                return RedirectToAction("Index");
            }
            return View(model);
        }
        public IActionResult ChangePassword()
        {
            TempData["active"] = "sifre";
            var user = _appUserService.FindByName(User.Identity.Name);

            return View(new AppUserPasswordDto
            {
                Id=user.Id
            });
        }
        [HttpPost]
        public IActionResult ChangePassword(AppUserPasswordDto model)
        {
            TempData["active"] = "sifre";
            if (ModelState.IsValid)
            {
                var updatedUser = _appUserService.FindByName(User.Identity.Name);
                updatedUser.Password = model.Password;
                _appUserService.Update(updatedUser);
                HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
            return View(model);
        }
    }
}
