using AutoMapper;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;
using StajyerUdemyCvApp.DTO.DTOs.CertificationDtos;
using StajyerUdemyCvApp.DTO.DTOs.EducationDtos;
using StajyerUdemyCvApp.DTO.DTOs.ExperienceDtos;
using StajyerUdemyCvApp.DTO.DTOs.InterestDtos;
using StajyerUdemyCvApp.DTO.DTOs.SkillDtos;
using StajyerUdemyCvApp.DTO.DTOs.SocialMediaIconDtos;
using StajyerUdemyCvApp.Entities.Concrete;

namespace StajyerUdemyCvApp.Web.Mapping
{
    public class MapperProfile:Profile
    {
        public MapperProfile()
        {
            //Birbirine çevirme işlemleri AppUser AppUserListDto'ya AppUserListDto AppUser'a çevirme
            CreateMap<AppUser, AppUserListDtos>();
            CreateMap<AppUserListDtos, AppUser>();

            CreateMap<Certification,CertificationListDto>();
            CreateMap<CertificationListDto, Certification>();

            CreateMap<Certification,CertificationAddDto>();
            CreateMap<CertificationAddDto, Certification>();

            CreateMap<Certification, CertificationUpdateDto>();
            CreateMap<CertificationUpdateDto,Certification>();

            CreateMap<Education, EducationListDto>();
            CreateMap<EducationListDto, Education>();

            CreateMap<Education,EducationAddDto>();
            CreateMap<EducationAddDto, Education>();

            CreateMap<Education,EducationUpdateDto>();
            CreateMap<EducationUpdateDto, Education>();

            CreateMap<Experience, ExperienceListDto>();
            CreateMap<ExperienceListDto, Experience>();

            CreateMap<Experience,ExperienceAddDto>();
            CreateMap<ExperienceAddDto, Experience>();

            CreateMap<Experience,ExperienceUpdateDto>();
            CreateMap<ExperienceUpdateDto, Experience>();

            CreateMap<Interest, InterestListDto>();
            CreateMap<InterestListDto, Interest>();

            CreateMap<Interest, InterestAddDto>();
            CreateMap<InterestAddDto, Interest>();

            CreateMap<Interest, InterestUpdateDto>();
            CreateMap<InterestUpdateDto, Interest>();

            CreateMap<Skill, SkillListDto>();
            CreateMap<SkillListDto, Skill>();

            CreateMap<Skill, SkillAddDto>();
            CreateMap<SkillAddDto, Skill>();

            CreateMap<Skill, SkillUpdateDto>();
            CreateMap<SkillUpdateDto, Skill>();

            CreateMap<SocialMediaIcon, SocialMediaIconListDto>();
            CreateMap<SocialMediaIconListDto, SocialMediaIcon>();

            CreateMap<SocialMediaIcon, SocialMediaIconAddDto>();
            CreateMap<SocialMediaIconAddDto, SocialMediaIcon>();

            CreateMap<SocialMediaIcon,SocialMediaIconUpdateDto>();
            CreateMap<SocialMediaIconUpdateDto, SocialMediaIcon>();

        }
    }
}
