using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.DTO.DTOs.CertificationDtos;
using StajyerUdemyCvApp.Entities.Concrete;

namespace StajyerUdemyCvApp.Web.ViewComponents
{
    public class CertificationComponent : ViewComponent
    {
        private readonly IGenericService<Certification> _genericCertificationService;
        private readonly IMapper _mapper;
        public CertificationComponent(IGenericService<Certification> genericCertificationService, IMapper mapper)
        {
            _genericCertificationService = genericCertificationService;
            _mapper = mapper;
        }

        public IViewComponentResult Invoke()
        {
            return View(_mapper.Map<List<CertificationListDto>>(_genericCertificationService.GetAll()));
        }
    }
}
