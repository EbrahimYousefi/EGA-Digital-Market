using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class AcceptWithdrawalViewModel : BaseViewModel
    {
        [Display(Name = "WithdrawalNo", ResourceType = typeof(OrderResource))]
        public int WithdrawalNo { get; set; }

        [Display(Name = "TransactionId", ResourceType = typeof(OrderResource))]
        [Required]
        public string TransactionId { get; set; }
    }


}
