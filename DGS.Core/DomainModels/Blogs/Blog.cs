using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Blogs
{
    public class Blog : BaseEntity
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public string EnglishShortDescription { get; set; }
        public string ArabicShortDescription { get; set; }
        public string KurdishShortDescription { get; set; }
        public string RussianShortDescription { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string RussianDescription { get; set; }
        public BlogType BlogType { get; set; }
        public int Code { get; set; }
        public Guid UserId { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<BlogTags> BlogTags { get; set; }
        public virtual ICollection<BlogRelatedProducts> BlogRelatedProducts { get; set; }
    }

    public enum BlogType
    {
        News,
        [Display(Name = "Last Games")]
        LastGames,
        Softwares,
        Hardwares,
        [Display(Name = "Last offers")]
        Lastoffers,
        Community
    }
}
