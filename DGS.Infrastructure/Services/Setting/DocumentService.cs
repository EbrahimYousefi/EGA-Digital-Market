using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;

namespace DGS.Infrastructure.Services.Setting
{
    public class DocumentService : Repository<Document>, IDocumentService
    {
        public DocumentService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
