using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;

namespace DGS.Infrastructure.Services.Commudity
{
    public class CategoryTagService : Repository<CategoryTag>, ICategoryTagService
    {
        public CategoryTagService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
