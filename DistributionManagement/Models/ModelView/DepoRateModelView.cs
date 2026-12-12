using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class DepoRateModelView
    {
        public long Id { get; set; }
        public long DepoId { get; set; }
        public string DepoName { get; set; }
        public long ZoneId { get; set; }
        public string ZoneName { get; set; }
        public long MilkTypeId { get; set; }
        public string MilkName { get; set; }
        public Nullable<long> MorningCrate { get; set; }
        public Nullable<long> EveningCrate { get; set; }
        public Nullable<decimal> PurchasePrice { get; set; }
        public long CompanyId { get; set; }
        public bool IsActive { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }
}