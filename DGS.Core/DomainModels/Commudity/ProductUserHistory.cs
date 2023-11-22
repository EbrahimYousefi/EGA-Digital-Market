using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductUserHistory : BaseEntity
    {
        public Status Status { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string Message { get; set; }
        public Guid ProductUserId { get; set; }

        public virtual ProductUser ProductUser { get; set; }
    }

    public enum Status
    {
        Waiting,
        Accepted,
        Rejected,
        Suspended
    }

}
