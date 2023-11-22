using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Commudity
{
    public class CategoryTag : BaseEntity
    {
        public Guid CategoryId { get; set; }
        public Guid TagId { get; set; }

        public virtual Category Category { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
