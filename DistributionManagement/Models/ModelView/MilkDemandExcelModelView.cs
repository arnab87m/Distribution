using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MilkDemandExcelModelView
    {
      
        public string RetailerCode { get; set; }
        public string Trip { get; set; }
        public string BankName { get; set; }
        public string MilkType { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
       
        public string MrNo { get; set; }
        public Nullable<decimal> Deposite { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
       
        public string DemandDt { get; set; }
     
        public Nullable<long> MorningDemand { get; set; }
        public Nullable<long> EveningDemand { get; set; }
        public Nullable<decimal> Rate { get; set; }
 
    }
}