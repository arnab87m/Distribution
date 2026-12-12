using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace DistributionManagement.Models
{
    public class ProductSalesReportModelView
    {
        public List<ZoneProductSalesList> zoneProductSalesList { get; set; }
        public List<DateWiseSalesList> dateWiseSalesList { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? ExemptedAmount { get; set; }
        public decimal? FiveAmount { get; set; }
        public decimal? FiveVat { get; set; }
        public decimal? ThirteenAmount { get; set; }
        public decimal? ThirteenVat { get; set; }
        public decimal? FourteenAmount { get; set; }
        public decimal? FourteenVat { get; set; }

        public List<MilsSalesList> milkList { get; set; }
        public List<SalesVatDetails> salesVat { get; set; }
    }
    public class SalesVatDetails
    {
        public decimal? vatAmo { get; set; }
        public decimal? vatPer { get; set; }
        public decimal? onlyVat { get; set; }
    }
    public class ZoneProductSalesList
    {
        public long Id { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? ExemptedAmount { get; set; }
        public decimal? FiveAmount { get; set; }
        public decimal? FiveVat { get; set; }
        public decimal? ThirteenAmount { get; set; }
        public decimal? ThirteenVat { get; set; }
        public decimal? FourteenAmount { get; set; }
        public decimal? FourteenVat { get; set; }
        public long? InvoiceNo { get; set; }
        public string Date { get; set; }

    }

    public class DateWiseSalesList
    {
        public long Id { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? ExemptedAmount { get; set; }
        public decimal? FiveAmount { get; set; }
        public decimal? FiveVat { get; set; }
        public decimal? ThirteenAmount { get; set; }
        public decimal? ThirteenVat { get; set; }
        public decimal? FourteenAmount { get; set; }
        public decimal? FourteenVat { get; set; }
        public long? InvoiceNo { get; set; }
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? SalesAmount { get; set; }
        public decimal? VatPercentage { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? MilkSaleValue { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Amount4Vat { get; set; }
        public string ChallanNo { get; set; }
        public string RetailerName { get; set; }
        public long? RetailerId { get; set; }
    }

    public class MilsSalesList
    {
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }
        public decimal? MilkSaleValue { get; set; }
    }
}