using Agrin2.Data;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.Services.Blogs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Infrastructure.Services.Blogs
{
    public class BlogService : Repository<Blog>, IBlogService
    {
        public BlogService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
