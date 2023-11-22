using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Blogs
{
    public class News : BaseEntity
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public NewsUser NewsUser { get; set; }

        public Guid UserId { get; set; }

        public virtual User User { get; set; }
    }

    public enum NewsUser
    {
        Seller,
        Customer,
        [Display(Name = "Seller / Customer")]
        Both
    }
}
