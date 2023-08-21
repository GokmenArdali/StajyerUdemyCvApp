using FluentValidation;
using StajyerUdemyCvApp.DTO.DTOs.InterestDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Business.ValidationRules
{
    public class InterestUpdateDtoValidator:AbstractValidator<InterestUpdateDto>
    {
        public InterestUpdateDtoValidator()
        {
            RuleFor(I => I.Id).InclusiveBetween(1, int.MaxValue).WithMessage("ID boş bırakılamaz");
            RuleFor(I => I.Description).NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz");
        }
    }
}
