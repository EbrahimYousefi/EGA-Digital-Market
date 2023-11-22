using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class HomeSection : BaseEntity
    {
        public string Title { get; set; }
        public string KurdishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string RussianTitle { get; set; }

        public int ViewOrder { get; set; }
        public SectionDesign SectionDesign { get; set; }

        public virtual ICollection<HomeSectionCategory> HomeSectionCategories { get; set; }
    }

    public enum SectionDesign
    {
        [Display(Name = "Design 1")]
        DesignOne,

        [Display(Name = "Design 2")]
        DesignTwo,

        [Display(Name = "Design 3")]
        DesignThree,

        [Display(Name = "Design 4")]
        DesignFour,
    }
}
