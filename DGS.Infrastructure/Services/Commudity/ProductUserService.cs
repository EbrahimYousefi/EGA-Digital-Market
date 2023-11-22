using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DGS.Infrastructure.Services.Commudity
{
    public class ProductUserService : Repository<ProductUser>, IProductUserService
    {
        public ProductUserService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public ProductUser GetByCode(int code)
        {
            var productUser = GetAll().FirstOrDefault(c => c.Code == code);
            return productUser;
        }
    }
}
