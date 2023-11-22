using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class CouponService : Repository<Coupon>, ICouponService
    {
        public CouponService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
