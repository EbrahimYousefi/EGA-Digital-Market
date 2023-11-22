using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.Services.Sale
{
    public interface IPaymentTokenService : IBaseService<PaymentToken>
    {
        PaymentToken GetToken(string token);
    }
}
