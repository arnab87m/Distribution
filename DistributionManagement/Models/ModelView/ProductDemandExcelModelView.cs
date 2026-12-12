using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class ProductDemandExcelModelView
    {
        public string RetailerCode { get; set; }
        public string Trip { get; set; }
        public string BankName { get; set; }
        public string ProductName { get; set; }

        public string MrNo { get; set; }
        public Nullable<decimal> Deposite { get; set; }

        public string Date { get; set; }
        public Nullable<long> Demand { get; set; }
  
    }
}