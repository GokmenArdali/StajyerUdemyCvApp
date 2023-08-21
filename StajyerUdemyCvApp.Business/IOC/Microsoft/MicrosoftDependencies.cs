using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StajyerUdemyCvApp.Business.Concrete;
using StajyerUdemyCvApp.Business.Interfaces;
using StajyerUdemyCvApp.Business.ValidationRules;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;
using StajyerUdemyCvApp.DTO.DTOs.CertificationDtos;
using StajyerUdemyCvApp.DTO.DTOs.EducationDtos;
using StajyerUdemyCvApp.DTO.DTOs.ExperienceDtos;
using StajyerUdemyCvApp.DTO.DTOs.InterestDtos;
using StajyerUdemyCvApp.DTO.DTOs.SkillDtos;
using StajyerUdemyCvApp.DTO.DTOs.SocialMediaIconDtos;
using StajyerUdemyCvApp.Entities.Concrete;
using StayjerUdemyCvApp.DataAccess.Concrete.Dapper;
using StayjerUdemyCvApp.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Business.IOC.Microsoft
{
    public static class MicrosoftDependencies
    {
        public static void AddCustomDependencies(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddTransient<IDbConnection>(con => new SqlConnection(configuration.GetConnectionString("connectionMssql")));

            //Scoped -> Her request için nesne oluşturur, yeni request gelene kadar aynı nesneyi kullanır
            services.AddScoped(typeof(IGenericRepository<>), typeof(DpGenericRepository<>)) ; //Herhangi bir tipten IGenericRepository görünce aynı tip DpGenericRepository döndür
            services.AddScoped(typeof(IGenericService<>), typeof(GenericManager<>));          //Herhangi bir tipten IGenericService görünce aynı tip GenericManager döndür
            services.AddScoped<IAppUserRepository, DpAppUserRepository>();
            services.AddScoped<IAppUserService, AppUserManager>();
            services.AddScoped<ISocialMediaIconRepository,DpSocialMediaIconRepository>();
            services.AddScoped<ISocialMediaIconService,SocialMediaIconManager>();

            //Transient -> Nesne her kullanımda tekrar oluşturulur.
            services.AddTransient<IValidator<AppUserUpdateDto>, AppUserUpdateDtoValidator>(); //AppUserUpdateDto için AppUserDtoValidator'ın çalışacağını tanımlama
            services.AddTransient<IValidator<AppUserPasswordDto>, AppUserPasswordDtoValidator>();
            services.AddTransient<IValidator<CertificationAddDto>, CertificationAddDtoValidator>();
            services.AddTransient<IValidator<CertificationUpdateDto>, CertificationUpdateDtoValidator>();
            services.AddTransient<IValidator<EducationAddDto>, EducationAddDtoValidator>();
            services.AddTransient<IValidator<EducationUpdateDto>, EducationUpdateDtoValidator>();
            services.AddTransient<IValidator<ExperienceAddDto>, ExperienceAddDtoValidator>();
            services.AddTransient<IValidator<ExperienceUpdateDto>, ExperienceUpdateDtoValidator>();
            services.AddTransient<IValidator<InterestAddDto>, InterestAddDtoValidator>();
            services.AddTransient<IValidator<InterestUpdateDto>, InterestUpdateDtoValidator>();
            services.AddTransient<IValidator<SkillAddDto>,SkillAddDtoValidator>();
            services.AddTransient<IValidator<SkillUpdateDto>, SkillUpdateDtoValidator>();
            services.AddTransient<IValidator<SocialMediaIconAddDto>, SocialMediaIconAddDtoValidator>();
            services.AddTransient<IValidator<SocialMediaIconUpdateDto>, SocialMediaIconUpdateDtoValidator>();


        }
    }
}
