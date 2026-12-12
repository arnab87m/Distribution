using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DistributionManagement.Models
{
    public class WebsiteModelView
    {
        public List<NoticeDisplay> NoticeDisplayList { get; set; }
        public List<AreaDisplay> AreaDisplayList { get; set; }
    }

    public class NoticeDisplay
    {
        public string Description { get; set; }
        public string Date { get; set; }
        public bool IsActive { get; set; }
    }

    public class AreaDisplay
    {
        public string Area { get; set; }
        public List<ZoneDisplay> ZoneDisplayList { get; set; }
        public int? TotalRetailer { get; set; }

    }

    public class ZoneDisplay
    {
        public string Zone { get; set; }
        public int? TotalRetailer { get; set; }
    }
}