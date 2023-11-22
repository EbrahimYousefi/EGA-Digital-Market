using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DGS.Infrastructure.Services.Sale
{
    public class PaymentTokenService :  Repository<PaymentToken>, IPaymentTokenService
    {
        public PaymentTokenService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public PaymentToken GetToken(string token)
        {
            var paymentToken = GetAll().FirstOrDefault(c => c.Token == token);
            return paymentToken;
        }
    }
}
