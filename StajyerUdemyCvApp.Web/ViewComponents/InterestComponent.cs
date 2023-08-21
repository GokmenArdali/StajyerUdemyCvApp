using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.InterestDtos;
using StajyerUdemyCvApp.Entities.Concrete;

namespace StajyerUdemyCvApp.Web.ViewComponents
{
    public class InterestComponent:ViewComponent
    {
        private readonly IGenericService<Interest> _genericInterestService;
        private readonly IMapper _mapper;
        public InterestComponent(IMapper mapper, IGenericService<Interest> genericInterestService)
        {
            _mapper = mapper;
            _genericInterestService = genericInterestService;
        }

        public IViewComponentResult Invoke()
        {
            return View(_mapper.Map<List<InterestListDto>>(_genericInterestService.GetAll()));
        }
    }
}
