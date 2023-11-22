using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class UserInformationViewModel : BaseViewModel
    {
        public UserInformationViewModel()
        {
            UserRoles = new List<string>();
        }

        public string UserName { get; set; }
        public string EnglishName { get; set; }
        public string Email { get; set; }
        public bool RequestBecomeSeller { get; set; }
        public SellerType RequestBecomeSellerType { get; set; }
        public RequestBecomeSellerStatus RequestBecomeSellerStatus { get; set; }
        public UserType? UserType { get; set; }
        public int Code { get; set; }
        public bool IsVerified { get; set; }
        public bool NeedToVerification { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool HasNews { get; set; }

        public float TotalPaid { get; set; }
        public int TotalPurchases { get; set; }

        public DocumentViewModel ProfilePhoto { get; set; }

        public List<string> UserRoles { get; set; }
    }
}
