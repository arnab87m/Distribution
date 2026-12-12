using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MilkDistributionSheetModelView
    {
        public List<MilkDistributionList> milkDistributionList { get; set; }
        public List<BlackListRetailer> blackListRetailerList { get; set; }
    }
    public class MilkDistributionList
    {
        public long RetailerId { get; set; }
        public string RetailerName { get; set; }
        public long RetailerCodeInt { get; set; }
        public string RetailerAddress { get; set; }
        public long MilkTypeId { get; set; }
        public string MilkType { get; set; }
        public decimal? NoOfCrate { get; set; }
        public decimal? Quantity { get; set; }
        public long? ZoneName { get; set; }
        public string Zone { get; set; }
        public long? SerialNo { get; set; }
        public long? RetailerMobNo { get; set; }
        public string RetailerCode { get; set; }
        public decimal? MorningDemand { get; set; }
        public decimal? EveningDemand { get; set; }
        public long? DemandId { get; set; }
        public bool IsBlack { get; set; }
        public DateTime? DateCalc { get; set; }

    }

    public class BlackListRetailer
    {
        public long? RetailerId { get; set; }
        public long? DemandId { get; set; }
        public string RetailerName { get; set; }
        public string RetailerCode { get; set; }
        public decimal? MorningDemand { get; set; }
        public decimal? EveningDemand { get; set; }
        public decimal? NoOfCrate { get; set; }
        public string RetailerAddress { get; set; }

    }
}