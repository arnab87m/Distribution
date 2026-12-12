using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class GrossProfitModelView
    {
        public List<GrossProfitDetails> grossProfitList { get; set; }
    }
    public class GrossProfitDetails
    {
        public string Zone { get; set; }
        public decimal? MilkSales { get; set; }
        public decimal? MilkPurchase { get; set; }
        public decimal? ProductSales { get; set; }
        public decimal? ProductPurchase { get; set; }
        public decimal? grossProfit { get; set; }
    }
}