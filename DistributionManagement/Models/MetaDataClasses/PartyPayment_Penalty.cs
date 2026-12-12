using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models
{
     [MetadataType(typeof(MetaDataPartyPayment))]
    public partial class PartyPayment_Penalty
    {
    }

     public partial class MetaDataPartyPayment
     {

         [Required(ErrorMessage = "Please Select A Party")]
         public long PartyId { get; set; }


         [Required(ErrorMessage = "Enter Payment Date")]
         public string Date { get; set; }

          [Required(ErrorMessage = "Please Enter Challan No")]
         public Nullable<long> ChallanNo { get; set; }

          [Required(ErrorMessage = "Please Enter Deposit")]
         public Nullable<decimal> Deposite { get; set; }
         [Required(ErrorMessage = "Please Enter Penalty Amount")]
          public Nullable<decimal> Penalty { get; set; }


     }
}