using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductUserBlackList : BaseEntity
    {

        public Guid SellerId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

    }
}
 