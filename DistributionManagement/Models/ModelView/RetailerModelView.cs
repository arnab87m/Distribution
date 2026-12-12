using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class RetailerModelView
    {
        public long Id { get; set; }

           [Required(ErrorMessage = "Retailer Code field is required.")]
        public string RetailerCode { get; set; }

           [Required(ErrorMessage = "Zone Code field is required.")]
        public Nullable<long> ZoneCode { get; set; }

           public Nullable<long> TripId { get; set; }
           public long? ProductTripId { get; set; }

        public string Zone { get; set; }
          [Required(ErrorMessage = "Retailer Name field is required.")]
        public string RetailerName { get; set; }
        public string Address { get; set; }
        public Nullable<long> SerialNo { get; set; }
        public string TinNo { get; set; }

        public string morning { get; set; }
        public string evening { get; set; }

        public string product { get; set; }


        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression("^[+0-9]*$", ErrorMessage = "Invalid Mobile number")]

        public Nullable<long> MobileNo { get; set; }

        public Nullable<long> BankId { get; set; }
        public Nullable<long> MorningRoute { get; set; }
        public Nullable<long> EveningRoute { get; set; }
        public Nullable<long> ProductRoute { get; set; }
        public Nullable<decimal> SecurityDeposite { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public string BalanceType { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
        public Nullable<decimal> CreditLimit { get; set; }
        public Nullable<decimal> YearlyTarget { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public long CompanyId { get; set; }
        public bool IsActive { get; set; }

        public bool IsBlacklist { get; set; }
        public Nullable<decimal> ExtendedCreditLimit { get; set; }
        public string Status { get; set; }
    }
}