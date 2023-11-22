using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Setting
{
    public class UserBlockHistoryService : Repository<UserBlockHistory>, IUserBlockHistoryService
    {
        public UserBlockHistoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
