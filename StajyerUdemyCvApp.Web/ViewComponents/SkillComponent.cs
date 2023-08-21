using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.SkillDtos;
using StajyerUdemyCvApp.Entities.Concrete;

namespace StajyerUdemyCvApp.Web.ViewComponents
{
    public class SkillComponent:ViewComponent
    {
        private readonly IGenericService<Skill> _genericSkillService;
        private readonly IMapper _mapper;
        public SkillComponent(IMapper mapper, IGenericService<Skill> genericSkillService)
        {
            _mapper = mapper;
            _genericSkillService = genericSkillService;
        }
        public IViewComponentResult Invoke()
        {
            return View(_mapper.Map<List<SkillListDto>>(_genericSkillService.GetAll()));
        }
    }
}
