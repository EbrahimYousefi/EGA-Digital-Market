using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class Slider : BaseEntity
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public Guid? ProductId { get; set; }
        public string Link { get; set; }
        public int Code { get; set; }

        public virtual Product Product { get; set; }
    }
}
