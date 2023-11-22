using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using System;
using System.Linq;

namespace DGS.Infrastructure.Services.Setting
{
    public class UserService : Repository<User>, IUserService
    {
        public UserService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public User GetUser(string userName)
        {           
            var user = GetAll().FirstOrDefault(c => c.UserName == userName);
            return user;
        }

        public User GetUser(string userName, string password)
        {
            var user = GetAll().FirstOrDefault(c => c.UserName == userName && c.Password == password);
            return user;
        }

        public User GetUser(Guid userId)
        {
            var user = GetAll().FirstOrDefault(c => c.Id == userId);
            return user;
        }

        public User GetUserByType(UserType userType)
        {
            var user = GetAll().FirstOrDefault(c => c.UserType == userType);
            return user;
        }
    }
}
