using StajyerUdemyCvApp.DTO.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.DTO.DTOs.AppUserDtos
{
    // Data transfer objects, ekleme güncelleme gibi işlemleri yaparken viewe entitylerde gerekli olmayan şeyleri göndermemek için kullanılır 
    public class AppUserListDtos:IDto
    {
        [Key]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        public string? ShortDescription { get; set; }
    }
}
