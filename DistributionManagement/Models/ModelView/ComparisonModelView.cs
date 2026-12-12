using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ComparisonModelView
    {
        public List<ComparisonList> listComparison { get; set; }
        public List<RetailerSalesComparison> listSaleComparison { get; set; }
        public List<AvgRetailerSalesComparison> AvglistSaleComparison { get; set; }

        public List<TurnOver> listTurnOver{ get; set; }
    }

    public class ComparisonList
    {
        public string BusinessType { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? PreQuantity { get; set; }
        public decimal? CurQuantity { get; set; }
        public decimal? TrendQuantity { get; set; }
        public decimal? TrendPercentage { get; set; }
        public decimal? CurAvg { get; set; }
        public decimal? PreAvg { get; set; }


    }

    public class RetailerSalesComparison
    {
        public long? PartyId { get; set; }
        public long? Id { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public decimal? PreMilkAvg { get; set; }
        public decimal? CurMilkAvg { get; set; }
        public decimal? PreProductAvg { get; set; }
        public decimal? CurProductAvg { get; set; }
        public decimal? TrendMilkPercent { get; set; }
        public decimal? TrendProductPercent { get; set; }
        public decimal? PreProQuantity { get; set; }
        public decimal? PreMilkQuantity { get; set; }
        public decimal? CurProQuantity { get; set; }
        public decimal? CurMilkQuantity { get; set; }

    }

    public class AvgRetailerSalesComparison
    {
        public long? Id { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public decimal? PreMilkAvg { get; set; }
        public decimal? CurMilkAvg { get; set; }
        public decimal? PreProductAvg { get; set; }
        public decimal? CurProductAvg { get; set; }
        public decimal? TrendMilkPercent { get; set; }
        public decimal? TrendProductPercent { get; set; }
        public decimal? PreProQuantity { get; set; }
        public decimal? PreMilkQuantity { get; set; }
        public decimal? CurProQuantity { get; set; }
        public decimal? CurMilkQuantity { get; set; }

    }

    public class TurnOver
    {
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public decimal? PreMilkValue { get; set; }
        public decimal? CurMilkValue { get; set; }
        public decimal? PreProductValue { get; set; }
        public decimal? CurProductValue { get; set; }
        public decimal? TrendMilkValue { get; set; }
        public decimal? TrendProductValue { get; set; }
        public decimal? PreProQuantity { get; set; }
        public decimal? PreMilkQuantity { get; set; }
        public decimal? CurProQuantity { get; set; }
        public decimal? CurMilkQuantity { get; set; }

    }
}