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
    public class ZoneWiseMilkSalesReportController : Controller
    {
        //
        // GET: /ZoneWiseMilkSalesReport/

        public ActionResult ZoneWiseMilkSales()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Zone
                }).ToList();
                ViewBag.zone = Zone;
                return View();
            }
        }

        public ActionResult ZoneWiseMilkSalesDetails(int zoneId, string dateFrom, string dateTo)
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
               // var salesRate = db.MilkSalesRate_MSTR.Where(r=>r.AreaId==areaId).ToList();
                var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                    .Where(r => r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                    .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date, q.MilkDemand.Retailer_MSTR.RetailerCode, q.MilkDemand.DateTime })
                    .Select(s => new MilkDemandList
                    {
                        dateTime = s.Key.DateTime,
                        RetailerCode = s.Key.RetailerCode,
                        MilkType = s.Key.MilkType,
                        ShiftType = "M",
                        MorningDemand = s.Sum(d => d.MorningDemand),
                       // DemandAmount=s.FirstOrDefault().Rate*s.Sum(d => d.MorningDemand),
                        Date = s.Key.Date
                    }).OrderBy(o => o.RetailerCode).ThenBy(o => o.MilkType).ToList();

                var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                     .Where(r => r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                     .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date, q.MilkDemand.Retailer_MSTR.RetailerCode, q.MilkDemand.DateTime })
                     .Select(s => new MilkDemandList
                     {
                         dateTime = s.Key.DateTime,
                         RetailerCode = s.Key.RetailerCode,
                         MilkType = s.Key.MilkType,
                         ShiftType = "E",
                         MorningDemand = s.Sum(d => d.EveningDemand),
                         Date = s.Key.Date,
                        // DemandAmount = s.FirstOrDefault().Rate * s.Sum(d => d.MorningDemand),
                     }).OrderBy(o => o.RetailerCode).ThenBy(o => o.MilkType).ToList();

                var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.RetailerCode).ThenBy(o => o.dateTime).ToList();
                var final = demandDetails.GroupBy(g => new { g.MilkType, g.RetailerCode, g.ShiftType }).Select(s => new MilkDemandList
                {
                    RetailerCode = s.Key.RetailerCode,
                    MilkType = s.Key.MilkType,
                    MorningDemand = s.Sum(g => g.MorningDemand),
                    ShiftType = s.Key.ShiftType,
                    //DemandAmount=s.Sum(g=>g.DemandAmount)
                }).ToList();
                model.milkDemandList = final;
                return PartialView(model);

            }
        }

        public ActionResult ZoneWiseMilkSales_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            try
            {
                return new ActionAsPdf("ZoneWiseMilkSales_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, zone = zoneId }) { FileName = "ZoneWiseMikSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ZoneWiseMilkSales");
            }
        }

        [HttpGet]
        public ActionResult ZoneWiseMilkSales_PDF(int area, DateTime fromDate, DateTime toDate,int zone)
        {
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            List<MilkList> milkList = new List<MilkList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                    .Where(r =>r.MorningDemand!=0 && r.MilkDemand.Retailer_MSTR.ZoneCode == zone && r.MilkDemand.AreaId == area && r.MilkDemand.DateTime >= fromDate && r.MilkDemand.DateTime <= toDate)
                    .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.DateTime, q.MilkDemand.Retailer_MSTR.RetailerCode })
                    .Select(s => new MilkDemandList
                    {
                        RetailerCode = s.Key.RetailerCode,
                        MilkType = s.Key.MilkType,
                        ShiftType = "M",
                        MorningDemand = s.Sum(d => d.MorningDemand),
                        dateTime = s.Key.DateTime
                    }).OrderBy(o => o.RetailerCode).ThenBy(o => o.MilkType).ToList();

                var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                       .Where(r =>r.EveningDemand!=0 && r.MilkDemand.Retailer_MSTR.ZoneCode == zone && r.MilkDemand.AreaId == area && r.MilkDemand.DateTime >= fromDate && r.MilkDemand.DateTime <= toDate)
                       .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.DateTime, q.MilkDemand.Retailer_MSTR.RetailerCode })
                       .Select(s => new MilkDemandList
                       {
                           RetailerCode = s.Key.RetailerCode,
                           MilkType = s.Key.MilkType,
                           ShiftType = "E",
                           MorningDemand = s.Sum(d => d.EveningDemand),
                           dateTime = s.Key.DateTime
                       }).OrderBy(o => o.RetailerCode).ThenBy(o => o.MilkType).ToList();
                var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.RetailerCode).ThenBy(d => d.dateTime).ToList();
                var final = demandDetails.GroupBy(g => new { g.MilkType, g.RetailerCode, g.ShiftType }).Select(s => new MilkDemandList
                {
                    RetailerCode = s.Key.RetailerCode,
                    MilkType = s.Key.MilkType,
                    MorningDemand = s.Sum(g => g.MorningDemand),
                    ShiftType = s.Key.ShiftType
                }).ToList();
                model.milkDemandList = final;
                return PartialView(model);

            }

        }

    }
}
