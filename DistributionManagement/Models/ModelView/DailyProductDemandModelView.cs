using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class DailyProductDemandModelView
    {
        public List<ProductDemandList> productDemandList { get; set; }
        public string Zone { get; set; }
        public string Route { get; set; }
        public string Trip { get; set; }
    }

    public class ProductDemandList
    {
        public long ProductId { get; set; }
        public long? TripId { get; set; }
        public string TripName { get; set; }
        public string Hsn_Code { get; set; }
        public string ProductName { get; set; }
        public string PackUnit { get; set; }
        public long? PackSize { get; set; }
        public decimal? Quantity { get; set; }
        public decimal Amount { get; set; }

    }
}