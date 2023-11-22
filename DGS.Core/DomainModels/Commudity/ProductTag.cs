
using Agrin2.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductTag : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid TagId { get; set; }

        public virtual Tag Tag { get; set; }
        public virtual Product Product { get; set; }

    }
}
