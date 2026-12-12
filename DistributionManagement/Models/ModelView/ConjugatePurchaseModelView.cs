using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ConjugatePurchaseModelView
    {
        public List<PurchaseProductWithVat5> listProductWithVat5 { get; set; }
        public List<PurchaseProductWithVat13> listProductWithVat13 { get; set; }
        public List<PurchaseProductWithVat14> listProductWithVat14 { get; set; }
        public List<PurchaseNonTaxProduct> listNonTaxProduct { get; set; }
        public List<PurchaseNonTaxMilk> listNonTaxMilk { get; set; }
        public List<TaxList> taxList { get; set; }

        public List<PurchaseProductAllVat> listAllProduct { get; set; }

        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }
    }

    public class TaxList
    {
        public decimal? TaxRate { get; set; }
    }
    public class PurchaseProductAllVat
    {
        public string Hsn_Code { get; set; }
        public decimal? TaxRate { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }
        public string KgUnit { get; set; }
    }

    public class PurchaseProductWithVat5
    {
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }
    }

    public class PurchaseProductWithVat13
    {
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }

    public class PurchaseProductWithVat14
    {
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }

    public class PurchaseNonTaxProduct
    {
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }

    public class PurchaseNonTaxMilk
    {
        public string MilkType { get; set; }
        public long MilkTypeId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }
}