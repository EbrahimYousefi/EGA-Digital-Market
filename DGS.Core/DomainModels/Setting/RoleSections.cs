using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class RoleSections : BaseEntity
    {
        public string Url { get; set; }
        public Guid RolesId { get; set; }

        public virtual Roles Roles { get; set; }
    }
}
