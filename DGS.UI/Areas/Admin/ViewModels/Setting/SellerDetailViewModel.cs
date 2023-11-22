using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Setting.User;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class SellerDetailViewModel
    {
        public Guid SellerId { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "NumberOfSales", ResourceType = typeof(UserResource))]
        public int NumberOfSales { get; set; }

        [Display(Name = "AvailableProducts", ResourceType = typeof(UserResource))]
        public int AvailableProducts { get; set; }

        [Display(Name = "NumberOfComplaint", ResourceType = typeof(UserResource))]
        public int NumberOfComplaint { get; set; }

        [Display(Name = "NumberOfLike", ResourceType = typeof(UserResource))]
        public int NumberOfLike { get; set; }

        [Display(Name = "TotalAmount", ResourceType = typeof(UserResource))]
        public float TotalAmount { get; set; }

        public Currency Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }
    }
}
