using FluentValidation;
using StajyerUdemyCvApp.DTO.DTOs.AppUserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Business.ValidationRules
{
    public class AppUserPasswordDtoValidator:AbstractValidator<AppUserPasswordDto>
    {
        public AppUserPasswordDtoValidator()
        {
            RuleFor(I => I.Password).NotEmpty().WithMessage("Şifre boş bırakılamaz");
            RuleFor(I => I.ConfirmPassword).NotEmpty().WithMessage("Şifre boş bırakılamaz");
            RuleFor(I => I.ConfirmPassword).Equal(I => I.Password).WithMessage("Şifreler aynı değil");
        }
    }
}
