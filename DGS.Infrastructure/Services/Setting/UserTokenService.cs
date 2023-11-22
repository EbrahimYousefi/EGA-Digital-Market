using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DGS.Infrastructure.Services.Setting
{
    public class UserTokenService : Repository<UserToken>, IUserTokenService
    {
        public UserTokenService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public UserToken GetToken(string token)
        {
            var userToken = GetAll().FirstOrDefault(c => c.Token == token);
            return userToken;
        }
    }
}
