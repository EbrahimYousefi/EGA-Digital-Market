using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class YoutubeLink : BaseEntity
    {
        public string Link { get; set; }
        public Guid RelatedId { get; set; }
        public LinkType LinkType { get; set; }
    }

    public enum LinkType
    {
        Product,
        Blog
    }
}
