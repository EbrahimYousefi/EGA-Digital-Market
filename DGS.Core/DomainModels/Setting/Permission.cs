using Agrin2.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Setting
{
    public class Permission : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }

        public virtual User User { get; set; }
        public virtual Roles Roles { get; set; }
    }
}
