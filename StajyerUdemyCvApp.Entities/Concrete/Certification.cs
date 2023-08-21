using Dapper.Contrib.Extensions;
using StajyerUdemyCvApp.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Entities.Concrete
{
    [Dapper.Contrib.Extensions.Table("Certifications")]
    public class Certification:ITable
    {
        [Key]
        public int Id { get; set; }
        public string? Description { get; set; }
    }
}
