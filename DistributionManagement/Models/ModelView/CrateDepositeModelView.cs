using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class CrateDepositeModelView
    {
        public long? FinalOpeningCrate { get; set; }
        public long? FinalClosingCrate { get; set; }
        public List<CrateDepositeDetails> crateDepositeList { get; set; }
       

    }

    public class CrateDepositeDetails
    {
        public long DepoId { get; set; }
        public long? PartyId { get; set; }
        public long? OpeningCrate { get; set; }
        public long? ClosingCrate { get; set; }
        public long? ReceiveCrate { get; set; }
        public long? DepositeCrate { get; set; }

        public long? opeReceiveCrate { get; set; }
        public long? opeDepositeCrate { get; set; }
        public long? Day { get; set; }
        public string PartyName { get; set; }
        public string DepoName { get; set; }
        public string Date { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public DateTime? DateTime { get; set; }
        public string ReceiptNo { get; set; }
        public string Shift { get; set; }
        public string ZoneName { get; set; }
    }
}