using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class PartyModelView
    {
        public long Id { get; set; }
        public long ZoneId { get; set; }
        public string ZoneName { get; set; }
        public string PartyCode { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public Nullable<decimal> OpeningCrate { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public long CompanyName { get; set; }
    }
}