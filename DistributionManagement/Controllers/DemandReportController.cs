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
    public class DemandReportController : Controller
    {
        //
        // GET: /DEmandReport/

        #region MILK DEMAND REPORT
        public ActionResult DailyMilkDemandReport()
        {
            List<SelectListItem> li = new List<SelectListItem>();
            li.Add(new SelectListItem { Text = "Morning", Value = "1" });
            li.Add(new SelectListItem { Text = "Evening", Value = "2" });
            ViewBag.shift = li;
            return View();
        }

        public ActionResult DailyMilkDemandDetails(string date, int shift)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            List<MilkList> milkList = new List<MilkList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.FromDate = date;
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();
                var crate = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId);
                var route = db.Route_MSTR.Where(r => r.AreaId == areaId);
                //var route = db.Route_MSTR.Where(r => r.AreaId == areaId).ToList();
                if (shift == 1)
                {
                    ViewBag.Shift = "Morning";


                    var demandDetails1 = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                        .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date).OrderBy(o => o.MilkType_MSTR.Id)
                        .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Zone_MSTR.Id, q.MilkDemand.Retailer_MSTR.MorningRoute, q.TripId, q.MilkType_MSTR.MilkType });

                    var demandDetails = demandDetails1
                        .Select(s => new MilkDemandList
                    {
                        ZoneId = s.Key.Id,
                        RouteId = s.Key.MorningRoute,
                        TripId = s.Key.TripId,
                        MilkType = s.Key.MilkType,
                        MilkCode = s.FirstOrDefault().MilkType_MSTR.MilkCode,
                        Quantity = s.Sum(d => d.MorningDemand),
                        zoneName = s.FirstOrDefault().MilkDemand.Retailer_MSTR.Zone_MSTR.Zone,
                        zoneArea = s.FirstOrDefault().MilkDemand.Retailer_MSTR.Zone_MSTR.Area,
                        TripName = s.FirstOrDefault().Trip_MSTR.TripDescription,
                        //RouteName = route.Where(o => o.Id == s.Key.MorningRoute).Select(m => m.RouteDescription).FirstOrDefault(),
                        RouteName = route.Where(o => o.Id == s.Key.MorningRoute).Select(m => m.RouteDescription).FirstOrDefault(),
                        Crate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault()) == (decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault())
                        ? (decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault())
                        : (decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault()))

                    }).ToList();

                    var zrtlist = demandDetails.Select(d => new MilkDemandList { ZoneId = d.ZoneId, RouteId = d.RouteId, TripId = d.TripId }).ToList();

                    List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.ZoneId, d.RouteId, d.TripId }).Select(d => new MilkDemandList { ZoneId = d.Key.ZoneId, RouteId = d.Key.RouteId, TripId = d.Key.TripId }).ToList();
                    //if (zrt == null)
                    //    return null;
                    ViewBag.ZRT = zrt;
                    model.milkDemandList = demandDetails;
                    return PartialView(model);
                }

                else
                {
                    ViewBag.Shift = "Evening";
                    var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
         .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date).OrderBy(o => o.MilkType_MSTR.Id)
         .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Zone_MSTR.Id, q.MilkDemand.Retailer_MSTR.EveningRoute, q.TripId, q.MilkType_MSTR.MilkType })
         .Select(s => new MilkDemandList
     {
         ZoneId = s.Key.Id,
         RouteId = s.Key.EveningRoute,
         TripId = s.Key.TripId,
         MilkType = s.Key.MilkType,
         MilkCode = s.FirstOrDefault().MilkType_MSTR.MilkCode,
         Quantity = s.Sum(d => d.EveningDemand),
         zoneName = s.FirstOrDefault().MilkDemand.Retailer_MSTR.Zone_MSTR.Zone,
         zoneArea = s.FirstOrDefault().MilkDemand.Retailer_MSTR.Zone_MSTR.Area,
         TripName = s.FirstOrDefault().Trip_MSTR.TripDescription,
         RouteName = route.Where(o => o.Id == s.Key.EveningRoute).Select(m => m.RouteDescription).FirstOrDefault(),
         //Crate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()) == (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()) ? (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()) : (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault())) + 1,
         Crate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()) == (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault())
    ? (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault())
    : (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()))

     }).ToList();

                    var zrtlist = demandDetails.Select(d => new MilkDemandList { ZoneId = d.ZoneId, RouteId = d.RouteId, TripId = d.TripId }).ToList();

                    List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.ZoneId, d.RouteId, d.TripId }).Select(d => new MilkDemandList { ZoneId = d.Key.ZoneId, RouteId = d.Key.RouteId, TripId = d.Key.TripId }).ToList();
                    //if (zrt == null)
                    //    return null;
                    ViewBag.ZRT = zrt;
                    model.milkDemandList = demandDetails;
                    return PartialView(model);

                }

            }
        }

        public ActionResult MilkDemand_PDFLink(string date, int shift)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("MilkDemand_PDF", new { Date = DateFrom, Shift = shift, finYear = fYear, area = areaId }) { FileName = "MilkDemand.pdf" };
            }
            catch
            {
                return RedirectToAction("DailyMilkDemandReport");
            }
        }

        [HttpGet]
        public ActionResult MilkDemand_PDF(DateTime Date, int Shift, int finYear, int area)
        {
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            ViewBag.FromDate = Date.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var crate = db.MilkSalesRate_MSTR.Where(r => r.AreaId == area);
                //var route = db.Route_MSTR.Where(r => r.AreaId == areaId).ToList();
                if (Shift == 1)
                {
                    ViewBag.Shift = "Morning";
                    var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                        .Where(r => r.MilkDemand.AreaId == area && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date)
                        .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Zone_MSTR.Id, q.MilkDemand.Retailer_MSTR.MorningRoute, q.TripId, q.MilkType_MSTR.MilkType })
                        .Select(s => new MilkDemandList
                        {
                            ZoneId = s.Key.Id,
                            RouteId = s.Key.MorningRoute,
                            TripId = s.Key.TripId,
                            MilkType = s.Key.MilkType,
                            Quantity = s.Sum(d => d.MorningDemand),
                            zoneName = s.Select(o => o.MilkDemand.Retailer_MSTR.Zone_MSTR.Zone).FirstOrDefault(),
                            TripName = s.Select(o => o.Trip_MSTR.TripDescription).FirstOrDefault(),
                            zoneArea = s.Select(o => o.MilkDemand.Retailer_MSTR.Zone_MSTR.Area).FirstOrDefault(),
                            //RouteName = route.Where(o => o.Id == s.Key.MorningRoute).Select(m => m.RouteDescription).FirstOrDefault(),
                            RouteName = db.Route_MSTR.Where(o => o.Id == s.Key.MorningRoute).Select(m => m.RouteDescription).FirstOrDefault(),
                            Crate = Math.Ceiling((decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault()) == (decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault())
                            ? (decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault())
                            : (decimal)(s.Sum(d => d.MorningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.MorningCrate).FirstOrDefault()))
                        }).ToList();

                    var zrtlist = demandDetails.Select(d => new MilkDemandList { ZoneId = d.ZoneId, RouteId = d.RouteId, TripId = d.TripId }).ToList();

                    List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.ZoneId, d.RouteId, d.TripId }).Select(d => new MilkDemandList { ZoneId = d.Key.ZoneId, RouteId = d.Key.RouteId, TripId = d.Key.TripId }).ToList();
                    //if (zrt == null)
                    //    return null;
                    ViewBag.ZRT = zrt;
                    model.milkDemandList = demandDetails;
                    return PartialView(model);
                }

                else
                {
                    ViewBag.Shift = "Evening";
                    var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
         .Where(r => r.MilkDemand.AreaId == area && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date)
         .GroupBy(q => new { q.MilkDemand.Retailer_MSTR.Zone_MSTR.Id, q.MilkDemand.Retailer_MSTR.EveningRoute, q.TripId, q.MilkType_MSTR.MilkType })
         .Select(s => new MilkDemandList
         {
             ZoneId = s.Key.Id,
             RouteId = s.Key.EveningRoute,
             TripId = s.Key.TripId,
             MilkType = s.Key.MilkType,
             Quantity = s.Sum(d => d.EveningDemand),
             zoneName = s.Select(o => o.MilkDemand.Retailer_MSTR.Zone_MSTR.Zone).FirstOrDefault(),
             zoneArea = s.Select(o => o.MilkDemand.Retailer_MSTR.Zone_MSTR.Area).FirstOrDefault(),
             TripName = s.Select(o => o.Trip_MSTR.TripDescription).FirstOrDefault(),
             RouteName = db.Route_MSTR.Where(o => o.Id == s.Key.EveningRoute).Select(m => m.RouteDescription).FirstOrDefault(),
             Crate = Math.Ceiling((decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()) == (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault())
               ? (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault())
               : (decimal)(s.Sum(d => d.EveningDemand) / crate.Where(r => r.ZoneCode == s.Key.Id && r.MilkCode == s.Select(l => l.MilkType_MSTR.Id).FirstOrDefault()).Select(q => q.EveningCrate).FirstOrDefault()))
         }).ToList();

                    var zrtlist = demandDetails.Select(d => new MilkDemandList { ZoneId = d.ZoneId, RouteId = d.RouteId, TripId = d.TripId }).ToList();

                    List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.ZoneId, d.RouteId, d.TripId }).Select(d => new MilkDemandList { ZoneId = d.Key.ZoneId, RouteId = d.Key.RouteId, TripId = d.Key.TripId }).ToList();
                    //if (zrt == null)
                    //    return null;
                    ViewBag.ZRT = zrt;
                    model.milkDemandList = demandDetails;
                    return PartialView(model);
                }

            }
        }
        #endregion

        #region PRODUCT DEMAND REPORT
        public ActionResult DailyProductDemandReport()
        {
            return View();
        }

        public ActionResult DailyProdctDemandDetails(string date, int tripId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                DailyProductDemandModelView dailyProductDemandModelView = new Models.DailyProductDemandModelView();
                List<ProductDemandList> ProductDemand = new List<ProductDemandList>();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.FromDate = date;
                if (tripId != 100)
                {
                    var productDemandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(r => r.ProductDemand.DateTime == Date && r.ProductDemand.Trip == tripId && r.ProductDemand.AreaId == areaId)
                        .GroupBy(g => g.ProductId)

                        .Select(s => new ProductDemandList
                        {
                            Hsn_Code = s.Select(o => o.Product_MSTR.Hsn_Code).FirstOrDefault(),
                            ProductName = s.Select(o => o.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                            PackSize = s.Select(o => o.Product_MSTR.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);
                }

                else
                {
                    var productDemandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(r => r.ProductDemand.DateTime == Date && r.ProductDemand.AreaId == areaId)
                        .GroupBy(g => g.ProductId)

                        .Select(s => new ProductDemandList
                        {
                            ProductName = s.Select(o => o.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                            PackSize = s.Select(o => o.Product_MSTR.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);

                }
            }

        }


        public ActionResult ProductDemand_PDFLink(string date, int tripId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ProductDemand_PDF", new { Date = DateFrom, Trip = tripId, area = areaId }) { FileName = "ProductDemand.pdf" };
            }
            catch
            {
                return RedirectToAction("DailyProductDemandReport");
            }
        }

        [HttpGet]
        public ActionResult ProductDemand_PDF(DateTime Date, int Trip, int area)
        {
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            ViewBag.FromDate = Date.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();

                DailyProductDemandModelView dailyProductDemandModelView = new Models.DailyProductDemandModelView();
                List<ProductDemandList> ProductDemand = new List<ProductDemandList>();

                if (Trip != 100)
                {
                    ViewBag.Trip = db.Trip_MSTR.Where(r => r.Id == Trip).Select(s => s.TripDescription).FirstOrDefault();
                    var productDemandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(r => r.ProductDemand.DateTime == Date && r.ProductDemand.Trip == Trip && r.ProductDemand.AreaId == area)
                        .GroupBy(g => g.ProductId)

                        .Select(s => new ProductDemandList
                        {
                            ProductName = s.Select(o => o.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                            PackSize = s.Select(o => o.Product_MSTR.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);
                }

                else
                {
                    ViewBag.Trip = "All Trip";
                    var productDemandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(r => r.ProductDemand.DateTime == Date && r.ProductDemand.AreaId == area)
                            .GroupBy(g => g.ProductId)

                            .Select(s => new ProductDemandList
                            {
                                ProductName = s.Select(o => o.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                PackSize = s.Select(o => o.Product_MSTR.PackSize).FirstOrDefault(),
                                PackUnit = s.Select(o => o.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                            }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);
                }
            }
        }
        #endregion

        public ActionResult ProductDemandSummary()
        {
            return View();
        }

        public ActionResult ProductDemandSummaryDetails(string date)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.FromDate = date;
                var productDemandDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime == Date).GroupBy(g => new { g.ProductDemand.Retailer_MSTR.ZoneCode, g.ProductDemand.Retailer_MSTR.ProductRoute, g.ProductDemand.Trip }).ToList();
                var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                var trip = db.Trip_MSTR.Where(r => r.AreaId == areaId).ToList();
                var route = db.Route_MSTR.Where(r => r.AreaId == areaId).ToList();
                List<DailyProductDemandModelView> list = new List<DailyProductDemandModelView>();

                foreach (var item in productDemandDetails)
                {
                    DailyProductDemandModelView dailyProductDemand = new DailyProductDemandModelView();
                    List<ProductDemandList> ProductList = new List<ProductDemandList>();
                    dailyProductDemand.Zone = zone.Where(r=>r.Id==item.Key.ZoneCode).Select(s=>s.Zone).FirstOrDefault();
                    dailyProductDemand.Trip = trip.Where(r => r.Id == item.Key.Trip).Select(s => s.TripDescription).FirstOrDefault();
                    dailyProductDemand.Route = route.Where(r => r.Id == item.Key.ProductRoute).Select(s => s.RouteDescription).FirstOrDefault();
                    foreach (var item1 in item.GroupBy(g=>g.ProductId))
                    {
                        ProductDemandList list1 = new ProductDemandList();
                        list1.ProductName = item1.FirstOrDefault().Product_MSTR.BasicProduct_MSTR.ProductName + " " + item1.FirstOrDefault().Product_MSTR.PackSize;
                        list1.PackUnit = item1.FirstOrDefault().Product_MSTR.Unit_MSTR.Description;
                        list1.Quantity = item1.Sum(s=>s.Demand);
                        ProductList.Add(list1);
                    }
                    dailyProductDemand.productDemandList = ProductList;
                    list.Add(dailyProductDemand);
                }

                return PartialView(list);

            }
        }

    }
}
