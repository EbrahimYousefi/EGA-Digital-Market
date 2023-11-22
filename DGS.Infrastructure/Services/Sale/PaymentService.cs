using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class PaymentService : Repository<Payment>, IPaymentService
    {
        public PaymentService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
