using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models
{
    [MetadataType(typeof(MetaDataMilkType))]
    public partial class MilkType_MSTR
    {
    }

    public partial class MetaDataMilkType
    {

        [Required(ErrorMessage = "Milk Code Is Required")]
        //[RegularExpression("^[A-Za-z ]*$", ErrorMessage = "First Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string MilkCode { get; set; }


        [Required(ErrorMessage = "Milk Type Is Required")]
        // [RegularExpression("^[A-Za-z ]*$", ErrorMessage = "Milk Type Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string MilkType { get; set; }

        [Required(ErrorMessage = "HSN Code Is Required")]
        public string Hsn_Code { get; set; }


    }
}





