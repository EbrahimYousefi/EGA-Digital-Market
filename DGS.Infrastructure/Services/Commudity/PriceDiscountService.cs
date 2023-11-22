using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;

namespace DGS.Infrastructure.Services.Commudity
{
    public class PriceDiscountService : Repository<PriceDiscount>, IPriceDiscountService
    {
        public PriceDiscountService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
