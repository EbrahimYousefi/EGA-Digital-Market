using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Commudity
{
    public class ProductUserPriceHistoryService : Repository<ProductUserPriceHistory>, IProductUserPriceHistoryService
    {
        public ProductUserPriceHistoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
