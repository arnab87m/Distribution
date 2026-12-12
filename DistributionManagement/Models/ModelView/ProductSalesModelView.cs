using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ProductSalesModelView
    {
        public decimal? Quantity { get; set; }
        public decimal? TotalAmount { get; set; }
        public List<ProductSalesList> productSalesList { get; set; }
        public List<SalesProductList> salesProductList { get; set; }
    }

    public class SalesProductList
    {
        public long Value { get; set; }
        public string Text { get; set; }
    }

    public class ProductSalesList
    {
        public long Id { get; set; }
        public string RetailerName { get; set; }

        public decimal? Quantity { get; set; }
        public decimal? Amount { get; set; }
        public string Date { get; set; }

    }
}