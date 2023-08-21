using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.EducationDtos;
using StajyerUdemyCvApp.Entities.Concrete;
using StayjerUdemyCvApp.DataAccess.Interfaces;

namespace StajyerUdemyCvApp.Web.ViewComponents
{
    public class EducationComponent:ViewComponent
    {
        private readonly IGenericService<Education> _genericEducationService;
        private readonly IMapper _mapper;
        public EducationComponent(IGenericService<Education> genericEducationService, IMapper mapper)
        {
            _genericEducationService = genericEducationService;
            _mapper = mapper;
        }

        public IViewComponentResult Invoke()
        {
            return View(_mapper.Map<List<EducationListDto>>(_genericEducationService.GetAll())); 
        }
    }
}
