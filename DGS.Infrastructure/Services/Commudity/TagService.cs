using Agrin2.Data;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;

namespace DGS.Infrastructure.Services.Commudity
{
    public class TagService : Repository<Tag>, ITagService
    {
        public TagService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
