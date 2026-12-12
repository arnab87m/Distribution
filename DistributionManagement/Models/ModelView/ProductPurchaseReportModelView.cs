using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace DistributionManagement.Models
{
    public class ProductPurchaseReportModelView
    {
        public List<ProductPurchaseList> productPurchaseList { get; set; }
        public List<PurchaseListMilk> milkPurchaseList { get; set; }
        public List<VatDetails> vatDet { get; set; }
    }

    public class PurchaseListMilk
    {
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }
        public decimal? GrossMilkQuantity { get; set; }
    }

    public class ProductPurchaseList
    {
        public long Id { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? GrossAmountMilk { get; set; }
        public decimal? ExemptedAmount { get; set; }
        public decimal? FiveAmount { get; set; }
        public decimal? FiveVat { get; set; }
        public decimal? ThirteenAmount { get; set; }
        public decimal? ThirteenVat { get; set; }
        public decimal? FourteenAmount { get; set; }
        public decimal? FourteenVat { get; set; }
        public string InvoiceNo { get; set; }
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }
        public decimal? GrossQuantity { get; set; }

        public decimal? SixAmount { get; set; }
        public decimal? SixVat { get; set; }
        public decimal? FifteenAmount { get; set; }
        public decimal? FifteeneVat { get; set; }

        public decimal? VatAmount { get; set; }
        public decimal? vatPer { get; set; }
        public decimal? Amount { get; set; }

        

    }
    public class VatDetails
    {
        public decimal? vatAmo { get; set; }
        public decimal? vatPer { get; set; }
        public decimal? onlyVat { get; set; }
    }
}