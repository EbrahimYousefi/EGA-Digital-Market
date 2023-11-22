using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Chat
{
    public class RoomViewModel
    {
        public Guid Id { get; set; }
        public Guid OrderItemId { get; set; }
        public bool IsAdministration { get; set; }
        public string Title { get; set; }
    }

    public class AdminRoomViewModel
    {
        public Guid Id { get; set; }
        public bool IsAdministration { get; set; }
        public string Title { get; set; }
        public int OrderItemNo { get; set; }
    }
}
