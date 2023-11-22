using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using System;

namespace DGS.Core.Services.Setting
{
    public interface IUserService : IBaseService<User>
    {
        User GetUser(string userName);
        User GetUser(string userName, string password);
        User GetUser(Guid userId);
        public User GetUserByType(UserType userType);
    }
}
