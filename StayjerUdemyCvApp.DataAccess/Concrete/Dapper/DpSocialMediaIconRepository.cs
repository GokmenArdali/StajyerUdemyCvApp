using Dapper;
using StajyerUdemyCvApp.Entities.Concrete;
using StayjerUdemyCvApp.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StayjerUdemyCvApp.DataAccess.Concrete.Dapper
{
    public class DpSocialMediaIconRepository : DpGenericRepository<SocialMediaIcon>, ISocialMediaIconRepository
    {
        private readonly IDbConnection _connection;

        public DpSocialMediaIconRepository(IDbConnection connection):base(connection)
        {
            _connection = connection;
        }
        public List<SocialMediaIcon> GetByUserId(int userId)
        {
            return _connection.Query<SocialMediaIcon>("select * from SocialMediaIcon where AppUserId=@id", new
            {
                id = userId
            }).ToList();
        }

    }
}
