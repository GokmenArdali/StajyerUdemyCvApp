using StajyerUdemyCvApp.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StayjerUdemyCvApp.DataAccess.Interfaces
{
    public interface ISocialMediaIconRepository:IGenericRepository<SocialMediaIcon>
    {
        List<SocialMediaIcon> GetByUserId(int Id);
    }
}
