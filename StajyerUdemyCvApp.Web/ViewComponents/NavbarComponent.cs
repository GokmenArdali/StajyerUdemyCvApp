using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;

namespace StajyerUdemyCvApp.Web.ViewComponents
{
    public class NavbarComponent:ViewComponent
    {
        //private readonly IAppUserService _appUserService;
        //private readonly IMapper _mapper;

        //public NavbarComponent(IAppUserService appUserService, IMapper mapper)
        //{
        //    _appUserService = appUserService;
        //    _mapper = mapper;
        //}

        //public IViewComponentResult Invoke()
        //{
        //    return View(_mapper.Map<AppUserListDtos>(_appUserService.GetById(2)));
        //}
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
