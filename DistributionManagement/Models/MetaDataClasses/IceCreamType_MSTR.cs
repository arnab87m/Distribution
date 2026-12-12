using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DistributionManagement.Models
{

      [MetadataType(typeof(MetadataIceCreamType_MSTR))]
    public partial class IceCreamType_MSTR
    {
    }

    public partial class MetadataIceCreamType_MSTR
    {

        public long Id { get; set; }
          [Required(ErrorMessage = "Code Is Required")]
        public string Code { get; set; }
          [Required(ErrorMessage = "Ice Cream Type is required")]
        public string Icecream_Type { get; set; }
        public bool IsActive { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public long AreaId { get; set; }
    }
}