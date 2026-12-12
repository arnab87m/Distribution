using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class TripAdjustmentModelView
    {
        public List<MilkTripAdjustment> TripMilkAdjustment { get; set; }

        public List<FinalMilkList> finalMilkList { get; set; }

        public List<TripList> tripList { get; set; }
        public List<ProductTripAdjustment> adjustProduct { get; set; }
        
        public string Date { get; set; }
        public int ShiftId { get; set; }
        public long ProductId { get; set; }
        public string Product { get; set; }
        public long ZoneId { get; set; }
        public string ZoneName { get; set; }
        public long? TripId { get; set; }
        public string TripName { get; set; }
        public DateTime TimeDate { get; set; }

        public Nullable<decimal> GrandSupply { get; set; }
   
    }

    public class MilkTripAdjustment
    {
        public long MilkTypeId { get; set; }
        public long? ZoneId { get; set; }
        public long? TripId { get; set; }
        public string TripName { get; set; }
        public string TripCode { get; set; }
        public string zoneName { get; set; }
        public string zoneCode { get; set; }
        public string ShiftType { get; set; }
        public string MilkType { get; set; }
        public decimal? MorningDemand { get; set; }
        public decimal? EveningDemand { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Crate { get; set; }
        public decimal Amount { get; set; }
        public string Date { get; set; }
        public decimal? DepositeAmount { get; set; }
        public decimal? TotalDemand { get; set; }

        public string RetailerCode { get; set; }
        public long RetailerId { get; set; }

        public string BankName { get; set; }

        public decimal? Trip1 { get; set; }
        public decimal? Trip2 { get; set; }
        public decimal? Trip3 { get; set; }
        public decimal? Trip4 { get; set; }
        public decimal? Trip5 { get; set; }
        public decimal? Trip6 { get; set; }
        public decimal? Trip7 { get; set; }
        public decimal? Trip8 { get; set; }
        public decimal? Trip9 { get; set; }
        public decimal? Trip10 { get; set; }

        public decimal? Trip11 { get; set; }
        public decimal? Trip12 { get; set; }
        public decimal? Trip13 { get; set; }
        public decimal? Trip14 { get; set; }
        public decimal? Trip15 { get; set; }



    }

    public class FinalMilkList
    {
        public long MilkTypeId { get; set; }
        public long? Trip1 { get; set; }
        public long? Trip2 { get; set; }
        public long? Trip3 { get; set; }
        public long? Trip4 { get; set; }
        public long? Trip5 { get; set; }


        public long RetailerId { get; set; }



    }

    public class TripList
    {
        public long TripId { get; set; }



        public String TripDescription{ get; set; }



    }

    public class ProductTripAdjustment
    {
        public long RetailerId { get; set; }
        public string RetailerCode { get; set; }
        public long ZoneId { get; set; }
        public long DemandId { get; set; }
        public string ZoneName { get; set; }
        public string Place { get; set; }
        public Nullable<decimal> TotalDemand { get; set; }
        public Nullable<decimal> TotalSupply { get; set; }
     
    }
}