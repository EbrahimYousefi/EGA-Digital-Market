using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class WithdrawalOrderItemHistoryService : Repository<WithdrawalOrderItemHistory>, IWithdrawalOrderItemHistoryService
    {
        public WithdrawalOrderItemHistoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
