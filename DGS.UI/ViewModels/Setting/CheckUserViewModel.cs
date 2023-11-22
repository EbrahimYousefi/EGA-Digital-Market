using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.ViewModels.Commudity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class CheckUserViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string MobileCode { get; set; }
        public bool IsLogin { get; set; }
    }
}
