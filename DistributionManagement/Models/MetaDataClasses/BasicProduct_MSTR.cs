using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models
{
    [MetadataType(typeof(MetaDataBasicProduct))]
    public partial class BasicProduct_MSTR
    {
    }

    public partial class MetaDataBasicProduct
    {

        [Required(ErrorMessage = "Basic Product Code Is Required")]
        //[RegularExpression("^[A-Za-z ]*$", ErrorMessage = "First Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string Code { get; set; }


        [Required(ErrorMessage = "Product Name Is Required")]
        // [RegularExpression("^[A-Za-z ]*$", ErrorMessage = "Milk Type Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string ProductName { get; set; }


    }
}