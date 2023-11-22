using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Notifications.NotificationViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Communication
{
    public class NotificationViewModel : BaseViewModel
    {
        public Guid From { get; set; }
        public Guid To { get; set; }

        [Display(Name = "Message", ResourceType = typeof(NotificationViewModelResource))]
        public string Message { get; set; }

        [Display(Name = "Date", ResourceType = typeof(NotificationViewModelResource))]
        public DateTime Date { get; set; }
        public DateTime? ReadDate { get; set; }

        [Display(Name = "Title", ResourceType = typeof(NotificationViewModelResource))]
        public string Title { get; set; }

        [Display(Name = "SenderEmail", ResourceType = typeof(NotificationViewModelResource))]
        public string SenderEmail { get; set; }

        [Display(Name = "SendTime", ResourceType = typeof(NotificationViewModelResource))]
        public string SendTime { get; set; }

        [Display(Name = "NotificationType", ResourceType = typeof(NotificationViewModelResource))]
        public NotificationType NotificationType { get; set; }
        public EntityType EntityType { get; set; }
        public UserType UserType { get; set; }
        public Guid RelatedId { get; set; }
        public bool IsVerified { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
    }

    public class NotificationViewModelList : BaseViewModel
    {
        [Display(Name = "Date", ResourceType = typeof(NotificationViewModelResource))]
        public DateTime Date { get; set; }

        [Display(Name = "Title", ResourceType = typeof(NotificationViewModelResource))]
        public string Title { get; set; }

        [Display(Name = "NotificationType", ResourceType = typeof(NotificationViewModelResource))]
        public NotificationType NotificationType { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(NotificationViewModelResource))]
        public string Detail { get { return "<a onclick='notificationDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
