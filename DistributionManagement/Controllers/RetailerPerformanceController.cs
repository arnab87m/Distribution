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
    public class RetailerPerformanceController : Controller
    {
        public ActionResult RetailerPerformance()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + " " + s.Zone
                }).ToList();
                ViewBag.Zone = zoneCode;

                var Route = db.Route_MSTR.Where(r => r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.RouteCode + " " + s.RouteDescription
                }).ToList();
                ViewBag.route = Route;
                return View();
            }

        }

        public ActionResult RetailerPerformanceDetails(string dateFrom, string dateTo, int zoneId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            List<MilkList> milkList = new List<MilkList>();
            var dateGap = (DateTo - DateFrom.AddDays(-1));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;

                var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                    .Where(r => r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                    .GroupBy(q => new { q.MilkDemand.DateTime, q.MilkDemand.Retailer_MSTR.RetailerCode })
                    .Select(s => new MilkDemandList
                    {
                        dateTime = s.Key.DateTime,
                        RetailerCode = s.Key.RetailerCode,
                        ShiftType = "M",
                        MorningDemand = s.Sum(d => d.MorningDemand),
                        // Date =((DateTime)s.Key.DateTime).ToString(dateFormat,CultureInfo.CreateSpecificCulture(culture))
                    }).OrderBy(o => o.RetailerCode).ToList();

                var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                       .Where(r => r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                       .GroupBy(q => new { q.MilkDemand.DateTime, q.MilkDemand.Retailer_MSTR.RetailerCode })
                       .Select(s => new MilkDemandList
                       {
                           dateTime = s.Key.DateTime,
                           RetailerCode = s.Key.RetailerCode,
                           ShiftType = "E",
                           EveningDemand = s.Sum(d => d.EveningDemand),
                           // Date = ((DateTime)s.Key.DateTime).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture))
                       }).OrderBy(o => o.RetailerCode).ToList();

                var productDemandDetails = db.ProductDemands.Include("Retailer_Mstr")
           .Where(r => r.Retailer_MSTR.ZoneCode == zoneId && r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
           .GroupBy(q => new { q.DateTime, q.Retailer_MSTR.RetailerCode })
           .Select(s => new MilkDemandList
           {
               dateTime = s.Select(g => g.DateTime).FirstOrDefault(),
               RetailerCode = s.Key.RetailerCode,
               TotalDemand = s.Sum(d => d.TotalDemand) + s.Sum(d => d.Vat),
               //Date = ((DateTime)s.Key.DateTime).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture))
           }).OrderBy(o => o.RetailerCode).ToList();



                var demandDetails = mordemandDetails.Concat(evendemandDetails).Concat(productDemandDetails).GroupBy(g => g.RetailerCode).ToList();

                foreach (var item in demandDetails)
                {

                    milkDemandList.Add(new MilkDemandList
                    {
                        RetailerCode = item.Key,
                        Quantity = item.Sum(s => s.MorningDemand) + item.Sum(s => s.EveningDemand),
                        Quantity_Morning = item.Sum(s => s.MorningDemand),
                        Quantity_Evening = item.Sum(s => s.EveningDemand),
                        MorningDemand = item.Where(s => s.ShiftType == "M" && s.MorningDemand != 0).Count(),
                        EveningDemand = item.Where(s => s.ShiftType == "E" && s.EveningDemand != 0).Count(),
                        MilkAverage = Convert.ToDecimal((item.Sum(s => s.MorningDemand) + item.Sum(s => s.EveningDemand)) / (dateGap.Days == 0 ? 1 : dateGap.Days)),
                        MilkAverageMorning = Convert.ToDecimal(item.Sum(s => s.MorningDemand) / (dateGap.Days == 0 ? 1 : dateGap.Days)),
                        MilkAverageEvening = Convert.ToDecimal(item.Sum(s => s.EveningDemand) / (dateGap.Days == 0 ? 1 : dateGap.Days)),
                        TotalDemand = item.Sum(s => s.TotalDemand),
                        ProductAverage = Convert.ToDecimal(item.Sum(s => s.TotalDemand) / (dateGap.Days == 0 ? 1 : dateGap.Days)),
                        ProductLift = item.Where(s => s.TotalDemand != null).Count()
                    });
                }

                model.milkDemandList = milkDemandList;
                model.GrandMilkTotal = milkDemandList.Sum(s => s.Quantity);
                model.GrandMilkEvening = milkDemandList.Sum(s => s.EveningDemand);
                model.GrandMilkMorning = milkDemandList.Sum(s => s.MorningDemand);
                model.GrandProductTotal = milkDemandList.Sum(s => s.TotalDemand);
                model.GrandProductLift = milkDemandList.Sum(s => s.ProductLift);
                model.GrandMilkAvg = Convert.ToDecimal(milkDemandList.Sum(s => s.Quantity) / (dateGap.Days == 0 ? 1 : dateGap.Days));
                model.GrandMilkAvgEvening = Convert.ToDecimal(milkDemandList.Sum(s => s.Quantity_Evening) / (dateGap.Days == 0 ? 1 : dateGap.Days));
                model.GrandMilkAvgMorning = Convert.ToDecimal(milkDemandList.Sum(s => s.Quantity_Morning) / (dateGap.Days == 0 ? 1 : dateGap.Days));
                model.GrandProductAvg = Convert.ToDecimal(milkDemandList.Sum(s => s.TotalDemand) / (dateGap.Days == 0 ? 1 : dateGap.Days));
                //var final = demandDetails.GroupBy(g => new { g.RetailerCode, g.ShiftType }).Select(s => new MilkDemandList
                //{
                //    RetailerCode = s.Key.RetailerCode,
                //    MorningDemand = s.Sum(g => g.MorningDemand),
                //    ShiftType = s.Key.ShiftType
                //}).ToList();
                //model.milkDemandList = final;
                return PartialView(model);

            }
        }

    }
}
