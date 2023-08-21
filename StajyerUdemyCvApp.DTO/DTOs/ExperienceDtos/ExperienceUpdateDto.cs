using StajyerUdemyCvApp.DTO.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StajyerUdemyCvApp.DTO.DTOs.ExperienceDtos
{
    public class ExperienceUpdateDto:IDto
    {
        [Key]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? SubTitle { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
