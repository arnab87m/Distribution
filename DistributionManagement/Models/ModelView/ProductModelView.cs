using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ProductModelView
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "Product Code field is required.")]
        public long ProductId { get; set; }
        public string Hsn_Code { get; set; }
        public string ProductCode { get; set; }
        public string BasicProductName { get; set; }
        public long PackSize { get; set; }
        public long Unit { get; set; }
        public string PackUnitCode { get; set; }
        public long PackUnit { get; set; }
        public Nullable<long> DecimalPlace { get; set; }
        public long? DsrPosition { get; set; }
        public Nullable<decimal> PurchasePriceB { get; set; }
        public Nullable<decimal> PurchasePriceN { get; set; }
        public Nullable<decimal> RetailerPriceB { get; set; }
        public Nullable<decimal> RetailerPriceN { get; set; }
        public Nullable<decimal> Vat { get; set; }
        public Nullable<decimal> OpeningStock { get; set; }
        public bool IsActive { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public long CompanyId { get; set; }
    }
}