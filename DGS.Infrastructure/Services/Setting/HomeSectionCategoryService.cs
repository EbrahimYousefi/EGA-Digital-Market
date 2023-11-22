using Agrin2.Data;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Setting
{
    public class HomeSectionCategoryService : Repository<HomeSectionCategory>, IHomeSectionCategoryService
    {
        public HomeSectionCategoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
