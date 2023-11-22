using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Sale
{
    public class PaymentMethodService : Repository<PaymentMethod>, IPaymentMethodService
    {
        public PaymentMethodService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
