using Agrin2.Data;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.Services.Blogs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Blogs
{
    public class BlogRelatedProductsService : Repository<BlogRelatedProducts>, IBlogRelatedProductsService
    {
        public BlogRelatedProductsService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
