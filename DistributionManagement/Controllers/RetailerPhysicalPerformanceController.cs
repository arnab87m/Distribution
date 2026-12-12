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
    public class RetailerPhysicalPerformanceController : Controller
    {
        #region RETAILER PHYSICAL PERFORM

        public ActionResult RetailerPhysicalPerformance()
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

        public ActionResult RetailerPhysicalPerformanceDetails(string fromDate, string toDate, int zoneId, int routeId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var CurDateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays);
                int areaId = Convert.ToInt32(Session["areaid"]);
                RetailerPhysicalSalesReportModelView model = new RetailerPhysicalSalesReportModelView();
                List<PhysicalSalesReport> list = new List<PhysicalSalesReport>();
                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).Select(s => new { Id = s.Id, Name = s.RetailerCode + " " + s.RetailerName }).ToList();
                var milkDemand = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(r => r.MilkDemand.AreaId == areaId
                 && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                    && r.MilkDemand.DateTime >= CurDateFrom
                    && r.MilkDemand.DateTime <= CurDateTo).ToList();

                var productDemandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_MSTR").Where(r => r.ProductDemand.AreaId == areaId
                  && r.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                     && r.ProductDemand.DateTime >= CurDateFrom
                    && r.ProductDemand.DateTime <= CurDateTo).ToList();


                var morningMilkSales = milkDemand.Where(r => r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).GroupBy(g => g.MilkDemand.RetailerId).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Select(q => q.MilkDemand.Retailer_MSTR.ZoneCode).FirstOrDefault(),
                    routeId = s.Select(q => q.MilkDemand.Retailer_MSTR.MorningRoute).FirstOrDefault(),
                    RetailerId = s.Key,
                    //RetailerName = s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault() + " " + s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                    RetailerName = retailer.Where(r => r.Id == s.Key).FirstOrDefault().Name,
                    MilkSales = (s.Sum(q => q.MorningDemand) == null ? 0 : s.Sum(q => q.MorningDemand)),
                    TotalAmount = s.FirstOrDefault().MilkDemand.TotalDemand
                }).ToList();

                var eveningMilkSales = milkDemand.Where(r => r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).GroupBy(g => g.MilkDemand.RetailerId).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Select(q => q.MilkDemand.Retailer_MSTR.ZoneCode).FirstOrDefault(),
                    routeId = s.Select(q => q.MilkDemand.Retailer_MSTR.EveningRoute).FirstOrDefault(),
                    // RetailerName = s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault() + " " + s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                    RetailerName = retailer.Where(r => r.Id == s.Key).FirstOrDefault().Name,
                    RetailerId = s.Key,
                    MilkSales = s.Sum(q => q.EveningDemand) == null ? 0 : s.Sum(q => q.EveningDemand),
                    TotalAmount = s.FirstOrDefault().MilkDemand.TotalDemand
                }).ToList();

                var saleResult = morningMilkSales.Concat(eveningMilkSales).ToList();

                var finalResult = saleResult.GroupBy(g => new { g.RetailerId, g.zoneId, g.routeId }).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Key.zoneId,
                    routeId = s.Key.routeId,
                    RetailerId = s.Key.RetailerId,
                    RetailerName = s.Select(q => q.RetailerName).FirstOrDefault(),
                    MilkSales = s.Sum(q => q.MilkSales),
                    AvgMilkSales = Math.Round(Convert.ToDecimal(s.Sum(q => q.MilkSales) / x), 2),
                    TotalAmount = s.Sum(q => q.TotalAmount),

                }).ToList();

                var productDemand = productDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ProductRoute == routeId).GroupBy(g => g.ProductDemand.RetailerId).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Select(q => q.ProductDemand.Retailer_MSTR.ZoneCode).FirstOrDefault(),
                    // RetailerName = s.Select(q => q.ProductDemand.Retailer_MSTR.RetailerCode).FirstOrDefault() + " " + s.Select(q => q.ProductDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                    RetailerName = retailer.Where(r => r.Id == s.Key).FirstOrDefault().Name,
                    routeId = s.Select(q => q.ProductDemand.Retailer_MSTR.EveningRoute).FirstOrDefault(),
                    RetailerId = s.Select(q => q.ProductDemand.RetailerId).FirstOrDefault(),
                    ProductSales = s.Sum(q => q.Demand) == null ? 0 : s.FirstOrDefault().Product_MSTR.PackSize > 20 ? ((s.Sum(q => q.Demand) * s.FirstOrDefault().Product_MSTR.PackSize) / 1000) : (s.Sum(q => q.Demand) * s.FirstOrDefault().Product_MSTR.PackSize),
                    TotalAmount = s.FirstOrDefault().ProductDemand.TotalDemand + s.FirstOrDefault().ProductDemand.Vat
                }).ToList();

                var final = finalResult.Concat(productDemand).ToList();

                var physicalSalesReportFinal = final.GroupBy(g => new { g.RetailerId, g.zoneId, g.routeId }).Select(s => new PhysicalSalesReport
                {
                    RetailerName = s.Select(q => q.RetailerName).FirstOrDefault(),
                    MilkSales = s.Sum(q => q.MilkSales),
                    AvgMilkSales = s.Sum(q => q.AvgMilkSales),
                    ProductSales = s.Sum(q => q.ProductSales),
                    AvgProductSales = s.Sum(q => q.ProductSales) == null ? 0 : Math.Round(Convert.ToDecimal(s.Sum(q => q.ProductSales) / x), 2),
                    TotalAmount = s.Sum(q => q.TotalAmount),
                    AvgAmount = Math.Round(Convert.ToDecimal(s.Sum(q => q.TotalAmount) / x), 2),
                }).ToList();
                model.listSalesReport = physicalSalesReportFinal;
                return PartialView(model);
            }
        }

        public ActionResult RetailerPhysical_PDFLink(string fromDate, string toDate, int zoneId, int routeId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerPhysical_PDF", new { fromDate = fromDate, toDate = toDate, zoneId = zoneId, routeId = routeId, finYear = fYear, area = areaId }) { FileName = "RetailerPhysicalPerformance.pdf" };
            }
            catch
            {
                return RedirectToAction("RetailerPhysicalPerformance");
            }
        }

        [HttpGet]
        public ActionResult RetailerPhysical_PDF(string fromDate, string toDate, int zoneId, int routeId, int finYear, int area)
        {

            ViewBag.dateFrom = fromDate;
            ViewBag.dateTo = toDate;



            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteDescription).FirstOrDefault();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var CurDateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays);
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                RetailerPhysicalSalesReportModelView model = new RetailerPhysicalSalesReportModelView();
                List<PhysicalSalesReport> list = new List<PhysicalSalesReport>();

                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == area).Select(s => new { Id = s.Id, Name = s.RetailerCode + " " + s.RetailerName }).ToList();
                var milkDemand = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(r => r.MilkDemand.AreaId == area
                 && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                    && r.MilkDemand.DateTime >= CurDateFrom
                    && r.MilkDemand.DateTime <= CurDateTo).ToList();

                var productDemandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_MSTR").Where(r => r.ProductDemand.AreaId == area
                   && r.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                     && r.ProductDemand.DateTime >= CurDateFrom
                    && r.ProductDemand.DateTime <= CurDateTo).ToList();


                var morningMilkSales = milkDemand.Where(r => r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).GroupBy(g => g.MilkDemand.RetailerId).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Select(q => q.MilkDemand.Retailer_MSTR.ZoneCode).FirstOrDefault(),
                    routeId = s.Select(q => q.MilkDemand.Retailer_MSTR.MorningRoute).FirstOrDefault(),
                    RetailerId = s.Key,
                    //RetailerName = s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault() + " " + s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                    RetailerName = retailer.Where(r => r.Id == s.Key).FirstOrDefault().Name,
                    MilkSales = (s.Sum(q => q.MorningDemand) == null ? 0 : s.Sum(q => q.MorningDemand)),
                    TotalAmount = s.FirstOrDefault().MilkDemand.TotalDemand
                }).ToList();

                var eveningMilkSales = milkDemand.Where(r => r.MilkDemand.Retailer_MSTR.MorningRoute == routeId).GroupBy(g => g.MilkDemand.RetailerId).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Select(q => q.MilkDemand.Retailer_MSTR.ZoneCode).FirstOrDefault(),
                    routeId = s.Select(q => q.MilkDemand.Retailer_MSTR.EveningRoute).FirstOrDefault(),
                    // RetailerName = s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault() + " " + s.Select(q => q.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                    RetailerName = retailer.Where(r => r.Id == s.Key).FirstOrDefault().Name,
                    RetailerId = s.Key,
                    MilkSales = s.Sum(q => q.EveningDemand) == null ? 0 : s.Sum(q => q.EveningDemand),
                    TotalAmount = s.FirstOrDefault().MilkDemand.TotalDemand
                }).ToList();

                var saleResult = morningMilkSales.Concat(eveningMilkSales).ToList();

                var finalResult = saleResult.GroupBy(g => new { g.RetailerId, g.zoneId, g.routeId }).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Key.zoneId,
                    routeId = s.Key.routeId,
                    RetailerId = s.Key.RetailerId,
                    RetailerName = s.Select(q => q.RetailerName).FirstOrDefault(),
                    MilkSales = s.Sum(q => q.MilkSales),
                    AvgMilkSales = Math.Round(Convert.ToDecimal(s.Sum(q => q.MilkSales) / x), 2),
                    TotalAmount = s.Sum(q => q.TotalAmount),

                }).ToList();

                var productDemand = productDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ProductRoute == routeId).GroupBy(g => g.ProductDemand.RetailerId).Select(s => new PhysicalSalesReport
                {
                    zoneId = s.Select(q => q.ProductDemand.Retailer_MSTR.ZoneCode).FirstOrDefault(),
                    // RetailerName = s.Select(q => q.ProductDemand.Retailer_MSTR.RetailerCode).FirstOrDefault() + " " + s.Select(q => q.ProductDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                    RetailerName = retailer.Where(r => r.Id == s.Key).FirstOrDefault().Name,
                    routeId = s.Select(q => q.ProductDemand.Retailer_MSTR.EveningRoute).FirstOrDefault(),
                    RetailerId = s.Select(q => q.ProductDemand.RetailerId).FirstOrDefault(),
                    ProductSales = s.Sum(q => q.Demand) == null ? 0 : s.FirstOrDefault().Product_MSTR.PackSize > 20 ? ((s.Sum(q => q.Demand) * s.FirstOrDefault().Product_MSTR.PackSize) / 1000) : (s.Sum(q => q.Demand) * s.FirstOrDefault().Product_MSTR.PackSize),
                    TotalAmount = s.FirstOrDefault().ProductDemand.TotalDemand + s.FirstOrDefault().ProductDemand.Vat
                }).ToList();

                var final = finalResult.Concat(productDemand).ToList();

                var physicalSalesReportFinal = final.GroupBy(g => new { g.RetailerId, g.zoneId, g.routeId }).Select(s => new PhysicalSalesReport
                {
                    RetailerName = s.Select(q => q.RetailerName).FirstOrDefault(),
                    MilkSales = s.Sum(q => q.MilkSales),
                    AvgMilkSales = s.Sum(q => q.AvgMilkSales),
                    ProductSales = s.Sum(q => q.ProductSales),
                    AvgProductSales = s.Sum(q => q.ProductSales) == null ? 0 : Math.Round(Convert.ToDecimal(s.Sum(q => q.ProductSales) / x), 2),
                    TotalAmount = s.Sum(q => q.TotalAmount),
                    AvgAmount = Math.Round(Convert.ToDecimal(s.Sum(q => q.TotalAmount) / x), 2),
                }).ToList();
                model.listSalesReport = physicalSalesReportFinal;
                return PartialView(model);
            }

        }
        #endregion

        #region NEW REPORT COMPARISON

        public ActionResult MonthReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.Zone
                }).ToList();
                ViewBag.Zone = zoneCode;


                return View();
            }
        }

        public ActionResult MonthReportDetails(string DateFrom, string DateTo, int zoneId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                RetailerPhysicalSalesReportModelView model = new RetailerPhysicalSalesReportModelView();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var CurDateFrom = DateTime.ParseExact(DateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);

                var firstDayOfMonth = new DateTime(CurDateFrom.Year, CurDateFrom.Month, 1);
                var firstDayOfMonthTo = new DateTime(CurDateTo.Year, CurDateTo.Month, 1);
                var lastDayOfMonth = firstDayOfMonthTo.AddMonths(1).AddDays(-1);

                var details = db.MilkDemandDetails.Where(r => r.MilkDemand.DateTime >= firstDayOfMonth && r.MilkDemand.DateTime <= lastDayOfMonth && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId);

                // var diff = ((firstDayOfMonth.Year - lastDayOfMonth.Year) * 12) + firstDayOfMonth.Month - lastDayOfMonth.Month;

                // var month = firstDayOfMonth.Month;

                //for (int i = 0; i < diff; i++)
                //{

                //}

                var reportDetails = details.GroupBy(g => new { g.MilkDemand.Retailer_MSTR.RetailerCode, g.MilkDemand.DateTime.Value.Month }).Select(s => new MonthReport
                {
                    RetailerCode = s.Key.RetailerCode,
                    MilkAvgMorn = s.Sum(q => q.MorningDemand),
                    MilkAvgEve = s.Sum(q => q.EveningDemand),
                    MonthId = s.Key.Month,
                    // Year=s.FirstOrDefault().MilkDemand.DateTime.Value.Year

                }).OrderBy(o => o.RetailerCode).ThenBy(o => o.MonthId).ToList();
                model.monthReportList = reportDetails;
                model.Year = CurDateFrom.Year;
                ViewBag.zonename = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.From = firstDayOfMonth;
                ViewBag.To = lastDayOfMonth;
                return PartialView(model);
            }
        }
        #endregion


        #region RETAILER ITEM WISE REPORT
        public ActionResult ProductRetailerSheet()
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

        public ActionResult ProductRetailerSheetDetails(string FrmDt, string ToDt, int zoneId, int routeId, int TripId)
        {
            //var scope = TransactionUtils.CreateTransactionScope();
            //using (scope)
            //{

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.date = FrmDt;
                ViewBag.todate = ToDt;

                ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteDescription).FirstOrDefault();
                ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == TripId).Select(s => s.TripDescription).FirstOrDefault();

                var FromDate = DateTime.ParseExact(FrmDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var ToDate = DateTime.ParseExact(ToDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var x = Convert.ToDecimal((ToDate - FromDate).TotalDays);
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
                       .Where(r => r.ProductDemand.AreaId == areaId && r.TripId == TripId && r.ProductDemand.DateTime >= FromDate && r.ProductDemand.DateTime <= ToDate && r.Demand != 0 && r.Demand != null).ToList();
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
            
                            Quantity = s.Sum(d => d.Demand) == null ? 0 : proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DecimalPlace==2? s.Sum(q => q.Demand): proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize > 20 ? ((s.Sum(q => q.Demand) * proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize) / 1000) : (s.Sum(q => q.Demand) * proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize),
                            //Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(q => q.Demand),

                            RetailerName = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerName,
                            RetailerAddress = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Address,
                            RetailerCode = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerCode,
                            SerialNo = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().SerialNo,
                            Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                            Zone = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Zone_MSTR.Zone,
                            Route = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Route_MSTR2.RouteDescription,
                            IsBlack = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().BlackListed,
                            DemandId = s.FirstOrDefault().ProductDemandId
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
                    nd.AvgQuantity = Math.Round(Convert.ToDecimal(dd.Quantity / x), 2);
                    nd.AvgAmount = Math.Round(Convert.ToDecimal(dd.Amount / x), 2);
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
                    Amount = s.Sum(o => o.Amount),
                    AvgQuantity = s.Sum(q => q.Quantity) == null ? 0 : Math.Round(Convert.ToDecimal(s.Sum(q => q.Quantity) / x), 2),
                    AvgAmount = s.Sum(q => q.Amount) == null ? 0 : Math.Round(Convert.ToDecimal(s.Sum(q => q.Amount) / x), 2),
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
        #endregion




        public ActionResult RetailerSheet()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var Retailer = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.RetailerCode + "-" + s.RetailerName
                }).ToList();
                ViewBag.retailer = Retailer;
                return View();
            }

        }

        public ActionResult RetailerSheetDetails(int RetailerId,string FrmDt, string ToDt)
        {
            //var scope = TransactionUtils.CreateTransactionScope();
            //using (scope)
            //{

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.date = FrmDt;
                ViewBag.todate = ToDt;

            

                var FromDate = DateTime.ParseExact(FrmDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var ToDate = DateTime.ParseExact(ToDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var x = Convert.ToDecimal((ToDate - FromDate).TotalDays);
                long areaId = Convert.ToInt32(Session["areaid"]);
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();
                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();
                List<ProductWiseList> productWiseList = new List<ProductWiseList>();

                var proMstr = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();
                var ret = db.Retailer_MSTR.Where(r => r.Id == RetailerId).FirstOrDefault();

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

                ViewBag.RetailerName = ret.RetailerName;
                ViewBag.Address = ret.Address;
                ViewBag.Code = ret.RetailerCode;
                ViewBag.Zone = ret.Zone_MSTR.Zone;
                ViewBag.Route = ret.Route_MSTR2.RouteDescription;

                var productDemand = db.ProductDemandDetails.Include("ProductDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                       .Where(r => r.ProductDemand.RetailerId==RetailerId && r.ProductDemand.DateTime >= FromDate && r.ProductDemand.DateTime <= ToDate && r.Demand != 0 && r.Demand != null).ToList();
               


                var demandDetails = productDemand.GroupBy(q => new { date = q.ProductDemand.DateTime,  pId = q.Product_MSTR.Id})
                        .Select(s => new ProductDistributionList
                        {
                            //DsrPossition = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DsrPosition,
                            DsrPossition=s.FirstOrDefault().Product_MSTR.DsrPosition,
                            //RetailerId = s.Key.reId,
                            //ProductId = s.Key.pId,
                            ProductId= s.FirstOrDefault().ProductId,
                            //ProductName = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().BasicProduct_MSTR.ProductName,
                            ProductName=s.FirstOrDefault().Product_MSTR.BasicProduct_MSTR.ProductName,
                            //PackSize = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize,
                            PackSize= s.FirstOrDefault().Product_MSTR.PackSize,
                            //PackUnit = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackUnit_MSTR.Description,
                            PackUnit= s.FirstOrDefault().Product_MSTR.PackUnit_MSTR.Description,

                            Quantity = s.Sum(d => d.Demand) == null ? 0 : s.FirstOrDefault().Product_MSTR.DecimalPlace == 2 ? s.Sum(q => q.Demand) : s.FirstOrDefault().Product_MSTR.PackSize > 20 ? ((s.Sum(q => q.Demand) * s.FirstOrDefault().Product_MSTR.PackSize) / 1000) : (s.Sum(q => q.Demand) * s.FirstOrDefault().Product_MSTR.PackSize),
                            //Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(q => q.Demand),

                            //RetailerName = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerName,
                            //RetailerAddress = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Address,
                            //RetailerCode = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerCode,
                            //RetailerName=s.FirstOrDefault().ProductDemand.Retailer_MSTR.RetailerName,
                            //RetailerAddress= s.FirstOrDefault().ProductDemand.Retailer_MSTR.Address,
                            //RetailerCode= s.FirstOrDefault().ProductDemand.Retailer_MSTR.RetailerCode,
                            //SerialNo = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().SerialNo,
                            //SerialNo= s.FirstOrDefault().ProductDemand.Retailer_MSTR.SerialNo,
                            Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                            //Zone = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Zone_MSTR.Zone,
                            //Zone= s.FirstOrDefault().ProductDemand.Retailer_MSTR.Zone_MSTR.Zone,
                            //Route = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Route_MSTR2.RouteDescription,
                            //Route= s.FirstOrDefault().ProductDemand.Retailer_MSTR.Route_MSTR2.RouteDescription,
                            //IsBlack = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().BlackListed,
                            //IsBlack= s.FirstOrDefault().ProductDemand.Retailer_MSTR.BlackListed,
                            DemandId = s.FirstOrDefault().ProductDemandId,
                            DateCalc=s.Key.date,
                            Date=s.FirstOrDefault().ProductDemand.Date
                        }).OrderBy(o => o.DsrPossition);

                //var x = demandDetails.ToList();

                foreach (var dd in demandDetails)
                {
                    var nd = new ProductDistributionList();
                    nd.DsrPossition = dd.DsrPossition;
                    //nd.RetailerId = dd.RetailerId;
                    nd.ProductId = dd.ProductId;
                    nd.ProductName = dd.ProductName;
                    nd.PackSize = dd.PackSize;
                    nd.PackUnit = dd.PackUnit;
                    nd.Quantity = dd.Quantity;
                    nd.Amount = dd.Amount;
                    nd.AvgQuantity = Math.Round(Convert.ToDecimal(dd.Quantity / x), 2);
                    nd.AvgAmount = Math.Round(Convert.ToDecimal(dd.Amount / x), 2);
                    //nd.RetailerName = dd.RetailerName;
                    //nd.RetailerAddress = dd.RetailerAddress;
                    //nd.Zone = dd.Zone;
                    //nd.Route = dd.Route;
                    //nd.SerialNo = dd.SerialNo;
                    //nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
                    //nd.IsBlack = dd.IsBlack;
                    nd.DemandId = dd.DemandId;
                    nd.DateCalc = dd.DateCalc;
                    nd.Date = dd.Date;
                    productDistributionList.Add(nd);
                }

                var retlist = productDistributionList.Select(d => new MilkDistributionList { DateCalc = d.DateCalc }).OrderBy(o => o.DateCalc).ToList();

                var productWise = demandDetails.GroupBy(g => g.ProductId).Select(s => new ProductWiseList
                {

                    ProductName = s.Select(o => o.ProductName).FirstOrDefault(),
                    PackSize = s.Select(o => o.PackSize).FirstOrDefault(),
                    PackUnit = s.Select(o => o.PackUnit).FirstOrDefault(),
                    Quantity = s.Sum(d => d.Quantity) == null ? 0 : s.Sum(d => d.Quantity),
                    Amount = s.Sum(o => o.Amount),
                    AvgQuantity = s.Sum(q => q.Quantity) == null ? 0 : Math.Round(Convert.ToDecimal(s.Sum(q => q.Quantity) / x), 2),
                    AvgAmount = s.Sum(q => q.Amount) == null ? 0 : Math.Round(Convert.ToDecimal(s.Sum(q => q.Amount) / x), 2),
                }).ToList();

                List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.DateCalc }).Select(d => new MilkDistributionList { DateCalc = d.Key.DateCalc }).OrderBy(o => o.DateCalc).ToList();

                ViewBag.ZRT = zrt;
                model.productDistributionList = productDistributionList.OrderBy(r => r.DateCalc).ToList();
                model.productWiseList = productWise;
                //scope.Complete();
                return PartialView(model);

                //  }
                // }
            }

        }
    }
}
