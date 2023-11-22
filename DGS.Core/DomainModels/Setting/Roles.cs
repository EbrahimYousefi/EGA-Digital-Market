using Agrin2.Entities;
using System.Collections.Generic;

namespace DGS.Core.DomainModels.Setting
{
    public class Roles : BaseEntity
    {
        public string Title { get; set; }
        public int Code { get; set; }

        public virtual ICollection<Permission> Permissions { get; set; }
        public virtual ICollection<RoleSections> RoleSections { get; set; }
    }
}
