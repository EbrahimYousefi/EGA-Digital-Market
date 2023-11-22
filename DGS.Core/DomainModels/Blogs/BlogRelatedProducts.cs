using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Blogs
{
    public class BlogRelatedProducts : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid BlogId { get; set; }

        public virtual Product Product { get; set; }
        public virtual Blog Blog { get; set; }
    }
}
