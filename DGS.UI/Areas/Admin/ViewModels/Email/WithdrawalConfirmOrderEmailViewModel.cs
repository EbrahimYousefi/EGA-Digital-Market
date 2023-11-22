using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class WithdrawalConfirmOrderEmailViewModel
    {
        public string EnglishTitle { get; set; }

        public float Price { get; set; }

        public Guid ProductUserId { get; set; }

        public Currency Currency { get; set; }
    }
}
