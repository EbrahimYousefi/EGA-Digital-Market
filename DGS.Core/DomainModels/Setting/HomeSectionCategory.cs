using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class HomeSectionCategory : BaseEntity
    {
        public Guid HomeSectionId { get; set; }
        public Guid CategoryId { get; set; }

        public virtual HomeSection HomeSection { get; set; }
        public virtual Category Category { get; set; }
    }
}
