using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.Entities.Concrete;
using StayjerUdemyCvApp.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Business.Concrete
{
    public class SocialMediaIconManager : GenericManager<SocialMediaIcon>, ISocialMediaIconService

    {
        private readonly IGenericRepository<SocialMediaIcon> _genericSocialMediaIconRepository;
        private readonly ISocialMediaIconRepository _socialMediaIconRepository;
        public SocialMediaIconManager(IGenericRepository<SocialMediaIcon> genericSocialMediIconRepository, ISocialMediaIconRepository socialMediaIconRepository) : base(genericSocialMediIconRepository)
        {
            _genericSocialMediaIconRepository = genericSocialMediIconRepository;
            _socialMediaIconRepository = socialMediaIconRepository;
        }

        public List<SocialMediaIcon> GetByUserId(int userId)
        {
            return _socialMediaIconRepository.GetByUserId(userId);
        }
        
    }
}
