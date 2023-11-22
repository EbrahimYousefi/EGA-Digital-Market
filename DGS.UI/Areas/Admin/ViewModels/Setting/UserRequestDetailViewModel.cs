using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class UserRequestDetailViewModel
    {
        public UserRequestDetailViewModel()
        {
            UserAddressFile = new List<DocumentViewModel>();
            UserPersonalFile = new List<DocumentViewModel>();
            UserBusinessFile = new List<DocumentViewModel>();
            UserCertificateBusinessFile = new List<DocumentViewModel>();
        }
        public List<DocumentViewModel> UserAddressFile { get; set; }
        public List<DocumentViewModel> UserPersonalFile { get; set; }
        public List<DocumentViewModel> UserBusinessFile { get; set; }
        public List<DocumentViewModel> UserCertificateBusinessFile { get; set; }
        public UserDetailViewModel UserInformation { get; set; }
        public AddressViewModel UserResidentialAddress { get; set; }
        public AddressViewModel UserBusinessAddress { get; set; }
        public AddressViewModel UserRegisteredAddress { get; set; }
    }
}
