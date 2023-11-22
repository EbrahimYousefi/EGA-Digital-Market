using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductCategory : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid CategoryId { get; set; }

        public virtual Product Product { get; set; }
        public virtual Category Category { get; set; }
    }
}
