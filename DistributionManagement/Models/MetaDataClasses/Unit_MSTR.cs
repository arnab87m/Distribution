using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models
{
     [MetadataType(typeof(MetaDataUnit))]
    public partial class Unit_MSTR
    {
    }

     public partial class MetaDataUnit
     {

         [Required(ErrorMessage = "Unit Code Is Required")]
         //[RegularExpression("^[A-Za-z ]*$", ErrorMessage = "First Name is invalid")]
         //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
         public string Code { get; set; }


         [Required(ErrorMessage = "Unit Description Is Required")]
         // [RegularExpression("^[A-Za-z ]*$", ErrorMessage = "Milk Type Name is invalid")]
         //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
         public string Description { get; set; }


     }
}