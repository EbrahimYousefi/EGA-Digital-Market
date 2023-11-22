using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class UserAddress : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid CountryId { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public bool IsDefault { get; set; }
        public AddressType AddressType { get; set; }

        public virtual User User { get; set; }
        public virtual Country Country { get; set; }
    }

    public enum AddressType
    {
        DefaultAddress,
        RegisteredAddress,
        BusinessAddress,
        ResidentialAddress
    }
}
