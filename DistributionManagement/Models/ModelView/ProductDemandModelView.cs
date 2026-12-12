using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ProductDemandModelView
    {
        public long Id { get; set; }
        public long RetailerId { get; set; }

        public string RetailerCode { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
        public Nullable<long> Trip { get; set; }
        public Nullable<long> InvoiceNo { get; set; }

        public string TripName { get; set; }
        public string MrNo { get; set; }
        public Nullable<decimal> Deposite { get; set; }
        public Nullable<decimal> TotalDemand { get; set; }
        public Nullable<decimal> Vat { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public string CreationBy { get; set; }
        public string ModificationBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string Creation { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string Modification { get; set; }
        public string Date { get; set; }
        public Nullable<long> BankId { get; set; }
        public long AreaId { get; set; }
        public List<ProductList> productListDetails { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public decimal? GrandDemand { get; set; }
        public decimal? OnlyProductDemand { get; set; }
        public decimal? VatTotal { get; set; }
        public string RetailerName { get; set; }


    }

    public class ProductList
    {
        public long? TripId { get; set; }
        public long ProductDemandId { get; set; }
        public long ProductId { get; set; }
        public long? DSR { get; set; }
        public string Product { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Demand { get; set; }
        public decimal? Amount { get; set; }
        public decimal? VatUnit { get; set; }
        public decimal? ProductVat { get; set; }

    }
}