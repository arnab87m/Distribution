using System.Collections.Generic;
using System;

namespace DistributionManagement.Models
{
    public class ProductDistributionModelView
    {
        public List<ProductDistributionList> productDistributionList { get; set; }
        public List<ProductDistributionList_GST> productDistributionList_GST { get; set; }
        public List<ProductWiseList> productWiseList { get; set; }
        public string MrNo { get; set; }
        public string DemandDate { get; set; }

    }
    public class ProductDistributionList
    {
        public long RetailerCodeInt { get; set; }
        public long RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerAddress { get; set; }
        public long ProductId { get; set; }
        public string Hsn_Code { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public long? DsrPossition { get; set; }
        public string PackUnit { get; set; }
        public string Date { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? AvgQuantity { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AvgAmount { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? VatPercentage { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalVatAmount { get; set; }
        public decimal? TotalAmountRow { get; set; }
        public decimal? UnitPrice { get; set; }
        public string ChallanNo { get; set; }
        public long? SerialNo { get; set; }
        public long? InvoiceNo { get; set; }
        public string Zone { get; set; }
        public string Route { get; set; }
        public DateTime? DateCalc { get; set; }

        public long? DemandId { get; set; }
        public bool IsBlack { get; set; }

    }

    public class ProductDistributionList_GST
    {
        public long? InvoiceNo { get; set; }
        public long RetailerCodeInt { get; set; }
        public long RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerAddress { get; set; }
        public long ProductId { get; set; }
        public string Hsn_Code { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public long? DsrPossition { get; set; }
        public string PackUnit { get; set; }
        public string Date { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Amount { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? VatPercentage { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalVatAmount { get; set; }
        public decimal? TotalAmountRow { get; set; }
        public decimal? UnitPrice { get; set; }
        public string ChallanNo { get; set; }
        public long? SerialNo { get; set; }
        public string InvoPrefix { get; set; }

    }

    public class ProductWiseList
    {
        public long RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerAddress { get; set; }
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public long PackSize { get; set; }
        public long? DsrPossition { get; set; }
        public string PackUnit { get; set; }
        public string Date { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? AvgQuantity { get; set; }
        public decimal? AvgAmount { get; set; }


    }
}