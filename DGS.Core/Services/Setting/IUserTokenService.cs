using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.Services.Setting
{
    public interface IUserTokenService : IBaseService<UserToken>
    {
        UserToken GetToken(string token);
    }
}
