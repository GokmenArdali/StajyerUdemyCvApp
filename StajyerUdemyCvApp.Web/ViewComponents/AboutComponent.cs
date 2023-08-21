using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;
using System.ComponentModel;

namespace StajyerUdemyCvApp.Web.ViewComponents
{
    public class AboutComponent:ViewComponent
    {
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;
        public AboutComponent(IAppUserService appUserService, IMapper mapper)
        {
            _appUserService = appUserService;
            _mapper = mapper;
        }

        public IViewComponentResult Invoke()
        {
            
            return View(_mapper.Map<AppUserListDtos>(_appUserService.GetById(2)));
        }
    }
}
