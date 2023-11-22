using Agrin2.Data;
using DGS.Core.DomainModels.Balance;
using DGS.Core.Services.Balance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Balance
{
    public class WalletProgressHistoryService : Repository<WalletProgressHistory>, IWalletProgressHistoryService
    {
        public WalletProgressHistoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
