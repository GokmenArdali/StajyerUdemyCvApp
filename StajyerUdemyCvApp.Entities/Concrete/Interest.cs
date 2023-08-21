using Dapper.Contrib.Extensions;
using StajyerUdemyCvApp.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Entities.Concrete
{
    [Dapper.Contrib.Extensions.Table("Interests")]

    public class Interest:ITable
    {
        [Key]
        public int Id { get; set; }
        public string? Description { get; set; }
    }
}
