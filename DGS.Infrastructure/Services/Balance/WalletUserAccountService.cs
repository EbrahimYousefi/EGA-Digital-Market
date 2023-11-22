using Agrin2.Data;
using DGS.Core.DomainModels.Balance;
using DGS.Core.Services.Balance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Balance
{
    public class WalletUserAccountService : Repository<WalletUserAccount>, IWalletUserAccountService
    {
        public WalletUserAccountService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
