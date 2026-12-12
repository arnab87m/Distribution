using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models
{
    [MetadataType(typeof(MetaDataPackUnit))]
    public partial class PackUnit_MSTR
    {
    }

    public partial class MetaDataPackUnit
    {

        [Required(ErrorMessage = "Pack Unit Code Is Required")]
        //[RegularExpression("^[A-Za-z ]*$", ErrorMessage = "First Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string Code { get; set; }



        [Required(ErrorMessage = "Pack Unit Description Is Required")]
        // [RegularExpression("^[A-Za-z ]*$", ErrorMessage = "Milk Type Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string Description { get; set; }


    }
}