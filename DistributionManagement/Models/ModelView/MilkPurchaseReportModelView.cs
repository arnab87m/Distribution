using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MilkPurchaseReportModelView
    {
        public List<MilkPurchaseList> milkPurchaseList { get; set; }
        public List<MilkPurchaseListMain> milkPurchaseListMain { get; set; }
      
    }
    public class MilkPurchaseList
    {
        public long Id { get; set; }
        public decimal? Amount { get; set; }
        public long Quantity { get; set; }
        public string  MilkName { get; set; }
        public string InvoiceNo { get; set; }
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }
        public decimal? TotalDemand { get; set; }

        public string DepoName { get; set; }

    }

    public class MilkPurchaseListMain
    {
        public string IndividualMilkName { get; set; }
        public long MilkQuantity { get; set; }

    }
}