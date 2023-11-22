using Agrin2.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.Core.DomainModels.Commudity
{
    public class Tag : BaseEntity
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public int Code { get; set; }
        public byte[] Icon { get; set; }
        public TagType TagType { get; set; }

        public virtual ICollection<ProductTag> ProductTags { get; set; }
        public virtual ICollection<CategoryTag> CategoryTags { get; set; }

    }
    public enum TagType
    {
        [Display(Name = "Platform")]
        Platform,
        [Display(Name = "Language")]
        Language,
        [Display(Name = "Available on")]
        AvailableOn
    }
}
