using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class UserToken : BaseEntity
    {
        public string Token { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public Guid UserId { get; set; }
        public UserTokenType UserTokenType { get; set; }

        public virtual User User { get; set; }
    }

    public enum UserTokenType
    {
        EmailConfirmation,
        ResetPassword
    }
}
