using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;
using StajyerUdemyCvApp.Entities.Concrete;
using StajyerUdemyCvApp.Web.Models;
#nullable disable

namespace StajyerUdemyCvApp.Web.Controllers
{

    public class HomeController : Controller
    {

        private readonly IGenericService<Skill> _skillService;

        public HomeController(IGenericService<Skill> skillService)
        {
            _skillService = skillService;
        }

        public IActionResult Index()
        {

            return View(_skillService.GetAll());
        }
    }
}
    
