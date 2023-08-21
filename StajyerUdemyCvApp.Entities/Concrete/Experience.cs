using Dapper.Contrib.Extensions;
using StajyerUdemyCvApp.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajyerUdemyCvApp.Entities.Concrete
{
    [Dapper.Contrib.Extensions.Table("Experience")]
    public class Experience :ITable
    {
        [Key]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? SubTitle { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
