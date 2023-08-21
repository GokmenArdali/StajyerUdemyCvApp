using StajyerUdemyCvApp.DTO.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.DTO.DTOs.CertificationDtos
{
    public class CertificationUpdateDto:IDto
    {
        [Key]
        public int Id { get; set; }
        public string? Description { get; set; }
    }
}
