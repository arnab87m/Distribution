using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DistributionManagement.Models
{
    public class GST_ModelView
    {
        public List<B2B_List> List_B2B { get; set; }
        public List<B2C_List> List_B2C { get; set; }
        public List<BillNumber> billNumber { get; set; }
    }

    public class B2B_List
    {
        public string GSTIN_UIN_Of_Recipient { get; set; }
        public string Invoice_Number { get; set; }
        public string Invoice_Date { get; set; }
        public decimal? Invoice_Value { get; set; }
        public string Place_Of_Supply { get; set; }
        public string Reverse_Charge { get; set; }
        public string Invoice_Type { get; set; }
        public string E_Commerce_GSTIN { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Cess_Amount { get; set; }
        public long? Invoice { get; set; }
        public string InvoiceFor { get; set; }
        public string RetailerName { get; set; }
        public DateTime? DemandDate { get; set; }
        public string HSN_Code { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? CGST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? IGST { get; set; }
        public decimal? TotalTax { get; set; }
    }

    public class B2C_List
    {
        public string Type { get; set; }
        public string Place_Of_Supply { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Cess_Amount { get; set; }
        public string E_Commerce_GSTIN { get; set; }
    }

    public class BillNumber
    {
        public long? nmbr { get; set; }
        public string ZoneName { get; set; }
        public string FirstBillNo_Pro { get; set; }
        public string LastBillNo_Pro { get; set; }
        public string FirstBillNo_Mlk { get; set; }
        public string LastBillNo_Mlk { get; set; }
        public string FirstDate { get; set; }
        public string LastDate { get; set; }
      
     
    }


    public class E_Invoicing
    {
        public string SupplyTypeCode { get; set; }
        public string IgstOnIntra { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentDate { get; set; }

        //==========================Buyer Details==================
        public string BuyerGstin { get; set; }
        public string BuyerLegalName { get; set; }
        public string BuyerTradeName { get; set; }
        public string BuyerPosName { get; set; }
        public string BuyerAdd { get; set; }
        public string BuyerLocation { get; set; }
        public string BuyerPincode { get; set; }
        public string BuyerState { get; set; }
        public long? BuyerPhNo { get; set; }
        public string BuyerEmailId { get; set; }

        //====================Product Details================================
        public long? SerialNo { get; set; }
        public string ProductDescription { get; set; }
        public string HsnCode { get; set; }
        public decimal? Quantity { get; set; }
        public string Unit { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? Discount { get; set; }
        public decimal? PreTaxValue { get; set; }
        public decimal? TaxableValue { get; set; }
        public decimal? GST_Rate { get; set; }
        public decimal? Sgst_Amt { get; set; }
        public decimal? Cgst_Amt { get; set; }
        public decimal? Igst_Amt { get; set; }
        public decimal? Cess_Rate { get; set; }
        public decimal? Cess_Amt_Adval { get; set; }
        public decimal? Cess_Non_Adval_Amt{get;set;}
        public decimal? State_Cess_Rate { get; set; }
        public decimal? State_Cess_Adval_Amt { get; set; }
        public decimal? State_Cess_Non_Adval_Amt { get; set; }
        public decimal? Other_Charges { get; set; }
        public decimal? ItemTotal { get; set; }


        //=========================VALUE DETAILS===============================
        public decimal? Total_Taxable_Value { get; set; }
        public decimal? Sgst_Amt_val { get; set; }
        public decimal? Cgst_Amt_val { get; set; }
        public decimal? Igst_Amt_val { get; set; }
        public decimal? Cess_Amt_val { get; set; }
        public decimal? State_Cess_Amnt_val { get; set; }
        public decimal? Discount_val { get; set; }
        public decimal? Other_chrg_val { get; set; }
        public decimal? Round_Off_val { get; set; }
        public decimal? Total_Invoice_val { get; set; }
    }


}