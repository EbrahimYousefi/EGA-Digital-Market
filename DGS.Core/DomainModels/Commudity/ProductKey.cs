using Agrin2.Entities;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductKey : BaseEntity
    {
        public string Key { get; set; }
        public Guid ProductUserId { get; set; }
        public bool IsExpired { get; set; }
        public ProductKeyType? ProductKeyType { get; set; }

        public virtual ProductUser ProductUser { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }

    }

    public enum ProductKeyType
    {
        TextKey,
        FileKey
    }
}
