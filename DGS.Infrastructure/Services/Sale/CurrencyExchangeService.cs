using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class CurrencyExchangeService : Repository<CurrencyExchange>, ICurrencyExchangeService
    {
        public CurrencyExchangeService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
