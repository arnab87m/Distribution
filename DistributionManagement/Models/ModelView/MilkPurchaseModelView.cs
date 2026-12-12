using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MilkPurchaseModelView
    {
        public long Id { get; set; }
        public long PartyId { get; set; }
        public long DepoId { get; set; }
        public long ZoneId { get; set; }
        public string Zone { get; set; }
        public string DepoName { get; set; }
        public string PartyName { get; set; }
        public Nullable<long> ShiftId { get; set; }
        public string Shift { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<long> NoOfCrate { get; set; }
        public Nullable<decimal> TotalPurchaseAmount { get; set; }
        public string Date { get; set; }
        public List<PurchaseMilkType> PurchaseMilkList { get; set; }
        public decimal? OpeningBalance { get; set; }
        public decimal? TotalAmount { get; set; }

        public long? TotalCrate { get; set; }
    }

    public class PurchaseMilkType
    {
        public long? purchaseId { get; set; }
        public decimal? storeCrate { get; set; }
        public long? MilkTypeId { get; set; }
        public string MilkType { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Demand { get; set; }
        public long? MorningCrate { get; set; }
        public long? EveningCrate{ get; set; }
        public decimal? Amount { get; set; }

    }
}