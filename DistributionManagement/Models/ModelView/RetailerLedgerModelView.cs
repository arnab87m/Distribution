using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class RetailerLedgerModelView
    {
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public decimal? OpeningBalanceFinal { get; set; }
        public decimal? ClosingBalanceFinal { get; set; }
        public List<RetailerLedgerList> retailerLedgerList { get; set; }
        public List<OpBalFinal> opBalFinal { get; set; }
        public List<MilkDemandList> milkDemandList { get; set; }
    }
    public class RetailerLedgerList
    {
        public long Id { get; set; }
        public long RetailerId { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string RetailerAddress { get; set; }
        public decimal? CalculateBalance { get; set; }
        public decimal? OpeningBalance { get; set; }
        public decimal? ClosingBalance { get; set; }
        public decimal? ProductAmount { get; set; }
        public decimal? IceCreamAmount { get; set; }
        public decimal? MilkAmount { get; set; }
        public decimal? DepositeAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }
        public decimal? MilkMorningDemand { get; set; }
        public decimal? MilkeveningDemand { get; set; }
        public decimal? ProductDemand { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string BodyMessage { get; set; }
        public string MobileNumber { get; set; }
    }

    public class OpBalFinal
    {
        public decimal? balanceFinal { get; set; }
    }
}