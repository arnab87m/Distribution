using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class DailyMilkDemandReportModelView
    {
        public List<MilkList> milkList { get; set; }
        public List<ShiftList> shiftList { get; set; }
        public List<MilkDemandList> milkDemandList { get; set; }
        public List<NoDemandList> noMilkDemandList { get; set; }
        public string MrNo { get; set; }
        public long? InvoiceNo { get; set; }
        public string MilkDemandDate { get; set; }
        public decimal? TotalMildAmount { get; set; }

        public decimal? GrandMilkTotal { get; set; }
        public decimal GrandMilkAvg { get; set; }
        public decimal GrandMilkAvgMorning { get; set; }
        public decimal GrandMilkAvgEvening { get; set; }
        public decimal? GrandMilkMorning { get; set; }
        public decimal? GrandMilkEvening { get; set; }
        public decimal? GrandProductTotal { get; set; }
        public decimal GrandProductAvg { get; set; }
        public decimal? GrandProductLift { get; set; }
    }

    public class MilkDemandList
    {
        public long? InvoiceNo { get; set; }
        public string Hsn_Code { get; set; }
        public long MilkTypeId { get; set; }
        public long? ZoneId { get; set; }
        public long? RouteId { get; set; }
        public string RouteName { get; set; }
        public long? TripId { get; set; }
        public string TripName { get; set; }
        public string zoneName { get; set; }
        public string zoneArea { get; set; }
        public string zoneCode { get; set; }
        public string ShiftType { get; set; }
        public string MilkType { get; set; }
        public string MilkCode { get; set; }
        public decimal? MorningDemand { get; set; }
        public decimal? EveningDemand { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Quantity_Morning { get; set; }
        public decimal? Quantity_Evening { get; set; }
        public decimal? Crate { get; set; }
        public decimal? DemandAmount { get; set; }
        public string Date { get; set; }
        public decimal? DepositeAmount { get; set; }
        public decimal? DepositeAmountCash { get; set; }
        public decimal? DepositeAmountBank { get; set; }
        public string DepositeThrough { get; set; }
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string Address { get; set; }
        public long RetailerId { get; set; }
        public DateTime? dateTime { get; set; }
        public long? BankId { get; set; }
        public string BankName { get; set; }
        public string dateFrom { get; set; }
        public string dateTo { get; set; }
        public decimal? UnitPrice { get; set; }
        public string ChallanNo { get; set; }
        public string Unit { get; set; }
        public decimal MilkAverage { get; set; }
        public decimal MilkAverageMorning { get; set; }
        public decimal MilkAverageEvening { get; set; }
        public decimal ProductAverage { get; set; }
        public decimal? TotalDemand { get; set; }
        public decimal? ProductLift { get; set; }

    }

    public class ShiftList
    {
        public long ShiftId { get; set; }
        public string ShiftName { get; set; }
    }

    public class MilkList
    {
        public long MilkNameId { get; set; }
        public string MilkName { get; set; }
    }

    public class NoDemandList
    {
        public string RetailerCode { get; set; }
        public string RetailerName { get; set; }
        public string RetailerAddress { get; set; }
    }
}