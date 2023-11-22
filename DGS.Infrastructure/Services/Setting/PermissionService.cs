using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;

namespace DGS.Infrastructure.Services.Setting
{
    public class PermissionService : Repository<Permission>, IPermissionService
    {
        public PermissionService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
