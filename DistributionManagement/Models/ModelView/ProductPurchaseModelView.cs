using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ProductPurchaseModelView
    {
        public long Id { get; set; }
        public long PartyId { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> TotalDemand { get; set; }
        public Nullable<decimal> TotalVat { get; set; }
        public Nullable<decimal> GrandTotal { get; set; }
        public List<PurchaseProductList> purchaseProductListDetails { get; set; }
        public string Date { get; set; }

        public string PartyName { get; set; }
    }

    public class PurchaseProductList
    {
        public long PurchaseProductId { get; set; }
        public long ProductId { get; set; }
        public string Product { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Demand { get; set; }
        public decimal? Amount { get; set; }
        public decimal? VatUnit { get; set; }
        public decimal? ProductVat { get; set; }

    }
}