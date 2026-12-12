using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class SaleTaxModelView
    {
        public List<PurchaseDetails> listPurchaseDetails { get; set; }
        public List<Purchase> purchaseList { get; set; }
        public List<SalesDetails> listSalesDetails { get; set; }
        public decimal? NetPurchaseValue { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? GrossValue { get; set; }
      
    }

    public class PurchaseDetails
    {
        public string Section { get; set; }
        public decimal? NetPurchaseValue { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? VatPercentage { get; set; }
    }

    public class SalesDetails
    {
        public long PartyId { get; set; }
        public string Section { get; set; }
        public decimal? NetPurchaseValue { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? VatPercentage { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }

    public class Purchase
    {
        public string Section { get; set; }
        public long PartyId { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? VatPercentage { get; set; }

    }

}