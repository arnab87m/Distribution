using DistributionManagement.Models;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class IceCreamReportController : Controller
    {

        #region  Ice Cream SALES
        public ActionResult IceCreamSalesReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                List<SalesProductList> List = new List<SalesProductList>();

                var Product = db.IceCreamProducts.Where(r => r.IsActive == true && r.AreaId == areaId).ToList();
                foreach (var item in Product)
                {
                    List.Add(new SalesProductList
                    {
                        Value = item.Id,
                        Text = item.IceCreamType_MSTR.Icecream_Type + "-" + item.PackSize + " " + item.PackUnit_MSTR.Description + "( HSN Code-" + item.Hsn_Code + ")"

                    });
                }

                ViewBag.product = List;
                return View();
            }
        }

        public ActionResult IceCreamSalesReportDetail(int ProductId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesModelView model = new ProductSalesModelView();
                List<ProductSalesList> modelList = new List<ProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var salesDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r =>
                    r.IceProductId == ProductId &&
                    r.IceCreamDemand.AreaId == areaId &&
                    r.IceCreamDemand.DateTime >= DateFrom &&
                    r.IceCreamDemand.DateTime <= DateTo).Select(s => new ProductSalesList
                    {
                        Date = s.IceCreamDemand.Date,
                        RetailerName = s.IceCreamDemand.Retailer_MSTR.RetailerCode + " " + s.IceCreamDemand.Retailer_MSTR.RetailerName,
                        Quantity = s.Demand == null ? 0 : s.Demand,
                        Amount = (s.Amount == null ? 0 : s.Amount) + (s.Gst == null ? 0 : s.Gst)
                    }).ToList();
                model.Quantity = salesDetails.Sum(s => s.Quantity) == null ? 0 : salesDetails.Sum(s => s.Quantity);
                model.TotalAmount = salesDetails.Sum(s => s.Amount);
                model.productSalesList = salesDetails;
                return View(model);

            }
        }

        public ActionResult IceCreamSales_PDFLink(int ProductId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            // int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("IceCreamSales_PDF", new { productId = ProductId, fromDate = DateFrom, toDate = DateTo, area = areaId }) { FileName = "IceCreamSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductSalesReport");
            }
        }

        [HttpGet]
        public ActionResult IceCreamSales_PDF(int productId, DateTime fromDate, DateTime toDate, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var product = db.IceCreamProducts.ToList();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.Product = product.Where(r => r.Id == productId).Select(s => s.IceCreamType_MSTR.Icecream_Type).FirstOrDefault() + " " + product.Where(r => r.Id == productId).Select(s => s.PackSize).FirstOrDefault() + " " + product.Where(s => s.Id == productId).Select(s => s.PackUnit_MSTR.Description).FirstOrDefault();
                ProductSalesModelView model = new ProductSalesModelView();
                List<ProductSalesList> modelList = new List<ProductSalesList>();
                var salesDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r =>
                    r.IceProductId == productId &&
                    r.IceCreamDemand.AreaId == area &&
                        // r.ProductDemand.FyId == finYear &&
                    r.IceCreamDemand.DateTime >= fromDate &&
                    r.IceCreamDemand.DateTime <= toDate).Select(s => new ProductSalesList
                    {
                        Date = s.IceCreamDemand.Date,
                        RetailerName = s.IceCreamDemand.Retailer_MSTR.RetailerCode + " " + s.IceCreamDemand.Retailer_MSTR.RetailerName,
                        Quantity = s.Demand == null ? 0 : s.Demand,
                        Amount = (s.Amount == null ? 0 : s.Amount) + (s.Gst == null ? 0 : s.Gst)
                    }).ToList();
                model.Quantity = salesDetails.Sum(s => s.Quantity) == null ? 0 : salesDetails.Sum(s => s.Quantity);
                model.TotalAmount = salesDetails.Sum(s => s.Amount);
                model.productSalesList = salesDetails;
                return View(model);
            }
        }

        #endregion

        #region ZONE WISE ICE CREAM SALES
        public ActionResult ZoneWiseIceCreamReport()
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

        public ActionResult ZoneWiseIceCreamReportAll(int zoneId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                // int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var salesProduct = db.IceCreamDemandDetails.Where(r => r.IceCreamDemand.Retailer_MSTR.ZoneCode == zoneId && r.IceCreamDemand.AreaId == areaId && r.IceCreamDemand.DateTime >= DateFrom && r.IceCreamDemand.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.GstPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().GstPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.IceCreamDemand.Date,
                    DateTime = s.IceCreamDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.IceCreamProduct.RetailerPriceB * s.Demand,
                    VatPercentage = s.GstPercentage,
                    VatAmount = (s.GstPercentage * (s.IceCreamProduct.RetailerPriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date, g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    VatPercentage = s.Key.VatPercentage,
                    Date = s.Key.Date,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;


                return View(model);
            }
        }

        public ActionResult ZoneWiseIceCreamSales_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            //int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ZoneWiseIceCreamSales_PDF", new { zone = zoneId, fromDate = DateFrom, toDate = DateTo, area = areaId }) { FileName = "ZoneWiseIceCreamSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ZoneWiseProductSalesReport");
            }
        }


        [HttpGet]
        public ActionResult ZoneWiseIceCreamSales_PDF(int zone, DateTime fromDate, DateTime toDate, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();


                var salesProduct = db.IceCreamDemandDetails.Where(r => r.IceCreamDemand.Retailer_MSTR.ZoneCode == zone && r.IceCreamDemand.AreaId == area && r.IceCreamDemand.DateTime >= fromDate && r.IceCreamDemand.DateTime <= toDate).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.GstPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().GstPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.IceCreamDemand.Date,
                    DateTime = s.IceCreamDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.IceCreamProduct.RetailerPriceB * s.Demand,
                    VatPercentage = s.GstPercentage,
                    VatAmount = (s.GstPercentage * (s.IceCreamProduct.RetailerPriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date, g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    VatPercentage = s.Key.VatPercentage,
                    Date = s.Key.Date,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;

                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();

                return View(model);
            }
        }

        #endregion;

        #region ICE CREAM PURCHASE
        public ActionResult IceCreamPurchaseReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;
                return View();
            }
        }

        public ActionResult IceCreamPurchaseReportDetail(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                // int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var salesProduct = db.IceCreamPurchaseDetails.Where(r => r.IceCreamPurchase.PartyId == PartyId && r.IceCreamPurchase.DateTime >= DateFrom && r.IceCreamPurchase.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.GstPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().GstPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.IceCreamPurchase.Date,
                    DateTime = s.IceCreamPurchase.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.IceCreamProduct.PurchasePriceB * s.Demand,
                    VatPercentage = s.GstPercentage,
                    VatAmount = (s.GstPercentage * (s.IceCreamProduct.PurchasePriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date, g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    VatPercentage = s.Key.VatPercentage,
                    Date = s.Key.Date,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;


                return View(model);

            }
        }

        public ActionResult IceCreamPurchase_PDFLink(int PartyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ProductPurchase_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, partyId = PartyId }) { FileName = "ProductPurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductPurchaseReport");
            }
        }

        [HttpGet]
        public ActionResult IceCreamPurchase_PDF(int area, DateTime fromDate, DateTime toDate, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                // int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                //var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                //var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var salesProduct = db.IceCreamPurchaseDetails.Where(r => r.IceCreamPurchase.PartyId == partyId && r.IceCreamPurchase.DateTime >= fromDate && r.IceCreamPurchase.DateTime <= toDate).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.GstPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().GstPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.IceCreamPurchase.Date,
                    DateTime = s.IceCreamPurchase.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.IceCreamProduct.PurchasePriceB * s.Demand,
                    VatPercentage = s.GstPercentage,
                    VatAmount = (s.GstPercentage * (s.IceCreamProduct.PurchasePriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date, g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    VatPercentage = s.Key.VatPercentage,
                    Date = s.Key.Date,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;


                return View(model);

            }

        }
        #endregion

        #region ICE CREAM DEMAND REPORT
        public ActionResult DailyIceCreamDemandReport()
        {
            return View();
        }

        public ActionResult DailyIceCreamDemandReportDetails(string date, int tripId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                DailyProductDemandModelView dailyProductDemandModelView = new Models.DailyProductDemandModelView();
                List<ProductDemandList> ProductDemand = new List<ProductDemandList>();

                if (tripId != 100)
                {
                    var productDemandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r => r.IceCreamDemand.DateTime == Date && r.IceCreamDemand.Trip == tripId && r.IceCreamDemand.AreaId == areaId)
                        .GroupBy(g => g.IceProductId)

                        .Select(s => new ProductDemandList
                        {
                            Hsn_Code = s.Select(o => o.IceCreamProduct.Hsn_Code).FirstOrDefault(),
                            ProductName = s.Select(o => o.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                            PackSize = s.Select(o => o.IceCreamProduct.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);
                }

                else
                {
                    var productDemandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r => r.IceCreamDemand.DateTime == Date && r.IceCreamDemand.AreaId == areaId)
                        .GroupBy(g => g.IceProductId)

                        .Select(s => new ProductDemandList
                        {
                            ProductName = s.Select(o => o.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                            PackSize = s.Select(o => o.IceCreamProduct.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);

                }
            }

        }


        public ActionResult IceCreamDemand_PDFLink(string date, int tripId)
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
        public ActionResult IceCreamDemand_PDF(DateTime Date, int Trip, int area)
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
                    var productDemandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r => r.IceCreamDemand.DateTime == Date && r.IceCreamDemand.Trip == Trip && r.IceCreamDemand.AreaId == area)
                        .GroupBy(g => g.IceProductId)

                        .Select(s => new ProductDemandList
                        {
                            Hsn_Code = s.Select(o => o.IceCreamProduct.Hsn_Code).FirstOrDefault(),
                            ProductName = s.Select(o => o.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                            PackSize = s.Select(o => o.IceCreamProduct.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);
                }

                else
                {
                    var productDemandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r => r.IceCreamDemand.DateTime == Date && r.IceCreamDemand.AreaId == area)
                        .GroupBy(g => g.IceProductId)

                        .Select(s => new ProductDemandList
                        {
                            ProductName = s.Select(o => o.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                            PackSize = s.Select(o => o.IceCreamProduct.PackSize).FirstOrDefault(),
                            PackUnit = s.Select(o => o.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                            Quantity = s.Sum(o => o.Demand) == null ? 0 : s.Sum(o => o.Demand)
                        }).ToList();
                    dailyProductDemandModelView.productDemandList = productDemandDetails;
                    return PartialView(dailyProductDemandModelView);

                }
            }
        }
        #endregion

        #region ICE CREAM DISTRIBUTION SHEET LIST
        public ActionResult IceCreamDistributionSheet()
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

        public ActionResult IceCreamDistributionList(string date, int zoneId, int routeId, int TripId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.date = date;
                ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteDescription).FirstOrDefault();
                ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == TripId).Select(s => s.TripDescription).FirstOrDefault();

                var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                long areaId = Convert.ToInt32(Session["areaid"]);
                ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();
                List<ProductWiseList> productWiseList = new List<ProductWiseList>();

                var proMstr = db.IceCreamProducts.Where(r => r.AreaId == areaId);
                var ret = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId);


                var demandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                        .Where(r => r.IceCreamDemand.AreaId == areaId && r.IceCreamDemand.DateTime == Date && r.IceCreamDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.TripId == TripId && r.IceCreamDemand.Retailer_MSTR.ProductRoute == routeId && r.Demand != 0)

                        .GroupBy(q => new { reId = q.IceCreamDemand.RetailerId, pId = q.IceCreamProduct.Id })
                        .Select(s => new ProductDistributionList
                        {
                            DsrPossition = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DsrPosition,
                            RetailerId = s.Key.reId,
                            ProductId = s.Key.pId,
                            ProductName = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().IceCreamType_MSTR.Icecream_Type,
                            PackSize = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize,
                            PackUnit = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackUnit_MSTR.Description,
                            Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(d => d.Demand),
                            RetailerName = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerName,
                            RetailerAddress = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Address,
                            RetailerCode = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerCode,
                            SerialNo = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().SerialNo,
                            Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Gst),
                        }).OrderBy(o => o.DsrPossition);

                var x = demandDetails.ToList();

                foreach (var dd in x)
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
                    nd.SerialNo = dd.SerialNo;
                    nd.RetailerCodeInt = Convert.ToInt64(dd.RetailerCode);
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


        public ActionResult IceCreamDistribution_PDFLink(string date, int zoneId, int routeId, int TripId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            long areaId = Convert.ToInt32(Session["areaid"]);
            // int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("IceCreamDistribution_PDF", new { zone = zoneId, fromDate = DateFrom, route = routeId, trip = TripId, area = areaId }) { FileName = "IceCreamDistribution.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductDistributionSheet");
            }
        }

        [HttpGet]
        public ActionResult IceCreamDistribution_PDF(int zone, DateTime fromDate, int route, int trip, int finYear, int area)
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

                    var proMstr = db.IceCreamProducts.Where(r => r.AreaId == area);
                    var ret = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zone);

                    var demandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                            .Where(r => r.IceCreamDemand.AreaId == area && r.IceCreamDemand.DateTime == fromDate && r.IceCreamDemand.Retailer_MSTR.Zone_MSTR.Id == zone && r.TripId == trip && r.IceCreamDemand.Retailer_MSTR.ProductRoute == route)
                            .GroupBy(q => new { reId = q.IceCreamDemand.Retailer_MSTR.Id, pId = q.IceCreamDemand.Id })
                            .Select(s => new ProductDistributionList
                            {
                                DsrPossition = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DsrPosition,
                                RetailerId = s.Key.reId,
                                ProductId = s.Key.pId,
                                ProductName = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().IceCreamType_MSTR.Icecream_Type,
                                PackSize = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize,
                                PackUnit = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackUnit_MSTR.Description,
                                Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(d => d.Demand),
                                RetailerName = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerName,
                                RetailerAddress = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().Address,
                                RetailerCode = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().RetailerCode,
                                SerialNo = ret.Where(r => r.Id == s.Key.reId).FirstOrDefault().SerialNo,
                                Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Gst),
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



        public ActionResult IceCreamDistribution_SlipLink(string date, int zoneId, int routeId, int TripId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            long areaId = Convert.ToInt32(Session["areaid"]);
            //  int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("IceCreamDistribution_SLIP", new { zone = zoneId, fromDate = DateFrom, route = routeId, trip = TripId, area = areaId }) { FileName = "IceCreamDistributionSlip.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductDistributionSheet");
            }
        }

        [HttpGet]
        public ActionResult IceCreamDistribution_SLIP(int zone, DateTime fromDate, int route, int trip, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.date = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                ViewBag.route = db.Route_MSTR.Where(r => r.Id == route).Select(s => s.RouteDescription).FirstOrDefault();
                ViewBag.trip = db.Trip_MSTR.Where(r => r.Id == trip).Select(s => s.TripDescription).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var proMstr = db.IceCreamProducts.Where(r => r.AreaId == area);
                var retDetails = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zone);
                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();

                var demandDetails1 = db.IceCreamDemandDetails.Include("IceCreamDemand")//.Include("Product_MSTR")
                        .Where(r => r.IceCreamDemand.AreaId == area && r.IceCreamDemand.DateTime == fromDate && r.IceCreamDemand.Retailer_MSTR.Zone_MSTR.Id == zone && r.TripId == trip && r.IceCreamDemand.Retailer_MSTR.ProductRoute == route)
                        .GroupBy(q => new { reId = q.IceCreamDemand.Retailer_MSTR.Id, pId = q.IceCreamProduct.Id });


                var demandDetails = demandDetails1
                        .Select(s => new ProductDistributionList
                        {
                            DsrPossition = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().DsrPosition,
                            RetailerId = s.Key.reId,
                            ProductId = s.Key.pId,
                            ProductName = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().IceCreamType_MSTR.Icecream_Type,
                            PackSize = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackSize,
                            PackUnit = proMstr.Where(r => r.Id == s.Key.pId).FirstOrDefault().PackUnit_MSTR.Description,
                            Quantity = s.Sum(d => d.Demand) == null ? 0 : s.Sum(d => d.Demand),
                            RetailerName = retDetails.Where(r => r.Id == s.FirstOrDefault().IceCreamDemand.RetailerId).FirstOrDefault().RetailerName,
                            RetailerAddress = retDetails.Where(r => r.Id == s.FirstOrDefault().IceCreamDemand.RetailerId).FirstOrDefault().Address,
                            RetailerCode = retDetails.Where(r => r.Id == s.FirstOrDefault().IceCreamDemand.RetailerId).FirstOrDefault().RetailerCode,
                            Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Gst),
                            // TotalAmount = s.Select(o => o.ProductDemand.TotalDemand).FirstOrDefault() + s.Select(o => o.ProductDemand.Vat).FirstOrDefault()
                        });
                //var y = demandDetails.ToList();

                var retlist = demandDetails.Select(d => new MilkDistributionList { RetailerId = d.RetailerId });

                List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId }).ToList();

                ViewBag.ZRT = zrt;
                var x = demandDetails.OrderBy(r => r.RetailerId).ToList();
                model.productDistributionList = demandDetails.OrderBy(r => r.RetailerId).ToList();

                // scope.Complete();
                return PartialView(model);

                //   }
            }

        }
        #endregion

        #region RETAILER ICE CREAM SALES REPORT
        public ActionResult RetailerIceCreamSalesReport()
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
                return View();
            }

        }

        public ActionResult IceCreamSalesReportDetails(string dateFrom, string dateTo, int zoneId, int routeId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                long areaId = Convert.ToInt32(Session["areaid"]);
                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();


                var demandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                        .Where(r => r.IceCreamDemand.AreaId == areaId && r.IceCreamDemand.DateTime >= DateFrom && r.IceCreamDemand.DateTime <= DateTo && r.IceCreamDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.IceCreamDemand.Retailer_MSTR.ProductRoute == routeId)
                    //.GroupBy(q => new { reId = q.ProductDemand.Retailer_MSTR.Id, pId = q.Product_MSTR.Id })
                        .Select(s => new ProductDistributionList
                        {
                            Date = s.IceCreamDemand.Date,
                            RetailerId = s.IceCreamDemand.RetailerId,
                            ProductId = s.IceProductId,
                            ProductName = s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type,
                            PackSize = s.IceCreamProduct.PackSize,
                            PackUnit = s.IceCreamProduct.PackUnit_MSTR.Description,
                            Quantity = s.Demand == null ? 0 : s.Demand,
                            RetailerName = s.IceCreamDemand.Retailer_MSTR.RetailerCode + " " + s.IceCreamDemand.Retailer_MSTR.RetailerName,
                            //Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                            //TotalAmount = s.Select(o => o.ProductDemand.TotalDemand).FirstOrDefault() + s.Select(o => o.ProductDemand.Vat).FirstOrDefault()
                        }).OrderBy(m => m.RetailerId).ToList();

                //var retlist = demandDetails.Select(d => new MilkDistributionList { RetailerId = d.RetailerId }).ToList();

                //List<MilkDistributionList> zrt = retlist.GroupBy(d => new { d.RetailerId }).Select(d => new MilkDistributionList { RetailerId = d.Key.RetailerId }).ToList();

                //ViewBag.ZRT = zrt;
                model.productDistributionList = demandDetails;


                return PartialView(model);

            }

        }

        public ActionResult RetailerIceCreamSales_PDFLink(string dateFrom, string dateTo, int zoneId, int routeId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            //int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerIceCreamSales_PDF", new { dateFrom = dateFrom, dateTo = dateTo, zoneId = zoneId, routeId = routeId, areaId = areaId }) { FileName = "RetailerIceCreamSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductSalesReport");
            }
        }

        [HttpGet]
        public ActionResult RetailerIceCreamSales_PDF(string dateFrom, string dateTo, int zoneId, int routeId, int areaId)
        {
            ViewBag.dateFrom = dateFrom;
            ViewBag.dateTo = dateTo;

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.route = db.Route_MSTR.Where(r => r.Id == routeId).Select(s => s.RouteDescription).FirstOrDefault();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();


                var demandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand")//.Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                     .Where(r => r.IceCreamDemand.AreaId == areaId && r.IceCreamDemand.DateTime >= DateFrom && r.IceCreamDemand.DateTime <= DateTo && r.IceCreamDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.IceCreamDemand.Retailer_MSTR.ProductRoute == routeId)
                    //.GroupBy(q => new { reId = q.ProductDemand.Retailer_MSTR.Id, pId = q.Product_MSTR.Id })
                     .Select(s => new ProductDistributionList
                     {
                         Date = s.IceCreamDemand.Date,
                         RetailerId = s.IceCreamDemand.RetailerId,
                         ProductId = s.IceProductId,
                         ProductName = s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type,
                         PackSize = s.IceCreamProduct.PackSize,
                         PackUnit = s.IceCreamProduct.PackUnit_MSTR.Description,
                         Quantity = s.Demand == null ? 0 : s.Demand,
                         RetailerName = s.IceCreamDemand.Retailer_MSTR.RetailerCode + " " + s.IceCreamDemand.Retailer_MSTR.RetailerName,
                         //Amount = s.Sum(o => o.Amount) + s.Sum(o => o.Vat),
                         //TotalAmount = s.Select(o => o.ProductDemand.TotalDemand).FirstOrDefault() + s.Select(o => o.ProductDemand.Vat).FirstOrDefault()
                     }).OrderBy(m => m.RetailerId).ToList();


                model.productDistributionList = demandDetails;


                return PartialView(model);

            }

        }
        #endregion

        #region ICE CREAM STOCK REPORT
        public ActionResult IceCreamStock()
        {
            return View();
        }

        public ActionResult IceCreamStockReportDetail(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                StockReportModelView model = new StockReportModelView();

                //=================================ICE CREAM STOCK=================================
                List<StockReportIceCream> getIceCreamStockOpening = GetIceCreamOpening(dateFrom, fYear, areaId);

                List<StockReportIceCream> getIceCreamPur = GetIceCreamPurchase(dateFrom, dateTo, fYear, areaId);

                List<StockReportIceCream> getIceCreamSal = GetIceCreamSales(dateFrom, dateTo, fYear, areaId);

                List<StockReportIceCream> concatListIceCream = getIceCreamStockOpening.Concat(getIceCreamPur)
                  .Concat(getIceCreamSal).ToList();





                var finalIceCream = concatListIceCream.GroupBy(g => new { g.ProductId }).Select(s => new StockReportIceCream
                {
                    ProductId = s.Key.ProductId,
                    ProductName = s.Select(o => o.ProductName).FirstOrDefault(),
                    PackSize = s.Select(o => o.PackSize).FirstOrDefault(),
                    UnitDesciption = s.Select(o => o.UnitDesciption).FirstOrDefault(),
                    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                    Purchase = s.Sum(q => q.Purchase) ?? 0,
                    Sales = s.Sum(q => q.Sales) ?? 0,
                    //ClosingStock = s.Sum(q => q.ClosingStock)
                    ClosingStock = (s.Sum(q => q.OpeningStock) + s.Sum(q => q.Purchase)) - s.Sum(q => q.Sales) ?? 0
                }).ToList();

                model.listStockReportIceCream = finalIceCream;
          
                return PartialView(model);
            }
        }

        private List<StockReportIceCream> GetIceCreamOpening(string dateFrom, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getOpening = db.IceCreamOpeningStocks.Where(row =>
                  row.AreaId == areaId
                    // && row.FYearId == fYear
                  ).GroupBy(g => g.IceCreamId).Select(s => new StockReportIceCream
                  {
                      ActualOpStock = s.Sum(q => q.OpeningStock) == null ? 0 : s.Sum(q => q.OpeningStock),
                      ProductId = s.Key,
                      ProductName = s.Select(g => g.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                      PackSize = s.Select(g => g.IceCreamProduct.PackSize).FirstOrDefault(),
                      UnitDesciption = s.Select(g => g.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                      DsrNo = s.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),

                  }).ToList();


                var getProPurchaseOp = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(row =>
                    row.IceCreamPurchase.AreaId == areaId
                        // && row.ProductPurchase.FyId == fYear
                    && (row.IceCreamPurchase.DateTime < DateFrom)).GroupBy(g => g.IceProductId).Select(s => new StockReportIceCream
                    {
                        PurQuan = s.Sum(q => q.Demand),
                        ProductId = s.Key,
                        ProductName = s.Select(g => g.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                        PackSize = s.Select(g => g.IceCreamProduct.PackSize).FirstOrDefault(),
                        UnitDesciption = s.Select(g => g.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                        DsrNo = s.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                    }).ToList();

                var getProSaleOp = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(row =>
                        row.IceCreamDemand.AreaId == areaId
                            //  && row.ProductDemand.FyId == fYear
                        && (row.IceCreamDemand.DateTime < DateFrom)).GroupBy(g => g.IceProductId).Select(s => new StockReportIceCream
                        {
                            SaleQuan = s.Sum(q => q.Demand),
                            ProductId = s.Key,
                            ProductName = s.Select(g => g.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                            PackSize = s.Select(g => g.IceCreamProduct.PackSize).FirstOrDefault(),
                            UnitDesciption = s.Select(g => g.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                            DsrNo = s.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                        }).ToList();

                var finalClosing = getProPurchaseOp.Concat(getProSaleOp).Concat(getOpening).ToList();

                var final = finalClosing.GroupBy(g => new { g.ProductId, g.ProductName, g.PackSize, g.UnitDesciption }).Select(s => new StockReportIceCream
                {
                    ProductId = s.Key.ProductId,
                    ProductName = s.Key.ProductName,
                    PackSize = s.Key.PackSize,
                    UnitDesciption = s.Key.UnitDesciption,
                    OpeningStock = (s.Sum(p => p.ActualOpStock) + s.Sum(p => p.PurQuan)) - s.Sum(p => p.SaleQuan) ?? 0,
                    DsrNo = s.Select(g => g.DsrNo).FirstOrDefault(),
                }).OrderBy(r => r.DsrNo).ToList();

                return final;
            }

        }
        private List<StockReportIceCream> GetIceCreamPurchase(string dateFrom, string dateTo, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPur = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(row =>
                                                  row.IceCreamPurchase.AreaId == areaId
                                                      // && row.ProductPurchase.FyId == fYear
                                               && (row.IceCreamPurchase.DateTime >= DateFrom)
                                               && (row.IceCreamPurchase.DateTime <= DateTo)
                                               ).GroupBy(g => g.IceProductId)
                                .Select(q =>
                                    new StockReportIceCream
                                    {
                                        ProductId = q.Key,
                                        ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                        PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                        Purchase = q.Sum(s => s.Demand),
                                        DsrNo = q.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                                    }).OrderBy(o => o.DsrNo).ToList();
                return getProPur;
            }

        }

        private List<StockReportIceCream> GetIceCreamSales(string dateFrom, string dateTo, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPur = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(row =>
                                                  row.IceCreamDemand.AreaId == areaId
                                                      //  && row.ProductDemand.FyId == fYear
                                               && (row.IceCreamDemand.DateTime >= DateFrom)
                                               && (row.IceCreamDemand.DateTime <= DateTo)
                                               ).GroupBy(g => g.IceProductId)
                                .Select(q =>
                                    new StockReportIceCream
                                    {
                                        ProductId = q.Key,
                                        ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                        PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                        Sales = q.Sum(s => s.Demand),
                                        DsrNo = q.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                                    }).OrderBy(o => o.DsrNo).ToList();
                return getProPur;
            }

        }


        public ActionResult Stock_PDFLink(string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("Stock_PDF", new { DateFrom = DateFrom, DateTo = DateTo, finYear = fYear, area = areaId }) { FileName = "stock.pdf" };
            }
            catch
            {
                return RedirectToAction("MilkProductStockReport");
            }
        }

        [HttpGet]
        public ActionResult Stock_PDF(DateTime DateFrom, DateTime DateTo, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.dateFrom = DateFrom.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateTo = DateTo.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var dateFrom = DateFrom.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTo.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                StockReportModelView model = new StockReportModelView();

                List<StockReportIceCream> getIceCreamStockOpening = GetIceCreamOpening(dateFrom, finYear, area);

                List<StockReportIceCream> getIceCreamPur = GetIceCreamPurchase(dateFrom, dateTo, finYear, area);

                List<StockReportIceCream> getIceCreamSal = GetIceCreamSales(dateFrom, dateTo, finYear, area);

                List<StockReportIceCream> concatListIceCream = getIceCreamStockOpening.Concat(getIceCreamPur)
                  .Concat(getIceCreamSal).ToList();





                var finalIceCream = concatListIceCream.GroupBy(g => new { g.ProductId }).Select(s => new StockReportIceCream
                {
                    ProductId = s.Key.ProductId,
                    ProductName = s.Select(o => o.ProductName).FirstOrDefault(),
                    PackSize = s.Select(o => o.PackSize).FirstOrDefault(),
                    UnitDesciption = s.Select(o => o.UnitDesciption).FirstOrDefault(),
                    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                    Purchase = s.Sum(q => q.Purchase) ?? 0,
                    Sales = s.Sum(q => q.Sales) ?? 0,
                    //ClosingStock = s.Sum(q => q.ClosingStock)
                    ClosingStock = (s.Sum(q => q.OpeningStock) + s.Sum(q => q.Purchase)) - s.Sum(q => q.Sales) ?? 0
                }).ToList();

                model.listStockReportIceCream = finalIceCream;
           

             
                return PartialView(model);
            }

        }
        #endregion

        #region Retailer Ice Cream Balance
        public ActionResult RetailerIceCreamBalanceReport()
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
        public ActionResult GetRetailerIceBalanceDetails(int zoneId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();

                var totalRetailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true && r.ZoneCode == zoneId).ToList();

                var getRegSearchDtlsList = totalRetailer.Select(r => new
                {

                    RetailerId = r.Id,
                    RetailerCode = r.RetailerCode,
                    RetailerName = r.RetailerName,
                    RetailerAddress = r.Address,
                    Zone = r.Zone_MSTR.Zone,
                    IceAmoOnly = r.IceCreamDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                    IceAmoVat = r.IceCreamDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalGST) ?? 0,
                    IceDepo = r.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0,


                    getProductPurchaseAmount = r.IceCreamDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime >= DateFrom)
                            && (row.DateTime <= DateTo)
                            ).Select(q => new
                            {
                                Date = q.Date,
                                ProductAmount = (q.TotalDemand + q.TotalGST) ?? 0,
                                DepositeAmount = q.Deposite ?? 0
                            }),

                }).ToList();



                ListParty = getRegSearchDtlsList.Select(s => new RetailerLedgerList
                {
                    RetailerCode = s.RetailerCode,
                    RetailerName = s.RetailerName,
                    RetailerAddress = s.RetailerAddress == null ? "NA" : s.RetailerAddress,
                    OpeningBalance = (s.IceDepo - (s.IceAmoOnly + s.IceAmoVat)),
                    ProductAmount = s.getProductPurchaseAmount.Sum(g => g.ProductAmount),
                    DepositeAmount = s.getProductPurchaseAmount.Sum(g => g.DepositeAmount),

                }).ToList();

                model.ClosingBalanceFinal = (ListParty.Sum(s => s.DepositeAmount) + ListParty.Sum(s => s.OpeningBalance)) - (ListParty.Sum(s => s.ProductAmount));
                model.retailerLedgerList = ListParty;

                return View(model);
            }
        }

        public ActionResult RetailerIceCreamBalance_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerIceCreamBalance_PDF", new { zone = zoneId, fromDate = dateFrom, toDate = dateTo, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("RetailerIceCreamBalanceReport");
            }
        }

        [HttpGet]
        public ActionResult RetailerIceCreamBalance_PDF(int zone, string fromDate, string toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = fromDate;
                ViewBag.dateTo = toDate;
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();


                var getRegSearchDtlsList = db.Retailer_MSTR
                                     .Where(
                                             row => row.AreaId == area
                                                 && row.IsActive == true
                                                 && (row.ZoneCode == zone)
                                        )
                                         .Select(r => new
                                         {

                                             RetailerId = r.Id,
                                             RetailerCode = r.RetailerCode,
                                             RetailerName = r.RetailerName,
                                             RetailerAddress = r.Address,
                                             Zone = r.Zone_MSTR.Zone,
                                           //  OpeningBalance = r.RetailerOpeningBalances.Where(s => s.RetailerId == r.Id && s.AreaId == area).Select(o => o.OpeningBalance).FirstOrDefault() ?? 0,
                                           //  MilkPurAmo = r.MilkDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                                             IceAmoOnly = r.IceCreamDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                                             IceAmoVat = r.IceCreamDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalGST) ?? 0,
                                           //  milkDepo = r.MilkDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0,
                                             IceDepo = r.IceCreamDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0,
                                             // depoAmo = r.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.FyId == fYear && row.PartyId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0,
                                           //  penalAmo = r.RetailerDiscounts.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0,

                                             //getMilkPurchaseAmont = r.MilkDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime >= DateFrom)
                                             //   && (row.DateTime <= DateTo)
                                             //   ).Select(q => new
                                             //   {
                                             //       Date = q.Date,
                                             //       MilkAmount = q.TotalDemand ?? 0,
                                             //       DepositeAmount = q.Deposite ?? 0
                                             //   }),

                                             getProductPurchaseAmount = r.IceCreamDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime >= DateFrom)
                                                     && (row.DateTime <= DateTo)
                                                     ).Select(q => new
                                                     {
                                                         Date = q.Date,
                                                         ProductAmount = (q.TotalDemand + q.TotalGST) ?? 0,
                                                         DepositeAmount = q.Deposite ?? 0
                                                     }),


                                             //getPenAmo = r.RetailerDiscounts.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime >= DateFrom) && (row.DateTime <= DateTo)
                                             //          ).Select(q => new
                                             //          {
                                             //              Date = q.Date,
                                             //              DiscountAmount = q.DiscountAmount ?? 0
                                             //          }),


                                         }).ToList();



                ListParty = getRegSearchDtlsList.Select(s => new RetailerLedgerList
                {
                    RetailerCode = s.RetailerCode,
                    RetailerName = s.RetailerName,
                    RetailerAddress = s.RetailerAddress == null ? "NA" : s.RetailerAddress,
                    OpeningBalance = s.IceDepo - ( s.IceAmoOnly + s.IceAmoVat),
                  //  MilkAmount = s.getMilkPurchaseAmont.Sum(g => g.MilkAmount),
                    ProductAmount = s.getProductPurchaseAmount.Sum(g => g.ProductAmount),
                    DepositeAmount = s.getProductPurchaseAmount.Sum(g => g.DepositeAmount) ,
                    //PenaltyAmount = s.getPenAmo.Sum(g => g.DiscountAmount),

                }).ToList();

                model.ClosingBalanceFinal = (ListParty.Sum(s => s.DepositeAmount) + ListParty.Sum(s => s.OpeningBalance))  + ListParty.Sum(s => s.ProductAmount);

                model.retailerLedgerList = ListParty;

                return View(model);
            }

        }
        #endregion

        #region DATE WISE ICE CREAM CASH COLLECTION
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

                //var milkDeposite = db.MilkDemands
                //    .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                //    .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                //    .Select(s => new MilkDemandList
                //    {
                //        zoneName = s.Key.Zone,
                //        DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //        Date = s.Key.Date,
                //        dateTime = s.Key.DateTime,
                //    }).OrderBy(o => o.dateTime).ToList();

                var productDeposite = db.IceCreamDemands
                       .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                       .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                       .Select(s => new MilkDemandList
                       {
                           zoneName = s.Key.Zone,
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                           Date = s.Key.Date,
                           dateTime = s.Key.DateTime,
                       }).OrderBy(o => o.dateTime).ToList();
                var depositeDetails = productDeposite.OrderBy(o => o.Date).ToList();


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
                //var milkDeposite = db.MilkDemands
                //            .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                //            .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                //            .Select(s => new MilkDemandList
                //            {
                //                zoneName = s.Key.Zone,
                //                DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //                Date = s.Key.Date,
                //                dateTime = s.Key.DateTime,
                //            }).OrderBy(o => o.dateTime).ToList();

                var productDeposite = db.IceCreamDemands
                       .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                       .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.Date, q.DateTime })
                       .Select(s => new MilkDemandList
                       {
                           zoneName = s.Key.Zone,
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                           Date = s.Key.Date,
                           dateTime = s.Key.DateTime,
                       }).OrderBy(o => o.dateTime).ToList();
                var depositeDetails = productDeposite.OrderBy(o => o.Date).ToList();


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
        #endregion

        #region BankWiseCashCollection
        public ActionResult BankWiseCashSummary()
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

        public ActionResult BankWiseCashSummaryDetails(string dateFrom, string dateTo, long? zoneId)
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
                ///var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                //var milkDeposite = db.MilkDemands
                //      .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Retailer_MSTR.ZoneCode == zoneId)
                //      .GroupBy(q => new { q.BankId })
                //      .Select(s => new MilkDemandList
                //      {
                //          dateFrom = dateFrom,
                //          dateTo = dateTo,
                //          BankId = s.Key.BankId,
                //          BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                //          DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //      }).ToList();

                var productDeposite = db.IceCreamDemands
                       .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Retailer_MSTR.ZoneCode == zoneId)
                       .GroupBy(q => new { q.BankId })
                       .Select(s => new MilkDemandList
                       {
                           dateFrom = dateFrom,
                           dateTo = dateTo,
                           BankId = s.Key.BankId,
                           BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                       }).ToList();

                var depositeDetails = productDeposite.ToList();
                var final = depositeDetails.GroupBy(r => r.BankId).Select(s => new MilkDemandList
                {
                    dateFrom = dateFrom,
                    dateTo = dateTo,
                    BankId = s.Key,
                    BankName = s.Select(q => q.BankName).FirstOrDefault(),
                    Address = s.Select(o => o.Address).FirstOrDefault(),
                    ZoneId = zoneId,
                    DepositeAmount = s.Sum(o => o.DepositeAmount)
                }).ToList();
                model.milkDemandList = final;
                return PartialView(model);
            }

        }


        public ActionResult BankWiseRetailerCashDetails(string dateFrom, string dateTo, int bankId, int zoneId)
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
                ///var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                //var milkDeposite = db.MilkDemands
                //      .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId && r.Retailer_MSTR.ZoneCode == zoneId)

                //      .Select(s => new MilkDemandList
                //      {
                //          RetailerCode = s.Retailer_MSTR.RetailerCode,
                //          Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                //          DepositeAmount = s.Deposite,
                //          zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                //          ZoneId = s.Retailer_MSTR.ZoneCode
                //      }).ToList();

                var productDeposite = db.IceCreamDemands
                       .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId && r.Retailer_MSTR.ZoneCode == zoneId)

                       .Select(s => new MilkDemandList
                       {
                           RetailerCode = s.Retailer_MSTR.RetailerCode,
                           Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                           DepositeAmount = s.Deposite,
                           zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                           ZoneId = s.Retailer_MSTR.ZoneCode
                       }).ToList();

                var depositeDetails = productDeposite.ToList();
                var final = depositeDetails.GroupBy(r => r.RetailerCode).Select(s => new MilkDemandList
                {
                    dateFrom = dateFrom,
                    dateTo = dateTo,
                    BankId = bankId,
                    RetailerCode = s.Key,
                    Address = s.Select(o => o.Address).FirstOrDefault(),
                    DepositeAmount = s.Sum(o => o.DepositeAmount),
                    zoneName = s.FirstOrDefault().zoneName,
                    ZoneId = s.FirstOrDefault().ZoneId,
                }).OrderBy(c => c.ZoneId).ToList();

                model.milkDemandList = final;
                return PartialView(model);
            }

        }
        public ActionResult BankWiseCashSummary_PDFLink(string fromDate, string toDate)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            try
            {
                return new ActionAsPdf("BankWiseCashSummary_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo }) { FileName = "BankWiseCashSummary.pdf" };
            }
            catch
            {
                return RedirectToAction("BankWiseCashSummary");
            }
        }

        [HttpGet]
        public ActionResult BankWiseCashSummary_PDF(int area, DateTime fromDate, DateTime toDate, long? zoneId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
            ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ///var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                //var milkDeposite = db.MilkDemands
                //      .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate && r.Retailer_MSTR.ZoneCode == zoneId)
                //      .GroupBy(q => new { q.BankId })
                //      .Select(s => new MilkDemandList
                //      {
                //          BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                //          DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //      }).ToList();

                var productDeposite = db.IceCreamDemands
                       .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate && r.Retailer_MSTR.ZoneCode == zoneId)
                       .GroupBy(q => new { q.BankId })
                       .Select(s => new MilkDemandList
                       {
                           BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                       }).ToList();

                var depositeDetails = productDeposite.ToList();
                model.milkDemandList = depositeDetails;
                return PartialView(model);
            }

        }

        public ActionResult BankWiseRetailerCashDetails_PDFLink(string fromDate, string toDate, int bankId)
        {

            long areaId = Convert.ToInt32(Session["areaid"]);
            try
            {
                return new ActionAsPdf("BankWiseRetailerCashDetails_PDF", new { area = areaId, fromDate = fromDate, toDate = toDate, bankId = bankId }) { FileName = "BankWiseCashSummary.pdf" };
            }
            catch
            {
                return RedirectToAction("BankWiseCashSummary");
            }
        }

        [HttpGet]
        public ActionResult BankWiseRetailerCashDetails_PDF(int area, string fromDate, string toDate, int bankId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            ViewBag.dateFrom = fromDate;
            ViewBag.dateTo = toDate;

            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();

            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.bank = db.Bank_MSTR.Where(r => r.Id == bankId).Select(s => s.Name).FirstOrDefault();
                ///var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                //var milkDeposite = db.MilkDemands
                //      .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId)

                //      .Select(s => new MilkDemandList
                //      {
                //          RetailerCode = s.Retailer_MSTR.RetailerCode,
                //          Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                //          DepositeAmount = s.Deposite,
                //          zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                //          ZoneId = s.Retailer_MSTR.ZoneCode
                //      }).ToList();

                var productDeposite = db.IceCreamDemands
                       .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId)

                       .Select(s => new MilkDemandList
                       {
                           RetailerCode = s.Retailer_MSTR.RetailerCode,
                           Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                           DepositeAmount = s.Deposite,
                           zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                           ZoneId = s.Retailer_MSTR.ZoneCode
                       }).ToList();

                var depositeDetails = productDeposite.ToList();
                var final = depositeDetails.GroupBy(r => r.RetailerCode).Select(s => new MilkDemandList
                {
                    dateFrom = fromDate,
                    dateTo = toDate,
                    BankId = bankId,
                    RetailerCode = s.Key,
                    Address = s.Select(o => o.Address).FirstOrDefault(),
                    DepositeAmount = s.Sum(o => o.DepositeAmount),
                    zoneName = s.FirstOrDefault().zoneName,
                    ZoneId = s.FirstOrDefault().ZoneId,
                }).OrderBy(c => c.ZoneId).ToList();

                model.milkDemandList = final;
                return PartialView(model);
            }

        }
        #endregion

    }
}
