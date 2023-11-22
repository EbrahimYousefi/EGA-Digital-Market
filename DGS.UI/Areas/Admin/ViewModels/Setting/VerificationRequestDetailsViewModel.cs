using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class VerificationRequestDetailsViewModel
    {
        public DocumentViewModel UserPassportImage { get; set; }
        public DocumentViewModel UserSelfiePhoto { get; set; }
        public UserDetailViewModel UserInformation { get; set; }
    }
}
