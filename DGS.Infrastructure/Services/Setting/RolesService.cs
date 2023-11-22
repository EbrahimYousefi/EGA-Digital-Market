using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;

namespace DGS.Infrastructure.Services.Setting
{
    public class RolesService : Repository<Roles>, IRolesService
    {
        public RolesService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
