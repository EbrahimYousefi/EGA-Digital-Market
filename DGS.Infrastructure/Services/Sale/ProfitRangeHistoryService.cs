using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Sale
{
    public class ProfitRangeHistoryService : Repository<ProfitRangeHistory>, IProfitRangeHistoryService
    {
        public ProfitRangeHistoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
