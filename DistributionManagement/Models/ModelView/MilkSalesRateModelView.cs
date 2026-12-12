using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MilkSalesRateModelView
    {
        public long Id { get; set; }
           [Required(ErrorMessage = "Zone Code field is required.")]
        public long ZoneCode { get; set; }
           [Required(ErrorMessage = "Milk Code field is required.")]
           public long MilkCode { get; set; }
           [Required(ErrorMessage = "Zone is required.")]
        public string Zone { get; set; }
           [Required(ErrorMessage = "Milk Type field is required.")]
        public string MilkType { get; set; }

           public Nullable<long> MorningCrate { get; set; }
           public Nullable<long> EveningCrate { get; set; }
           public Nullable<decimal> PurchasePrice { get; set; }
           public Nullable<decimal> RetailerPrice { get; set; }
           public bool IsActive { get; set; }
           public Nullable<long> CreatedBy { get; set; }
           public Nullable<System.DateTime> CreatedOn { get; set; }
           public Nullable<long> ModifiedBy { get; set; }
           public Nullable<System.DateTime> ModifiedOn { get; set; }
          
    }
}