using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Blogs
{
    public class Tags : BaseEntity
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }

        public virtual ICollection<BlogTags> BlogTags { get; set; }
    }
}
