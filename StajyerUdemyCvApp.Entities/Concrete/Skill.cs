using Dapper.Contrib.Extensions;
using StajyerUdemyCvApp.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Entities.Concrete
{
    [Dapper.Contrib.Extensions.Table("Skills")]
    public class Skill:ITable
    {
        [Key]
        public int Id { get; set; }
        public string? Description { get; set; }
    }
}
