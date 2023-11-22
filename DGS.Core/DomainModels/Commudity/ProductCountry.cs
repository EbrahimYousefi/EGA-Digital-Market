using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductCountry : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid CountryId { get; set; }

        public virtual Product Product { get; set; }
        public virtual Country Country { get; set; }
    }
}
