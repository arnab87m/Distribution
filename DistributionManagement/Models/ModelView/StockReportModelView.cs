using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class StockReportModelView
    {
        public List<StockReportProduct> listStockReportProduct { get; set; }
        public List<StockReportIceCream> listStockReportIceCream { get; set; }

        public List<StockReportMilk> listStockMilk { get; set; }

        public string DateFrom { get; set; }
        public string DateTo { get; set; }
    }

    public class StockReportIceCream
    {
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? OpeningStock { get; set; }
        public decimal? Purchase { get; set; }
        public decimal? Sales { get; set; }
        public decimal? ClosingStock { get; set; }
        public decimal? PurQuan { get; set; }
        public decimal? SaleQuan { get; set; }
        public long? DsrNo { get; set; }
        public decimal? ActualOpStock { get; set; }
    }

    public class StockReportProduct
    {
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? OpeningStock { get; set; }
        public decimal? Purchase { get; set; }
        public decimal? Sales { get; set; }
        public decimal? ClosingStock { get; set; }
        public decimal? PurQuan { get; set; }
        public decimal? SaleQuan { get; set; }
        public long? DsrNo { get; set; }
        public decimal? ActualOpStock { get; set; }
    }

    public class StockReportMilk
    {
        public string MilkName { get; set; }
        public long? MilkId { get; set; }
        public decimal? OpeningStock { get; set; }
        public decimal? Purchase { get; set; }
        public decimal? Sales { get; set; }
        public decimal? ClosingStock { get; set; }
        public decimal? PurQuan { get; set; }
        public decimal? SaleQuan { get; set; }
        public decimal? ActualOpStock { get; set; }
        public long? Tableid { get; set; }
    }
}