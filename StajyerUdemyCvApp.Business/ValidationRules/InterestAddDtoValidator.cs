using FluentValidation;
using StajyerUdemyCvApp.DTO.DTOs.InterestDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Business.ValidationRules
{
    public class InterestAddDtoValidator:AbstractValidator<InterestAddDto>
    {
        public InterestAddDtoValidator()
        {
            RuleFor(I => I.Description).NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz");
        }
    }
}
