using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models.MetaDataClasses
{
     [MetadataType(typeof(MetaDataRetailerDiscount))]
    public partial class RetailerDiscount
    {
    }

     public partial class MetaDataRetailerDiscount
     {

         [Required(ErrorMessage = "Please Select A Retailer")]
         public long RetailerId { get; set; }


         [Required(ErrorMessage = "Enter Payment Date")]
         public string Date { get; set; }

         [Required(ErrorMessage = "Please Enter Challan No")]
         public Nullable<long> ChallanNo { get; set; }

         [Required(ErrorMessage = "Please Enter Discount Amount")]
         public Nullable<decimal> DiscountAmount { get; set; }



     }
}