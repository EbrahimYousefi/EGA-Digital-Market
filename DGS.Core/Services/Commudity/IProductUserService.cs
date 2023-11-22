using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.Services.Commudity
{
    public interface IProductUserService : IBaseService<ProductUser>
    {
       ProductUser GetByCode(int code);
    }
}
