using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ConjugateSalesModelView
    {
        public List<IceCreamWithGST> listIceCreamWithGST { get; set; }
        public List<ProductWithVat5> listProductWithVat5 { get; set; }
        public List<ProductWithVat13> listProductWithVat13 { get; set; }
        public List<ProductWithVat14> listProductWithVat14 { get; set; }
        public List<NonTaxProduct> listNonTaxProduct { get; set; }
        public List<NonTaxMilk> listNonTaxMilk { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

        
    }

  
    public class ProductWithVat5
    {
        public string Hsn_Code { get; set; }
        public string Section { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? VatPercentage { get; set; }
        public string UnitConver { get; set; }
    }

    public class IceCreamWithGST
    {
        public string Hsn_Code { get; set; }
        public string Section { get; set; }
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

    public class ProductWithVat13
    {
        public string Section { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }

    public class ProductWithVat14
    {
        public string Section { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public string UnitDesciption { get; set; }
        public long ProductId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }

    public class NonTaxProduct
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

    }

    public class NonTaxMilk
    {
        public string Hsn_Code { get; set; }
        public string Section { get; set; }
        public string MilkType { get; set; }
        public long MilkTypeId { get; set; }
        public decimal? SaleValue { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? Quantity { get; set; }

    }
}