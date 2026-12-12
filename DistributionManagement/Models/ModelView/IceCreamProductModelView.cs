using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DistributionManagement.Models
{
    public class IceCreamProductModelView
    {
        public long Id { get; set; }
        public long IceType_Id { get; set; }
        public long PackSize { get; set; }
        public Nullable<long> UnitId { get; set; }
        public long PackSizeUnitId { get; set; }
        public Nullable<long> DecimalPlace { get; set; }
        public Nullable<long> DsrPosition { get; set; }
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
        public long AreaId { get; set; }
        public string Hsn_Code { get; set; }
          public string IceTypeCode { get; set; }
        public string IceType { get; set; }
        public string PackUnitCode{get;set;}
    }
}
