using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class PartyLedgerModelView
    {
        public decimal? OpeningBalanceFinal { get; set; }
        public List<PartyLedgerList> partyLedgerList { get; set; }
    }
    public class PartyLedgerList
    {
        public decimal? CalculateBalance { get; set; }
        public decimal? OpeningBalance { get; set; }
        public decimal? ClosingBalance { get; set; }
        public decimal? ProductAmount { get; set; }
        public decimal? IceCreamAmount { get; set; }
        public decimal? MilkAmount { get; set; }
        public decimal? DepositeAmount { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public string Date { get; set; }
        public DateTime? DateTime { get; set; }

    }
}