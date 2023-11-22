using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;

namespace DGS.Infrastructure.Services.Commudity
{
    public class ProductTagService : Repository<ProductTag>, IProductTagService
    {
        public ProductTagService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
