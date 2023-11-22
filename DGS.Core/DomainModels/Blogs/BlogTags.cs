using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Blogs
{
    public class BlogTags : BaseEntity
    {
        public Guid BlogId { get; set; }
        public Guid TagsId { get; set; }

        public virtual Blog Blog { get; set; }
        public virtual Tags Tags { get; set; }
    }
}
