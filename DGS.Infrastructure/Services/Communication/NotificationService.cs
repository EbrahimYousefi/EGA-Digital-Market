using Agrin2.Data;
using DGS.Core.DomainModels.Communication;
using DGS.Core.Services.Communication;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Communication
{
    public class NotificationService : Repository<Notification>, INotificationService
    {
        public NotificationService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
    }
}
