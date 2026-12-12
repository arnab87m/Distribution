using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MilkDemandModelView
    {
        public long Id { get; set; }
        public long RetailerId { get; set; }
        public string RetailerName { get; set; }
       
        public string RetailerCode { get; set; }

        public string TripName { get; set; }
        public string Zone { get; set; }

        //[DisplayFormat(DataFormatString = "{dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime GivenDate { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
          [Required(ErrorMessage = "Trip Value Can't Be Null")]
        public Nullable<long> Trip { get; set; }
        public string MrNo { get; set; }
        public Nullable<decimal> Deposite { get; set; }
        public Nullable<decimal> TotalDemand { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string CreBy { get; set; }
        public string CreOn { get; set; }
        public string ModBy { get; set; }
        public string ModOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string Date { get; set; }
       [Required(ErrorMessage = "Please Select Any Transaction Type")]
        public Nullable<long> BankId { get; set; }
       public long InvoiceNo { get; set; }
        public long AreaId { get; set; }
        public List<MilkTypeList> milkList { get; set; }

        public decimal? GrandDemand { get; set; }

        public Nullable<decimal> ClosingWithCredit { get; set; }
    }

    public class MilkTypeList
    {
        public long? TripId { get; set; }
        public long MilkTypeId { get; set; }
        public long MilkDemandId { get; set; }
        public string MilkType { get; set; }
        public decimal? Rate { get; set; }
        public decimal? MorningDemand { get; set; }
        public decimal? EveningDemand { get; set; }
        public decimal Amount { get; set; }


    }
}