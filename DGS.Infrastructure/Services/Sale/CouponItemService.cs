using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class CouponItemService : Repository<CouponItems>, ICouponItemService
    {
        public CouponItemService(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {
        }
    }
}
