using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.Core.DomainModels.Setting
{
    public class Document : BaseEntity
    {
        public string FileName { get; set; }
        public string OriginName { get; set; }
        public string EntityName { get; set; }
        public Guid RelatedId { get; set; }
        public DocumentType DocumentType { get; set; }
    }

    public enum DocumentType
    {
        ProductGalleryImage,
        ProductCoverImage,
        Icon,
        Logo,
        ProductUserFiles,
        UserPersonalFile,
        UserAddressFile,
        UserBusinessFile,
        UserCertificateBusinessFile,
        Contacts,
        ProfileImage,
        UserPassportImage,
        UserSelfiePhoto,
        ChatFile,
        SliderWebViewImage,
        SliderMobileViewImage,
        ProductUserKeyFiles
    }
}
