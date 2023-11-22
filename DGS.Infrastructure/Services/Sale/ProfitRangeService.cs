using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class ProfitRangeService : Repository<ProfitRange>, IProfitRangeService
    {
        public ProfitRangeService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
