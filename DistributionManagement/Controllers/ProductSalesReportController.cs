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
    public class ProductSalesReportController : Controller
    {
        //
        // GET: /ProductSalesReport/

        #region  PRODUCT SALES
        public ActionResult ProductSalesReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                List<SalesProductList> List = new List<SalesProductList>();

                var Product = db.Product_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).ToList();
                foreach (var item in Product)
                {
                    List.Add(new SalesProductList
                    {
                        Value = item.Id,
                        Text = item.BasicProduct_MSTR.ProductName + "-" + item.PackSize + " " + item.PackUnit_MSTR.Description + "( HSN Code-" + item.Hsn_Code + ")"

                    });
                }

                ViewBag.product = List;
                return View();
            }
        }

        public ActionResult ProductSalesReportDetail(int ProductId, string dateFrom, string dateTo)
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

                var salesDetails = db.ProductDemandDetails.Include("ProductDemand").Where(r =>
                    r.ProductId == ProductId &&
                    r.ProductDemand.AreaId == areaId &&
                        //   r.ProductDemand.FyId == fYear &&
                    r.ProductDemand.DateTime >= DateFrom &&
                    r.ProductDemand.DateTime <= DateTo).Select(s => new ProductSalesList
                    {
                        Date = s.ProductDemand.Date,
                        RetailerName = s.ProductDemand.Retailer_MSTR.RetailerCode + " " + s.ProductDemand.Retailer_MSTR.RetailerName,
                        Quantity = s.Demand == null ? 0 : s.Demand,
                        Amount = (s.Amount == null ? 0 : s.Amount) + (s.Vat == null ? 0 : s.Vat)
                    }).ToList();
                model.Quantity = salesDetails.Sum(s => s.Quantity) == null ? 0 : salesDetails.Sum(s => s.Quantity);
                model.TotalAmount = salesDetails.Sum(s => s.Amount);
                model.productSalesList = salesDetails;
                return View(model);

            }
        }

        public ActionResult ProductSales_PDFLink(int ProductId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ProductSales_PDF", new { productId = ProductId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, area = areaId }) { FileName = "ProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductSalesReport");
            }
        }

        [HttpGet]
        public ActionResult ProductSales_PDF(int productId, DateTime fromDate, DateTime toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var product = db.Product_MSTR.ToList();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.Product = product.Where(r => r.Id == productId).Select(s => s.BasicProduct_MSTR.ProductName).FirstOrDefault() + " " + product.Where(r => r.Id == productId).Select(s => s.PackSize).FirstOrDefault() + " " + product.Where(s => s.Id == productId).Select(s => s.PackUnit_MSTR.Description).FirstOrDefault();
                ProductSalesModelView model = new ProductSalesModelView();
                List<ProductSalesList> modelList = new List<ProductSalesList>();
                var salesDetails = db.ProductDemandDetails.Include("ProductDemand").Where(r =>
                    r.ProductId == productId &&
                    r.ProductDemand.AreaId == area &&
                        // r.ProductDemand.FyId == finYear &&
                    r.ProductDemand.DateTime >= fromDate &&
                    r.ProductDemand.DateTime <= toDate).Select(s => new ProductSalesList
                    {
                        Date = s.ProductDemand.Date,
                        RetailerName = s.ProductDemand.Retailer_MSTR.RetailerCode + " " + s.ProductDemand.Retailer_MSTR.RetailerName,
                        Quantity = s.Demand == null ? 0 : s.Demand,
                        Amount = (s.Amount == null ? 0 : s.Amount) + (s.Vat == null ? 0 : s.Vat)
                    }).ToList();
                model.Quantity = salesDetails.Sum(s => s.Quantity) == null ? 0 : salesDetails.Sum(s => s.Quantity);
                model.TotalAmount = salesDetails.Sum(s => s.Amount);
                model.productSalesList = salesDetails;
                return View(model);
            }
        }

        #endregion

        #region ZONE WISE PRODUCT SALES
        public ActionResult ZoneWiseProductSalesReport()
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

        public ActionResult ZoneWiseProductSalesReportAll(int zoneId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var salesProduct = db.ProductDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ZoneCode == zoneId && r.ProductDemand.AreaId == areaId && r.ProductDemand.FyId == fYear && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductDemand.Date,
                    DateTime = s.ProductDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,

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


        public ActionResult ZoneWiseProductSalesReportDetail(int zoneId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                //var productPurchase = db.ProductDemands.Where(r => r.Retailer_MSTR.ZoneCode == zoneId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var productPurchase = db.ProductDemands.Where(r => r.Retailer_MSTR.ZoneCode == zoneId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date).ToList();

                var purDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ZoneCode == zoneId && r.ProductDemand.AreaId == areaId && r.ProductDemand.FyId == fYear && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo).ToList();

                //foreach (var item in productPurchase)
                //{
                //    var r1 = new ZoneProductSalesList();
                //    r1.Date = item.Date;
                //    r1.InvoiceNo = item.MrNo;
                //    r1.GrossAmount = (item.TotalDemand == null ? 0 : item.TotalDemand) + (item.Vat == null ? 0 : item.Vat);
                //    var details = purDetails.Where(r => r.ProductDemandId == item.Id).ToList();
                //    r1.ExemptedAmount = details.Where(r => r.Vat == 0).Sum(s => s.Amount);
                //    r1.FiveAmount = details.Where(r => r.VatPercentage == 5).Sum(s => s.Amount);
                //    r1.FiveVat = details.Where(r => r.VatPercentage == 5).Sum(s => s.Vat);
                //    r1.ThirteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Amount);
                //    r1.ThirteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Vat);
                //    modelList.Add(r1);
                //}

                foreach (var item in productPurchase)
                {
                    var r1 = new ZoneProductSalesList();
                    decimal? exeAmo = 0;
                    decimal? fiAmo = 0;
                    decimal? fiVat = 0;
                    decimal? thrAmo = 0;
                    decimal? thrVat = 0;
                    decimal? frtAmo = 0;
                    decimal? frtVat = 0;

                    r1.Date = item.Select(s => s.Date).FirstOrDefault();
                    // r1.InvoiceNo = item.MrNo;
                    r1.GrossAmount = (item.Sum(s => s.TotalDemand) == null ? 0 : item.Sum(s => s.TotalDemand)) + (item.Sum(s => s.Vat) == null ? 0 : item.Sum(s => s.Vat));

                    foreach (var item1 in item)
                    {
                        var details = purDetails.Where(r => r.ProductDemandId == item1.Id).ToList();
                        exeAmo = exeAmo + details.Where(r => r.Vat == 0).Sum(s => s.Amount);
                        fiAmo = fiAmo + details.Where(r => r.VatPercentage == 5).Sum(s => s.Amount);
                        fiVat = fiVat + details.Where(r => r.VatPercentage == 5).Sum(s => s.Vat);
                        thrAmo = thrAmo + details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Amount);
                        thrVat = thrVat + details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Vat);
                        frtAmo = frtAmo + details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Amount);
                        frtVat = frtVat + details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Vat);
                    }
                    r1.ExemptedAmount = exeAmo;
                    r1.FiveAmount = fiAmo;
                    r1.FiveVat = fiVat;
                    r1.ThirteenAmount = thrAmo;
                    r1.ThirteenVat = thrVat;
                    r1.FourteenAmount = frtAmo;
                    r1.FourteenVat = frtVat;
                    modelList.Add(r1);
                }

                model.ExemptedAmount = modelList.Sum(s => s.ExemptedAmount);
                model.FiveAmount = modelList.Sum(s => s.FiveAmount);
                model.FiveVat = modelList.Sum(s => s.FiveVat);
                model.ThirteenAmount = modelList.Sum(s => s.ThirteenAmount);
                model.ThirteenVat = modelList.Sum(s => s.ThirteenVat);
                model.FourteenAmount = modelList.Sum(s => s.FourteenAmount);
                model.FourteenVat = modelList.Sum(s => s.FourteenVat);
                model.GrossAmount = modelList.Sum(s => s.GrossAmount);
                model.zoneProductSalesList = modelList;
                return View(model);

            }
        }

        public ActionResult ZoneWiseProductSales_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ZoneWiseProductSales_PDF", new { zone = zoneId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ZoneWiseProductSalesReport");
            }
        }

        [HttpGet]
        public ActionResult ZoneWiseProductSales_PDF_dup(int zone, DateTime fromDate, DateTime toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();

                var productPurchase = db.ProductDemands.Where(r => r.Retailer_MSTR.ZoneCode == zone && r.AreaId == area && r.FyId == finYear && r.DateTime >= fromDate && r.DateTime <= toDate).GroupBy(g => g.Date).ToList();

                var purDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ZoneCode == zone && r.ProductDemand.AreaId == area && r.ProductDemand.FyId == finYear && r.ProductDemand.DateTime >= fromDate && r.ProductDemand.DateTime <= toDate).ToList();

                foreach (var item in productPurchase)
                {
                    var r1 = new ZoneProductSalesList();
                    decimal? exeAmo = 0;
                    decimal? fiAmo = 0;
                    decimal? fiVat = 0;
                    decimal? thrAmo = 0;
                    decimal? thrVat = 0;
                    decimal? frtAmo = 0;
                    decimal? frtVat = 0;

                    r1.Date = item.Select(s => s.Date).FirstOrDefault();
                    // r1.InvoiceNo = item.MrNo;
                    r1.GrossAmount = (item.Sum(s => s.TotalDemand) == null ? 0 : item.Sum(s => s.TotalDemand)) + (item.Sum(s => s.Vat) == null ? 0 : item.Sum(s => s.Vat));

                    foreach (var item1 in item)
                    {
                        var details = purDetails.Where(r => r.ProductDemandId == item1.Id).ToList();
                        exeAmo = exeAmo + details.Where(r => r.Vat == 0).Sum(s => s.Amount);
                        fiAmo = fiAmo + details.Where(r => r.VatPercentage == 5).Sum(s => s.Amount);
                        fiVat = fiVat + details.Where(r => r.VatPercentage == 5).Sum(s => s.Vat);
                        thrAmo = thrAmo + details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Amount);
                        thrVat = thrVat + details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Vat);
                        frtAmo = frtAmo + details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Amount);
                        frtVat = frtVat + details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Vat);
                    }
                    r1.ExemptedAmount = exeAmo;
                    r1.FiveAmount = fiAmo;
                    r1.FiveVat = fiVat;
                    r1.ThirteenAmount = thrAmo;
                    r1.ThirteenVat = thrVat;
                    r1.FourteenAmount = frtAmo;
                    r1.FourteenVat = frtVat;
                    modelList.Add(r1);
                }
                model.ExemptedAmount = modelList.Sum(s => s.ExemptedAmount);
                model.FiveAmount = modelList.Sum(s => s.FiveAmount);
                model.FiveVat = modelList.Sum(s => s.FiveVat);
                model.ThirteenAmount = modelList.Sum(s => s.ThirteenAmount);
                model.ThirteenVat = modelList.Sum(s => s.ThirteenVat);
                model.FourteenAmount = modelList.Sum(s => s.FourteenAmount);
                model.FourteenVat = modelList.Sum(s => s.FourteenVat);
                model.GrossAmount = modelList.Sum(s => s.GrossAmount);
                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zone).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                model.zoneProductSalesList = modelList;
                return View(model);
            }
        }

        [HttpGet]
        public ActionResult ZoneWiseProductSales_PDF(int zone, DateTime fromDate, DateTime toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();

                //  var productPurchase = db.ProductDemands.Where(r => r.Retailer_MSTR.ZoneCode == zone && r.AreaId == area && r.FyId == finYear && r.DateTime >= fromDate && r.DateTime <= toDate).GroupBy(g => g.Date).ToList();

                //   var purDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ZoneCode == zone && r.ProductDemand.AreaId == area && r.ProductDemand.FyId == finYear && r.ProductDemand.DateTime >= fromDate && r.ProductDemand.DateTime <= toDate).ToList();

                var salesProduct = db.ProductDemandDetails.Where(r => r.ProductDemand.Retailer_MSTR.ZoneCode == zone && r.ProductDemand.AreaId == area && r.ProductDemand.FyId == finYear && r.ProductDemand.DateTime >= fromDate && r.ProductDemand.DateTime <= toDate).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductDemand.Date,
                    DateTime = s.ProductDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,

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

      
    }
}
