using DGS.Core.DomainModels.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Communication
{
    public class SendNotificationViewModel : BaseViewModel
    {
        public Guid From { get; set; }
        public Guid To { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ReadDate { get; set; }
        public string Title { get; set; }
        public NotificationType NotificationType { get; set; }
        public EntityType EntityType { get; set; }
        public Guid RelatedId { get; set; }
    }
}
