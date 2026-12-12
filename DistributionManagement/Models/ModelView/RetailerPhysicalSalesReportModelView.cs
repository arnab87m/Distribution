using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class RetailerPhysicalSalesReportModelView
    {
        public List<PhysicalSalesReport> listSalesReport { get; set; }
        public List<MonthReport> monthReportList { get; set; }
        public long? Year { get; set; }
    }

    public class PhysicalSalesReport
    {
        public long? RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public decimal? MilkSales { get; set; }
        public decimal? AvgMilkSales { get; set; }
        public decimal? ProductSales { get; set; }
        public decimal? AvgProductSales { get; set; }
        public long? zoneId { get; set; }
        public long? routeId { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? AvgAmount { get; set; }
    }

    public class MonthReport
    {
        public string RetailerCode { get; set; }
        public decimal? MilkAvgMorn { get; set; }
        public decimal? MilkAvgEve { get; set; }
        public string Month { get; set; }
        public long? MonthId { get; set; }
      
    }
}