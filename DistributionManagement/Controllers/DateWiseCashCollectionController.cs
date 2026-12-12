using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Globalization;
using System.Transactions;
using Rotativa;

namespace DistributionManagement.Controllers
{
    public class DateWiseCashCollectionController : Controller
    {
        //
        // GET: /DateWiseCashCollection/

        public ActionResult CashCollection()
        {
            return View();
        }

        public ActionResult CashCollectionDetails(string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var milkDeposite = db.MilkDemands
                    .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                    .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date,q.DateTime })
                    .Select(s => new MilkDemandList
                    {
                        zoneName = s.Key.Zone,
                        DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                        Date = s.Key.Date,
                        dateTime = s.Key.DateTime,
                    }).OrderBy(o => o.dateTime).ToList();

                var productDeposite = db.ProductDemands
                       .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                       .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                       .Select(s => new MilkDemandList
                       {
                           zoneName = s.Key.Zone,
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                           Date = s.Key.Date,
                           dateTime = s.Key.DateTime,
                       }).OrderBy(o => o.dateTime).ToList();
                var depositeDetails = milkDeposite.Concat(productDeposite).OrderBy(o=>o.Date).ToList();


                var final = depositeDetails.GroupBy(g => new { g.Date, g.zoneName, g.dateTime }).Select(s => new MilkDemandList
                {
                    Date = s.Key.Date,
                    DepositeAmount = s.Sum(g => g.DepositeAmount),
                    zoneName = s.Key.zoneName,
                    dateTime = s.Key.dateTime,
                }).OrderBy(o => o.dateTime).ToList();
                model.milkDemandList = final;
                return PartialView(model);

            }
        }

        public ActionResult CashCollection_PDFLink(string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("CashCollection_PDF", new { dateFrom = dateFrom, dateTo = dateTo, finYear = fYear, area = areaId }) { FileName = "CashCollection.pdf" };
            }
            catch
            {
                return RedirectToAction("CashCollection");
            }
        }

        [HttpGet]
        public ActionResult CashCollection_PDF(string dateFrom, string dateTo, int finYear, int area)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            ViewBag.dateFrom = dateFrom;
            ViewBag.dateTo = dateTo;

            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var milkDeposite = db.MilkDemands
                            .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                            .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                            .Select(s => new MilkDemandList
                            {
                                zoneName = s.Key.Zone,
                                DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                                Date = s.Key.Date,
                                dateTime = s.Key.DateTime,
                            }).OrderBy(o => o.dateTime).ToList();

                var productDeposite = db.ProductDemands
                       .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                       .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                       .Select(s => new MilkDemandList
                       {
                           zoneName = s.Key.Zone,
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                           Date = s.Key.Date,
                           dateTime = s.Key.DateTime,
                       }).OrderBy(o => o.dateTime).ToList();
                var depositeDetails = milkDeposite.Concat(productDeposite).OrderBy(o => o.Date).ToList();


                var final = depositeDetails.GroupBy(g => new { g.Date, g.zoneName, g.dateTime }).Select(s => new MilkDemandList
                {
                    Date = s.Key.Date,
                    DepositeAmount = s.Sum(g => g.DepositeAmount),
                    zoneName = s.Key.zoneName,
                    dateTime = s.Key.dateTime,
                }).OrderBy(o => o.dateTime).ToList();
                model.milkDemandList = final;
                return PartialView(model);

            }

        }

    }
}
