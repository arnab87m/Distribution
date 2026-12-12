using DistributionManagement.Models;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;




namespace DistributionManagement.Controllers
{
    public class DistributionSheetController : Controller
    {
        //
        // GET: /DistributionSheet/

        #region MILK DISTRIBUTION LIST
        public ActionResult MilkDistributionSheet(string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + " " + s.Zone
                }).ToList();
                ViewBag.Zone = zoneCode;

                var route = db.Route_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.RouteCode + " " + s.RouteDescription
                }).ToList();
                ViewBag.Route = route;

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.TripDescription
                }).ToList();
                ViewBag.Trip = trip;

                List<SelectListItem> li = new List<SelectListItem>();
                li.Add(new SelectListItem { Text = "Morning", Value = "1" });
                li.Add(new SelectListItem { Text = "Evening", Value = "2" });
                ViewBag.shift = li;

                return View();
            }
        }

        public ActionResult MilkDistributionList(string date, int? zoneId, int? routeId, int shiftId, int TripId)
        {
            var scope = TransactionUtils.CreateTransactionScope();
            using (scope)
            {
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    ViewBag.date = date;
                    // ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                    ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteCode).FirstOrDefault();
                    ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == TripId).Select(s => s.TripDescription).FirstOrDefault();
                    var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    long areaId = Convert.ToInt32(Session["areaid"]);
                    ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                    MilkDistributionSheetModelView model = new MilkDistributionSheetModelView();
                    List<MilkDistributionList> milkDistributionList = new List<MilkDistributionList>();
                    var crate = db.MilkSalesRate_MSTR.Where(r => r.ZoneCode == zoneId && r.AreaId == areaId);
                    var allcrate = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId);
                    Stopwatch st1 = new Stopwatch();
                    st1.Start();

                    if (zoneId == null && routeId != null)
                    {
                        if (shiftId == 1)
                        {
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).OrderBy(o => o.MilkType_MSTR.Id).ToList();
                            ViewBag.shift = "Morning";

                            ViewBag.ZoneName = "All Zone";

                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    ZoneName = s.Key.ZoneCode,
                                    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                                    RetailerId = s.Key.Id,
                                    MilkType = s.Key.MilkType,
                                    Quantity = s.Sum(d => d.MorningDemand),
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                                    MorningDemand = s.Sum(o => o.MorningDemand),
                                    DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
                                    IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
                                    // NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
                                }).ToList();

                            //milkDistributionList = demandDetails.Select(s => new MilkDistributionList
                            //{
                            //    ZoneName = s.ZoneName,
                            //    MilkTypeId = s.MilkTypeId,
                            //    RetailerId = s.RetailerId,
                            //    MilkType = s.MilkType,
                            //    Quantity = s.Quantity,
                            //    RetailerName = s.RetailerName,
                            //    RetailerAddress = s.RetailerAddress,
                            //    RetailerCode = s.RetailerCode,
                            //    NoOfCrate = Math.Ceiling((decimal)(s.MorningDemand / (allcrate.Where(d => d.ZoneCode == s.ZoneName && d.MilkCode == s.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) == (decimal)(s.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.ZoneName && d.MilkCode == s.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()) ? (((decimal)(s.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.ZoneName && d.MilkCode == s.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)((s.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.ZoneName && d.MilkCode == s.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault())) + 1),
                            //   RetailerCodeInt = Convert.ToInt64(s.RetailerCode),
                            //    SerialNo = s.SerialNo,
                            //}).ToList();


                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.MorningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) == (decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()) ? (((decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)((dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }
                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            List<MilkDistributionList> zone = retlist.GroupBy(d => new { d.ZoneName }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName }).ToList();
                            var getzonemname = (from z in zone
                                                from za in db.Zone_MSTR
                                                where z.ZoneName == za.Id
                                                select new MilkDistributionList { ZoneName = z.ZoneName, Zone = za.Zone }).ToList();
                            ViewBag.Zone = getzonemname;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();
                            var t1 = st1.ElapsedMilliseconds;
                            return PartialView("MilkDistributionListZoneWise", model);

                        }

                        else if (shiftId == 2)
                        {
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).ToList();
                            ViewBag.ZoneName = "All Zone";
                            ViewBag.shift = "Evening";
                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                                    ZoneName = s.Key.ZoneCode,
                                    RetailerId = s.Key.Id,
                                    MilkType = s.Key.MilkType,
                                    Quantity = s.Sum(d => d.EveningDemand),
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                                    EveningDemand = s.Sum(o => o.EveningDemand),
                                    DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
                                    IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
                                    //    NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) + 1,
                                }).ToList();
                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.EveningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) == (decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()) ? (((decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)((dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }
                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            List<MilkDistributionList> zone = retlist.GroupBy(d => new { d.ZoneName }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName }).ToList();
                            var getzonemname = (from z in zone
                                                from za in db.Zone_MSTR
                                                where z.ZoneName == za.Id
                                                select new MilkDistributionList { ZoneName = z.ZoneName, Zone = za.Zone }).ToList();
                            ViewBag.Zone = getzonemname;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();
                            return PartialView("MilkDistributionListZoneWise", model);

                        }
                    }
                    else if (routeId == null && zoneId != null)
                    {
                        if (shiftId == 1)
                        {
                            ViewBag.shift = "Morning";
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId).OrderBy(o => o.MilkType_MSTR.Id).ToList();

                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {

                                    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                                    RetailerId = s.Key.Id,
                                    MilkType = s.Key.MilkType,
                                    Quantity = s.Sum(d => d.MorningDemand),
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                                    //  NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / crate)) == ((decimal)s.Sum(d => d.MorningDemand) / crate) ? (s.Sum(d => d.MorningDemand) / crate) : (s.Sum(d => d.MorningDemand) / crate) + 1,
                                    MorningDemand = s.Sum(o => o.MorningDemand),
                                    DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
                                    IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
                                    // NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.MorningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) == (decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()) ? (((decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)((dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }

                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();

                        }

                        else if (shiftId == 2)
                        {
                            ViewBag.shift = "Evening";
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                            //var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            //    .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId)
                            //    .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                            //    .Select(s => new MilkDistributionList
                            //    {
                            //        MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                            //        RetailerId = s.Key.Id,
                            //        MilkType = s.Key.MilkType,
                            //        Quantity = s.Sum(d => d.EveningDemand),
                            //        RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                            //        RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                            //        RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                            //        SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                            //        NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) == ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) + 1,
                            //    }).ToList();
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
           .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId).OrderBy(o => o.MilkType_MSTR.Id).ToList();
                            var demandDetails = details
           .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
           .Select(s => new MilkDistributionList
           {

               MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
               RetailerId = s.Key.Id,
               MilkType = s.Key.MilkType,
               Quantity = s.Sum(d => d.EveningDemand),
               RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
               RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
               RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
               SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
               //  NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / crate)) == ((decimal)s.Sum(d => d.MorningDemand) / crate) ? (s.Sum(d => d.MorningDemand) / crate) : (s.Sum(d => d.MorningDemand) / crate) + 1,
               EveningDemand = s.Sum(o => o.EveningDemand),
               DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
               IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
               //NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) + 1,
           }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.EveningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) == (decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == nd.ZoneName && d.MilkCode == nd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()) ? (((decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == nd.ZoneName && d.MilkCode == nd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)((dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == nd.ZoneName && d.MilkCode == nd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }

                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();

                        }
                    }
                    else if (zoneId == null && routeId == null)
                    {
                        if (shiftId == 1)
                        {
                            ViewBag.shift = "Morning";
                            ViewBag.ZoneName = "All Zone";
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId).OrderBy(o => o.MilkType_MSTR.Id).ToList();

                            var demandDetails = details
                                 .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    ZoneName = s.Key.ZoneCode,
                                    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                                    RetailerId = s.Key.Id,
                                    MilkType = s.Key.MilkType,
                                    Quantity = s.Sum(d => d.MorningDemand),
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                                    MorningDemand = s.Sum(o => o.MorningDemand),
                                    DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
                                    IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
                                    //    NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.MorningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) == (decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()) ? (((decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)((dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }

                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            List<MilkDistributionList> zone = retlist.GroupBy(d => new { d.ZoneName }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName }).ToList();
                            var getzonemname = (from z in zone
                                                from za in db.Zone_MSTR
                                                where z.ZoneName == za.Id
                                                select new MilkDistributionList { ZoneName = z.ZoneName, Zone = za.Zone }).ToList();
                            ViewBag.Zone = getzonemname;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();
                            return PartialView("MilkDistributionListZoneWise", model);

                        }

                        else if (shiftId == 2)
                        {
                            ViewBag.shift = "Evening";
                            ViewBag.ZoneName = "All Zone";
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId).ToList();
                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                                    ZoneName = s.Key.ZoneCode,
                                    RetailerId = s.Key.Id,
                                    MilkType = s.Key.MilkType,
                                    Quantity = s.Sum(d => d.EveningDemand),
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                                    EveningDemand = s.Sum(o => o.EveningDemand),
                                    DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
                                    IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
                                    // NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.EveningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) + 1,
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.EveningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) == (decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()) ? (((decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)((dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }

                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            List<MilkDistributionList> zone = retlist.GroupBy(d => new { d.ZoneName }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName }).ToList();
                            var getzonemname = (from z in zone
                                                from za in db.Zone_MSTR
                                                where z.ZoneName == za.Id
                                                select new MilkDistributionList { ZoneName = z.ZoneName, Zone = za.Zone }).ToList();
                            ViewBag.Zone = getzonemname;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();
                            return PartialView("MilkDistributionListZoneWise", model);

                        }
                    }

                    //=========================================================================================
                    else
                    {
                        //var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).ToList();
                        var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
        .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Trip == TripId && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).OrderBy(o => o.MilkType_MSTR.Id).ToList();
                        if (shiftId == 1)
                        {
                            ViewBag.shift = "Morning";
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();

                            var demandDetails = details
         .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
        .Select(s => new MilkDistributionList
        {
            ZoneName = s.Key.ZoneCode,
            MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
            RetailerId = s.Key.Id,
            MilkType = s.Key.MilkType,
            Quantity = s.Sum(d => d.MorningDemand),
            //RetailerName=retailer.Where(r=>r.Id==s.FirstOrDefault().MilkDemand.RetailerId).Select(q=>q.RetailerName).FirstOrDefault(),
            //RetailerAddress = retailer.Where(r => r.Id == s.FirstOrDefault().MilkDemand.RetailerId).Select(q => q.Address).FirstOrDefault(),
            //   RetailerCode = retailer.Where(r => r.Id == s.FirstOrDefault().MilkDemand.RetailerId).Select(q => q.RetailerCode).FirstOrDefault(),
            //SerialNo = retailer.Where(r => r.Id == s.FirstOrDefault().MilkDemand.RetailerId).Select(q => q.SerialNo).FirstOrDefault(),

            RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
            RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
            RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
            SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
            MorningDemand = s.Sum(o => o.MorningDemand),
            DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
            IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
            // NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
        }).ToList();
                            //var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            //    .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId)
                            //    .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                            //    .Select(s => new MilkDistributionList
                            //{
                            //    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                            //    RetailerId = s.Key.Id,
                            //    MilkType = s.Key.MilkType,
                            //    Quantity = s.Sum(d => d.MorningDemand),
                            //    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                            //    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                            //    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                            //    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                            //    //NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) == ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
                            //    NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) == ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,


                            //}).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.MorningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) == (decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()) ? (((decimal)(dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)((dd.MorningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.MorningCrate).FirstOrDefault())) + 1);
                                nd.SerialNo = dd.SerialNo;
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }

                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();

                        }

                        else if (shiftId == 2)
                        {
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                            ViewBag.shift = "Evening";
                            var details1 = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).ToList();
                            var demandDetails = details1
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    ZoneName = s.Key.ZoneCode,
                                    MilkTypeId = s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault(),
                                    RetailerId = s.Key.Id,
                                    MilkType = s.Key.MilkType,
                                    Quantity = s.Sum(d => d.EveningDemand),
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                    RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                    SerialNo = s.Select(o => o.MilkDemand.Retailer_MSTR.SerialNo).FirstOrDefault(),
                                    //NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) == ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.EveningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.EveningCrate).FirstOrDefault()))) + 1,
                                    // NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) == ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (crate.Where(d => d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
                                    // NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))),// == ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) ? ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) : ((decimal)(s.Sum(d => d.MorningDemand) / (allcrate.Where(d => d.ZoneCode == s.Key.ZoneCode && d.MilkCode == s.Select(o => o.MilkType_MSTR.Id).FirstOrDefault()).Select(d => d.MorningCrate).FirstOrDefault()))) + 1,
                                    EveningDemand = s.Sum(o => o.EveningDemand),
                                    DemandId = s.Select(o => o.MilkDemandId).FirstOrDefault(),
                                    IsBlack = s.Select(o => o.MilkDemand.Retailer_MSTR.BlackListed).FirstOrDefault()
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.ZoneName = dd.ZoneName;
                                nd.MilkTypeId = dd.MilkTypeId;
                                nd.RetailerId = dd.RetailerId;
                                nd.MilkType = dd.MilkType;
                                nd.Quantity = dd.Quantity;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerAddress = dd.RetailerAddress;
                                nd.RetailerCode = dd.RetailerCode;
                                nd.NoOfCrate = Math.Ceiling((decimal)(dd.EveningDemand / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) == (decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()) ? (((decimal)(dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault()))) : ((decimal)((dd.EveningDemand) / (allcrate.Where(d => d.ZoneCode == dd.ZoneName && d.MilkCode == dd.MilkTypeId).Select(d => d.EveningCrate).FirstOrDefault())) + 1);
                                nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                                nd.SerialNo = dd.SerialNo;
                                nd.IsBlack = dd.IsBlack;
                                nd.DemandId = dd.DemandId;
                                milkDistributionList.Add(nd);
                            }

                            var retlist = milkDistributionList.Select(d => new MilkDistributionList { ZoneName = d.ZoneName, RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(r => r.SerialNo).ToList();

                            List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.ZoneName, d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { ZoneName = d.Key.ZoneName, RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(r => r.SerialNo).ToList();
                            ViewBag.ZRT = zrt;
                            model.milkDistributionList = milkDistributionList.OrderBy(o => o.SerialNo).ToList();

                        }
                    }
                    scope.Complete();
                    return PartialView(model);

                }
            }

        }

        public ActionResult MilkDistribution_PDFLink(string date, int zoneId, int routeId, int shiftId, int TripId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("MilkDistribution_PDF", new { zone = zoneId, fromDate = DateFrom, route = routeId, shift = shiftId, trip = TripId, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("MilkDistributionSheet");
            }
        }

        [HttpGet]
        public ActionResult MilkDistribution_PDF(int zone, DateTime fromDate, int route, int shift, int trip, int finYear, int area)
        {
            var scope = TransactionUtils.CreateTransactionScope();
            using (scope)
            {
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    ViewBag.date = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                    ViewBag.route = db.Route_MSTR.Where(r => r.Id == route).Select(s => s.RouteDescription).FirstOrDefault();
                    ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == trip).Select(s => s.TripDescription).FirstOrDefault();
                    MilkDistributionSheetModelView model = new MilkDistributionSheetModelView();
                    List<MilkDistributionList> milkDistributionList = new List<MilkDistributionList>();
                    var crate = db.MilkSalesRate_MSTR.Where(r => r.ZoneCode == zone && r.AreaId == area).Select(s => s.MorningCrate).FirstOrDefault();
                    if (shift == 1)
                    {
                        ViewBag.shift = "Morning";
                        var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            .Where(r => r.MilkDemand.AreaId == area && r.MorningDemand != 0 && r.MilkDemand.DateTime == fromDate && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zone && r.TripId == trip && r.MilkDemand.Retailer_MSTR.MorningRoute == route)
                            .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                            .Select(s => new MilkDistributionList
                            {
                                RetailerId = s.Key.Id,
                                MilkType = s.Key.MilkType,
                                Quantity = s.Sum(d => d.MorningDemand),
                                RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                //  RetailerCode =Convert.ToInt32()s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / crate)) == ((decimal)s.Sum(d => d.MorningDemand) / crate) ? (s.Sum(d => d.MorningDemand) / crate) : (s.Sum(d => d.MorningDemand) / crate) + 1,
                            }).ToList();

                        var retlist = demandDetails.Select(d => new MilkDistributionList { RetailerId = d.RetailerId }).ToList();

                        List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId }).ToList();

                        ViewBag.ZRT = zrt;
                        model.milkDistributionList = demandDetails.OrderBy(o => o.RetailerCode).ToList();

                    }

                    else if (shift == 2)
                    {
                        ViewBag.shift = "Evening";
                        var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            .Where(r => r.MilkDemand.AreaId == area && r.EveningDemand != 0 && r.MilkDemand.DateTime == fromDate && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zone && r.TripId == trip && r.MilkDemand.Retailer_MSTR.MorningRoute == route)
                            .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                            .Select(s => new MilkDistributionList
                            {
                                RetailerId = s.Key.Id,
                                MilkType = s.Key.MilkType,
                                Quantity = s.Sum(d => d.EveningDemand),
                                RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                RetailerAddress = s.Select(o => o.MilkDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                RetailerCode = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                NoOfCrate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / crate)) == ((decimal)s.Sum(d => d.EveningDemand) / crate) ? (s.Sum(d => d.EveningDemand) / crate) : (s.Sum(d => d.EveningDemand) / crate) + 1,
                            }).ToList();

                        var retlist = demandDetails.Select(d => new MilkDistributionList { RetailerId = d.RetailerId }).ToList();

                        List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId }).ToList();

                        ViewBag.ZRT = zrt;
                        model.milkDistributionList = demandDetails.OrderBy(o => o.RetailerCode).ToList();

                    }
                    scope.Complete();
                    return PartialView(model);

                }
            }
        }

        public ActionResult Translate(string stringToTranslate, string fromLanguage, string toLanguage)
        {
            // make sure that the passed string is not empty or null
            if (!String.IsNullOrEmpty(stringToTranslate))
            {
                // per Google's terms of use, we can only translate
                // a string of up to 5000 characters long
                if (stringToTranslate.Length <= 5000)
                {
                    const int bufSizeMax = 65536;
                    const int bufSizeMin = 8192;

                    try
                    {
                        // by default format? is text.
                        // so we don't need to send a format? key
                        string requestUri = "http://ajax.googleapis.com/ajax/services/language/translate?v=1.0&q=" + stringToTranslate + "&langpair=" + fromLanguage + "%7C" + toLanguage;

                        // execute the request and get the response stream
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestUri);
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        Stream responseStream = response.GetResponseStream();

                        // get the length of the content returned by the request
                        int length = (int)response.ContentLength;
                        int bufSize = bufSizeMin;

                        if (length > bufSize)
                            bufSize = length > bufSizeMax ? bufSizeMax : length;

                        // allocate buffer and StringBuilder for reading response
                        byte[] buf = new byte[bufSize];
                        StringBuilder sb = new StringBuilder(bufSize);

                        // read the whole response
                        while ((length = responseStream.Read(buf, 0, buf.Length)) != 0)
                        {
                            sb.Append(Encoding.UTF8.GetString(buf, 0, length));
                        }

                        // the format of the response is like this
                        // {"responseData": {"translatedText":"¿Cómo estás?"},

                        //  "responseDetails": null, "responseStatus": 200


                        // so now let's clean up the response by manipulating the string
                        string translatedText = sb.Remove(0, 36).ToString();
                        translatedText = translatedText.Substring(0,
                      translatedText.IndexOf("\"},"));

                        return View();// translatedText;
                    }
                    catch
                    {
                        return View(); //"Cannot get the translation.  Please try again later.";
                    }
                }
                else
                {
                    return View(); //"String to translate must be less than 5000 characters long.";
                }
            }
            else
            {
                return View();// "String to translate is empty.";
            }
        }

        public ActionResult SendDistributionSMS(string date, int? zoneId, int? routeId, int shiftId, int TripId, string msg)
        {
            var scope = TransactionUtils.CreateTransactionScope();
            using (scope)
            {
                General tc = new General();
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    ViewBag.date = date;
                    ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteCode).FirstOrDefault();
                    ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == TripId).Select(s => s.TripDescription).FirstOrDefault();
                    var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    long areaId = Convert.ToInt32(Session["areaid"]);
                    ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                    MilkDistributionSheetModelView model = new MilkDistributionSheetModelView();
                    List<MilkDistributionList> milkDistributionList = new List<MilkDistributionList>();
                    var crate = db.MilkSalesRate_MSTR.Where(r => r.ZoneCode == zoneId && r.AreaId == areaId);
                    var allcrate = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId);
                    Stopwatch st1 = new Stopwatch();
                    st1.Start();

                    if (zoneId == null && routeId != null)
                    {
                        if (shiftId == 1)
                        {
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).OrderBy(o => o.MilkType_MSTR.Id).ToList();
                            ViewBag.shift = "Morning";

                            ViewBag.ZoneName = "All Zone";

                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    RetailerId = s.Key.Id,
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }
                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                                //tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });

                        }

                        else if (shiftId == 2)
                        {
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).ToList();
                            ViewBag.ZoneName = "All Zone";
                            ViewBag.shift = "Evening";
                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    RetailerId = s.Key.Id,
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
                                }).ToList();
                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }

                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                                //tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });

                        }
                    }
                    else if (routeId == null && zoneId != null)
                    {
                        if (shiftId == 1)
                        {
                            ViewBag.shift = "Morning";
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId).OrderBy(o => o.MilkType_MSTR.Id).ToList();

                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    RetailerId = s.Key.Id,
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }

                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                                //tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });

                        }

                        else if (shiftId == 2)
                        {
                            ViewBag.shift = "Evening";
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();

                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
           .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId).OrderBy(o => o.MilkType_MSTR.Id).ToList();
                            var demandDetails = details
           .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
           .Select(s => new MilkDistributionList
           {
               RetailerId = s.Key.Id,
               RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
               RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
           }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }

                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                               // tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });
                        }
                    }
                    else if (zoneId == null && routeId == null)
                    {
                        if (shiftId == 1)
                        {
                            ViewBag.shift = "Morning";
                            ViewBag.ZoneName = "All Zone";
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId).OrderBy(o => o.MilkType_MSTR.Id).ToList();

                            var demandDetails = details
                                 .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    RetailerId = s.Key.Id,
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }

                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                               // tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });

                        }

                        else if (shiftId == 2)
                        {
                            ViewBag.shift = "Evening";
                            ViewBag.ZoneName = "All Zone";
                            var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId).ToList();
                            var demandDetails = details
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    RetailerId = s.Key.Id,
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }

                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                               // tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });

                        }
                    }

                    //=========================================================================================
                    else
                    {
                        var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
        .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).OrderBy(o => o.MilkType_MSTR.Id).ToList();
                        if (shiftId == 1)
                        {
                            ViewBag.shift = "Morning";
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();

                            var demandDetails = details
         .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
        .Select(s => new MilkDistributionList
        {
            RetailerId = s.Key.Id,
            RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
            RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
        }).ToList();


                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }

                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                                //tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });
                        }

                        else if (shiftId == 2)
                        {
                            ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                            ViewBag.shift = "Evening";
                            var details1 = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                                .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId && r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).ToList();
                            var demandDetails = details1
                                .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.ZoneCode, q.MilkDemand.Retailer_MSTR.Id, q.MilkType_MSTR.MilkType })
                                .Select(s => new MilkDistributionList
                                {
                                    RetailerId = s.Key.Id,
                                    RetailerName = s.Select(o => o.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                    RetailerMobNo = s.Select(o => o.MilkDemand.Retailer_MSTR.MobileNo).FirstOrDefault(),
                                }).ToList();

                            foreach (var dd in demandDetails)
                            {
                                var nd = new MilkDistributionList();
                                nd.RetailerId = dd.RetailerId;
                                nd.RetailerName = dd.RetailerName;
                                nd.RetailerMobNo = dd.RetailerMobNo;
                                milkDistributionList.Add(nd);
                            }
                            model.milkDistributionList = milkDistributionList.ToList();
                            foreach (var item in model.milkDistributionList)
                            {
                                string msgBody = msg + " From Sinha Marketing";
                                var mobile = Convert.ToString(item.RetailerMobNo == null ? 0 : item.RetailerMobNo); ;
                                //tc.sendSMS(mobile, msgBody);
                            }
                            return RedirectToAction("MilkDistributionSheet", new { Msg = "SMS Send Successfully" });
                        }
                    }
                    scope.Complete();
                    return PartialView(model);

                }
            }

        }

        public ActionResult DeleteMilkDemand(int demId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var scope = TransactionUtils.CreateTransactionScope();
                using (scope)
                {
                    var demandDetails = db.MilkDemandDetails.Where(r => r.MilkDemandId == demId).ToList();
                    var demand = db.MilkDemands.Where(r => r.Id == demId).FirstOrDefault();

                    foreach (var item in demandDetails)
                    {
                        db.MilkDemandDetails.Remove(item);
                        db.SaveChanges();
                    }

                    db.MilkDemands.Remove(demand);
                    db.SaveChanges();
                    scope.Complete();
                }
                return RedirectToAction("MilkDistributionSheet",new { Msg="Demand Deleted Successfully"});
            }
        }
        #endregion

        #region PRODUCTDISTRIBUTION LIST
        public ActionResult ProductDistributionSheet()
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

                var route = db.Route_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.RouteCode + " " + s.RouteDescription
                }).ToList();
                ViewBag.Route = route;

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.TripDescription
                }).ToList();
                ViewBag.Trip = trip;

                return View();
            }

        }

        public ActionResult ProductDistributionList(string date, int zoneId, int routeId, int TripId)
        {
            //var scope = TransactionUtils.CreateTransactionScope();
            //using (scope)
            //{

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.date = date;
                //ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                //ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteDescription).FirstOrDefault();
                ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == TripId).Select(s => s.TripDescription).FirstOrDefault();

                var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                long areaId = Convert.ToInt32(Session["areaid"]);
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();
                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();
                List<ProductWiseList> productWiseList = new List<ProductWiseList>();

                var proMstr = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();
                var ret = db.Retailer_MSTR.Where(r => r.AreaId == areaId).ToList();

                //var demandDetails1 = db.ProductDemandDetails.Include("ProductDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                //        .Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime == Date && r.ProductDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId && r.ProductDemand.Retailer_MSTR.ProductRoute == routeId && r.Demand != 0)

                //        .GroupBy(q => new { reId = q.ProductDemand.RetailerId, pId = q.Product_MSTR.Id });
                //var productDemand = db.ProductDemandDetails.Include("ProductDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                //        .Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime == Date && r.Demand != 0 && r.Demand != null).ToList();
                //foreach (var item in productDemand)
                //{
                //    item.TripId = item.ProductDemand.Retailer_MSTR.ProductTripId;
                //    db.SaveChanges();
                //}

                var productDemand = db.ProductDemandDetails.Include("ProductDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                       .Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime == Date && r.TripId == TripId && r.Demand != 0 && r.Demand != null).ToList();
                if (zoneId != 0)
                {
                    productDemand = productDemand.Where(r => r.ProductDemand.Retailer_MSTR.ZoneCode == zoneId).ToList();


                }

                if (routeId != 0)
                {
                    productDemand = productDemand.Where(r => r.ProductDemand.Retailer_MSTR.ProductRoute == routeId).ToList();

                }


                var demandDetails = productDemand.GroupBy(q => new { reId = q.ProductDemand.RetailerId, pId = q.Product_MSTR.Id })
                        .Select(s => new ProductDistributionList
                        {
                            DsrPossition = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DsrPosition,
                            RetailerId = s.Key.reId,
                            ProductId = s.Key.pId,
                            ProductName = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().BasicProduct_MSTR.ProductName,
                            PackSize = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize,
                            PackUnit = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackUnit_MSTR.Description,
                            Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(d => d.Demand),
                            RetailerName = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerName,
                            RetailerAddress = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Address,
                            RetailerCode = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerCode,
                            SerialNo = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().SerialNo,
                            Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                            Zone = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Zone_MSTR.Zone,
                            Route = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Route_MSTR2.RouteDescription,
                            IsBlack= ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().BlackListed,
                            DemandId=s.FirstOrDefault().ProductDemandId
                        }).OrderBy(o => o.DsrPossition);

                //var x = demandDetails.ToList();

                foreach (var dd in demandDetails)
                {
                    var nd = new ProductDistributionList();
                    nd.DsrPossition = dd.DsrPossition;
                    nd.RetailerId = dd.RetailerId;
                    nd.ProductId = dd.ProductId;
                    nd.ProductName = dd.ProductName;
                    nd.PackSize = dd.PackSize;
                    nd.PackUnit = dd.PackUnit;
                    nd.Quantity = dd.Quantity;
                    nd.Amount = dd.Amount;
                    nd.RetailerName = dd.RetailerName;
                    nd.RetailerAddress = dd.RetailerAddress;
                    nd.Zone = dd.Zone;
                    nd.Route = dd.Route;
                    nd.SerialNo = dd.SerialNo;
                    nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                    nd.IsBlack = dd.IsBlack;
                    nd.DemandId = dd.DemandId;
                    productDistributionList.Add(nd);
                }

                var retlist = productDistributionList.Select(d => new MilkDistributionList { RetailerId = d.RetailerId, SerialNo = d.SerialNo }).OrderBy(o => o.SerialNo).ToList();

                var productWise = demandDetails.GroupBy(g => g.ProductId).Select(s => new ProductWiseList
                {

                    ProductName = s.Select(o => o.ProductName).FirstOrDefault(),
                    PackSize = s.Select(o => o.PackSize).FirstOrDefault(),
                    PackUnit = s.Select(o => o.PackUnit).FirstOrDefault(),
                    Quantity = s.Sum(d => d.Quantity) == null ? 0 : s.Sum(d => d.Quantity),
                    Amount = s.Sum(o => o.Amount)
                }).ToList();

                List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId, d.SerialNo }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId, SerialNo = d.Key.SerialNo }).OrderBy(o => o.SerialNo).ToList();

                ViewBag.ZRT = zrt;
                model.productDistributionList = productDistributionList.OrderBy(r => r.SerialNo).ToList();
                model.productWiseList = productWise;
                //scope.Complete();
                return PartialView(model);

                //  }
                // }
            }

        }


        public ActionResult ProductDistribution_PDFLink(string date, int zoneId, int routeId, int TripId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ProductDistribution_PDF", new { zone = zoneId, fromDate = DateFrom, route = routeId, trip = TripId, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductDistributionSheet");
            }
        }

        [HttpGet]
        public ActionResult ProductDistribution_PDF(int zone, DateTime fromDate, int route, int trip, int finYear, int area)
        {
            var scope = TransactionUtils.CreateTransactionScope();
            using (scope)
            {
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    ViewBag.date = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                    ViewBag.route = db.Route_MSTR.Where(r => r.Id == route).Select(s => s.RouteDescription).FirstOrDefault();
                    ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == trip).Select(s => s.TripDescription).FirstOrDefault();
                    ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Area).FirstOrDefault();
                    ProductDistributionModelView model = new ProductDistributionModelView();
                    List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();


                    var demandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                            .Where(r => r.ProductDemand.AreaId == area && r.ProductDemand.DateTime == fromDate && r.ProductDemand.Retailer_MSTR.Zone_MSTR.Id == zone && r.TripId == trip && r.ProductDemand.Retailer_MSTR.ProductRoute == route)
                            .GroupBy(q => new { reId = q.ProductDemand.Retailer_MSTR.Id, pId = q.Product_MSTR.Id })
                            .Select(s => new ProductDistributionList
                            {
                                DsrPossition = s.Select(o => o.Product_MSTR.DsrPosition).FirstOrDefault(),
                                RetailerId = s.Key.reId,
                                ProductId = s.Key.pId,
                                ProductName = s.Select(o => o.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                PackSize = s.Select(o => o.Product_MSTR.PackSize).FirstOrDefault(),
                                PackUnit = s.Select(o => o.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(d => d.Demand),
                                RetailerName = s.Select(o => o.ProductDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                RetailerAddress = s.Select(o => o.ProductDemand.Retailer_MSTR.Address).FirstOrDefault(),
                                RetailerCode = s.Select(o => o.ProductDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                                TotalAmount = s.Select(o => o.ProductDemand.TotalDemand).FirstOrDefault() + s.Select(o => o.ProductDemand.Vat).FirstOrDefault()
                            }).OrderBy(o => o.DsrPossition).ToList();

                    var retlist = demandDetails.Select(d => new MilkDistributionList { RetailerId = d.RetailerId }).ToList();

                    List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId }).ToList();

                    ViewBag.ZRT = zrt;
                    model.productDistributionList = demandDetails.OrderBy(r => r.RetailerCode).ToList();

                    scope.Complete();
                    return PartialView(model);

                }
            }

        }



        public ActionResult ProductDistribution_SlipLink(string date, int zoneId, int routeId, int TripId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ProductDistribution_SLIP", new { zone = zoneId, fromDate = DateFrom, route = routeId, trip = TripId, finYear = fYear, area = areaId }) { FileName = "ProductDistributionSlip.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductDistributionSheet");
            }
        }

        [HttpGet]
        public ActionResult ProductDistribution_SLIP(int zone, DateTime fromDate, int route, int trip, int finYear, int area)
        {
            //var scope = TransactionUtils.CreateTransactionScope();
            //using (scope)
            //{
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.date = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                ViewBag.route = db.Route_MSTR.Where(r => r.Id == route).Select(s => s.RouteDescription).FirstOrDefault();
                ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == trip).Select(s => s.TripDescription).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var proMstr = db.Product_MSTR.Where(r => r.AreaId == area);
                var retDetails = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zone);
                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();

                var demandDetails1 = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR")
                        .Where(r => r.ProductDemand.AreaId == area && r.ProductDemand.DateTime == fromDate && r.ProductDemand.Retailer_MSTR.Zone_MSTR.Id == zone && r.TripId == trip && r.ProductDemand.Retailer_MSTR.ProductRoute == route)
                        .GroupBy(q => new { reId = q.ProductDemand.Retailer_MSTR.Id, pId = q.Product_MSTR.Id });


                var demandDetails = demandDetails1
                        .Select(s => new ProductDistributionList
                        {
                            DsrPossition = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DsrPosition,
                            RetailerId = s.Key.reId,
                            ProductId = s.Key.pId,
                            ProductName = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().BasicProduct_MSTR.ProductName,
                            PackSize = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize,
                            PackUnit = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackUnit_MSTR.Description,
                            Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(d => d.Demand),
                            RetailerName = retDetails.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().RetailerName,
                            RetailerAddress = retDetails.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().Address,
                            RetailerCode = retDetails.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().RetailerCode,
                            Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                            // TotalAmount = s.Select(o => o.ProductDemand.TotalDemand).FirstOrDefault() + s.Select(o => o.ProductDemand.Vat).FirstOrDefault()
                        });
                //var y = demandDetails.ToList();

                var retlist = demandDetails.Select(d => new MilkDistributionList { RetailerId = d.RetailerId });

                List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId }).ToList();

                ViewBag.ZRT = zrt;
                var x = demandDetails.OrderBy(r => r.RetailerId).ToList();
                model.productDistributionList = demandDetails.OrderBy(r => r.RetailerId).ThenBy(o => o.DsrPossition).ToList();

                // scope.Complete();
                return PartialView(model);

                //   }
            }

        }

        public ActionResult DeleteProductDemand(int demId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var scope = TransactionUtils.CreateTransactionScope();
                using (scope)
                {
                    var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == demId).ToList();
                    var demand = db.ProductDemands.Where(r => r.Id == demId).FirstOrDefault();

                    foreach (var item in demandDetails)
                    {
                        db.ProductDemandDetails.Remove(item);
                        db.SaveChanges();
                    }

                    db.ProductDemands.Remove(demand);
                    db.SaveChanges();
                    scope.Complete();
                }
                return RedirectToAction("ProductDistributionSheet", new { Msg = "Demand Deleted Successfully" });
            }
        }
        #endregion


    }
}

