using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class Reset_AllInvoiceController : Controller
    {

        public ActionResult Blank()
        {
            return View();
        }


        public ActionResult ResetMilk()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var dateFrom = "01/04/2019";
                var dtTo = "31/03/2020";
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                //var dateTo = DateTime.Now.AddDays(10);
                var dateTo = DateTime.ParseExact(dtTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var totalDemand = db.MilkDemands.Where(r => r.DateTime >= DateFrom && r.DateTime <= dateTo && r.AreaId == areaId).OrderBy(o=>o.DateTime).ToList();
                var invoiceNo = 1;
                foreach (var item in totalDemand)
                {
                    item.InvoiceNo = invoiceNo;
                    invoiceNo++;
                 
                }
                db.SaveChanges();
                return RedirectToAction("DashBoard", "Home", new { id = areaId });
            }
        }

        public ActionResult ResetProduct()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var dateFrom = "01/04/2018";
                var dtTo = "31/03/2020";
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
               // var dateTo = DateTime.Now.AddDays(10);
                var dateTo = DateTime.ParseExact(dtTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var totalDemand = db.ProductDemands.Where(r => r.DateTime >= DateFrom && r.DateTime <= dateTo && r.AreaId == areaId).OrderBy(o=>o.DateTime).ToList();
                var invoiceNo = 1;
                foreach (var item in totalDemand)
                {
                    item.InvoiceNo = invoiceNo;
                    invoiceNo++;
                  
                }
                db.SaveChanges();
                return RedirectToAction("DashBoard", "Home", new { id = areaId });
            }
        }

    }
}
