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
    public class RetailerMilkSalesReportController : Controller
    {
        //
        // GET: /RetailerMilkSalesReport/

        public ActionResult MilkSalesReport()
        {
            return View();
        }

        public ActionResult RetailerMilkSalesDetails(int retailerId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            List<MilkList> milkList = new List<MilkList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                    .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                    .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                    .Select(s => new MilkDemandList
                    {
                        dateTime=s.Select(g=>g.MilkDemand.DateTime).FirstOrDefault(),
                        MilkType = s.Key.MilkType,
                        ShiftType = "M",
                        MorningDemand = s.Sum(d => d.MorningDemand),
                        // EveningDemand = s.Sum(d => d.EveningDemand),
                        Date = s.Key.Date
                    }).OrderBy(o => o.dateTime).ToList();

                var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                       .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                       .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                       .Select(s => new MilkDemandList
                       {
                           dateTime=s.Select(g=>g.MilkDemand.DateTime).FirstOrDefault(),
                           MilkType = s.Key.MilkType,
                           ShiftType = "E",
                           MorningDemand = s.Sum(d => d.EveningDemand),
                           // EveningDemand = s.Sum(d => d.EveningDemand),
                           Date = s.Key.Date
                       }).OrderBy(o => o.dateTime).ToList();
                var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.dateTime).ToList();
                model.milkDemandList = demandDetails;
                return PartialView(model);

            }
        }

        public ActionResult RetailerMilkSales_PDFLink(int retailerId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerMilkSales_PDF", new { retailerId = retailerId, dateFrom = dateFrom, dateTo = dateTo, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("MilkSalesReport");
            }
        }

        [HttpGet]
        public ActionResult RetailerMilkSales_PDF(int retailerId, string dateFrom, string dateTo, int finYear, int area)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            ViewBag.dateFrom = dateFrom;
            ViewBag.dateTo = dateTo;

            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            List<MilkList> milkList = new List<MilkList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.RetailerCode = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerCode).FirstOrDefault();
                ViewBag.RetailerName = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerName).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                    .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == area && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                    .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                    .Select(s => new MilkDemandList
                    {
                        dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                        MilkType = s.Key.MilkType,
                        ShiftType = "M",
                        MorningDemand = s.Sum(d => d.MorningDemand),
                        // EveningDemand = s.Sum(d => d.EveningDemand),
                        Date = s.Key.Date
                    }).OrderBy(o => o.dateTime).ToList();

                var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                       .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == area && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                       .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                       .Select(s => new MilkDemandList
                       {
                           dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                           MilkType = s.Key.MilkType,
                           ShiftType = "E",
                           MorningDemand = s.Sum(d => d.EveningDemand),
                           // EveningDemand = s.Sum(d => d.EveningDemand),
                           Date = s.Key.Date
                       }).OrderBy(o => o.dateTime).ToList();
                var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.Date).ToList();
                model.milkDemandList = demandDetails;
                return PartialView(model);

            }

        }

    }
}
