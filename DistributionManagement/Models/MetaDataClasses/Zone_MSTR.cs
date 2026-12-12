using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionManagement.Models;

namespace DistributionManagement.Models
{
    [MetadataType(typeof(MetaDataZone))]
    public partial class Zone_MSTR
    {
    }

    public partial class MetaDataZone
    {

        [Required(ErrorMessage = "Zone Code Is Required")]
        //[RegularExpression("^[A-Za-z ]*$", ErrorMessage = "First Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string ZoneCode { get; set; }


        [Required(ErrorMessage = "Zone Name Is Required")]
        [RegularExpression("^[A-Za-z ]*$", ErrorMessage = "Zone Name is invalid")]
        //[StringLength(250, MinimumLength = 2, ErrorMessage = "2-250 characters allowed")]
        public string Zone { get; set; }

         [RegularExpression("^[A-Za-z ]*$", ErrorMessage = "Area Name is invalid")]
        [Required(ErrorMessage = "Area Of Operation Is Required")]
        public string Area { get; set; }

         public string Address { get; set; }
    }
}