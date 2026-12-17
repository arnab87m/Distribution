using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using DistributionManagement.Models;
using Rotativa;

namespace DistributionManagement.Controllers
{
    public class ZoneWiseMilkSalesReportController : Controller
    {
        private const string DateFormat = "dd/MM/yyyy";
        private const string DateCulture = "es-AR";

        public ActionResult ZoneWiseMilkSales()
        {
            using (var db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                ViewBag.zone = db.Zone_MSTR
                    .Where(zone => zone.IsActive == true && zone.AreaId == areaId)
                    .Select(zone => new
                    {
                        Value = zone.Id,
                        Text = zone.ZoneCode + "-" + zone.Zone
                    })
                    .ToList();

                return View();
            }
        }

        public ActionResult ZoneWiseMilkSalesDetails(int zoneId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt64(Session["areaid"]);
            DateTime fromDate = ParseReportDate(dateFrom);
            DateTime toDate = ParseReportDate(dateTo);

            using (var db = new sinhamarketingEntities())
            {
                var model = new DailyMilkDemandReportModelView
                {
                    milkDemandList = GetMilkSales(db, areaId, zoneId, fromDate, toDate, true)
                };

                return PartialView(model);
            }
        }

        public ActionResult ZoneWiseMilkSales_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt64(Session["areaid"]);
            DateTime fromDate = ParseReportDate(dateFrom);
            DateTime toDate = ParseReportDate(dateTo);

            return new ActionAsPdf("ZoneWiseMilkSales_PDF", new
            {
                area = areaId,
                fromDate = fromDate,
                toDate = toDate,
                zone = zoneId
            })
            {
                FileName = "ZoneWiseMilkSales.pdf"
            };
        }

        [HttpGet]
        public ActionResult ZoneWiseMilkSales_PDF(int area, DateTime fromDate, DateTime toDate, int zone)
        {
            if (Session["areaid"] == null)
            {
                return new HttpStatusCodeResult(403);
            }

            long sessionAreaId = Convert.ToInt64(Session["areaid"]);
            if (area != sessionAreaId)
            {
                return new HttpStatusCodeResult(403);
            }

            using (var db = new sinhamarketingEntities())
            {
                ViewBag.FromDate = fromDate.ToString(DateFormat, CultureInfo.CreateSpecificCulture(DateCulture));
                ViewBag.ToDate = toDate.ToString(DateFormat, CultureInfo.CreateSpecificCulture(DateCulture));
                var zoneName = db.Zone_MSTR
                    .Where(zoneMaster => zoneMaster.Id == zone && zoneMaster.AreaId == sessionAreaId)
                    .Select(zoneMaster => zoneMaster.Zone)
                    .FirstOrDefault();
                if (zoneName == null)
                {
                    return HttpNotFound();
                }

                ViewBag.Zone = zoneName;
                ViewBag.Area = db.OperationArea_MSTR
                    .Where(areaMaster => areaMaster.Id == sessionAreaId)
                    .Select(areaMaster => areaMaster.AreaName)
                    .FirstOrDefault();

                var model = new DailyMilkDemandReportModelView
                {
                    milkDemandList = GetMilkSales(db, sessionAreaId, zone, fromDate, toDate, false)
                };

                return PartialView(model);
            }
        }

        private static DateTime ParseReportDate(string date)
        {
            return DateTime.ParseExact(
                date,
                DateFormat,
                CultureInfo.CreateSpecificCulture(DateCulture));
        }

        private static List<MilkDemandList> GetMilkSales(
            sinhamarketingEntities db,
            long areaId,
            int zoneId,
            DateTime fromDate,
            DateTime toDate,
            bool includeEmptyShifts)
        {
            DateTime startDate = fromDate.Date;
            DateTime endDateExclusive = toDate.Date.AddDays(1);

            var totals = db.MilkDemandDetails
                .Where(detail =>
                    detail.MilkDemand.Retailer_MSTR.ZoneCode == zoneId &&
                    detail.MilkDemand.AreaId == areaId &&
                    detail.MilkDemand.DateTime >= startDate &&
                    detail.MilkDemand.DateTime < endDateExclusive)
                .GroupBy(detail => new
                {
                    detail.MilkType_MSTR.MilkType,
                    detail.MilkDemand.Retailer_MSTR.RetailerCode
                })
                .Select(group => new
                {
                    group.Key.MilkType,
                    group.Key.RetailerCode,
                    MorningDemand = group.Sum(detail => detail.MorningDemand),
                    EveningDemand = group.Sum(detail => detail.EveningDemand)
                })
                .ToList();

            var results = new List<MilkDemandList>();
            foreach (var total in totals)
            {
                if (includeEmptyShifts ||
                    (total.MorningDemand.HasValue && total.MorningDemand.Value != 0))
                {
                    results.Add(CreateMilkDemand(total.RetailerCode, total.MilkType, "M", total.MorningDemand));
                }

                if (includeEmptyShifts ||
                    (total.EveningDemand.HasValue && total.EveningDemand.Value != 0))
                {
                    results.Add(CreateMilkDemand(total.RetailerCode, total.MilkType, "E", total.EveningDemand));
                }
            }

            return results
                .OrderBy(item => item.RetailerCode)
                .ThenBy(item => item.ShiftType)
                .ThenBy(item => item.MilkType)
                .ToList();
        }

        private static MilkDemandList CreateMilkDemand(
            string retailerCode,
            string milkType,
            string shiftType,
            decimal? demand)
        {
            return new MilkDemandList
            {
                RetailerCode = retailerCode,
                MilkType = milkType,
                ShiftType = shiftType,
                MorningDemand = demand
            };
        }
    }
}
