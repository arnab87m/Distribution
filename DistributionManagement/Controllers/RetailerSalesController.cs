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
    public class RetailerSalesController : Controller
    {

        #region RETAILER SALES DETAILS
        public ActionResult ConjugateSalesReport()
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

        public ActionResult ConjugateSalesReportDetails(int retId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int area = Convert.ToInt32(Session["areaid"]);
                var retailer = db.Retailer_MSTR.Where(r => r.Id == retId).FirstOrDefault();
                ViewBag.gstno = retailer.TinNo == null ? "" : retailer.TinNo;
                ViewBag.Name = retailer.RetailerName;
                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == retailer.ZoneCode).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == retailer.ZoneCode).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetVatALLProductDetail1(retId, dateFrom, dateTo, area, fYear);
                List<NonTaxMilk> getNonTaxMilk = GetNonTaxMilk(retId, dateFrom, dateTo, area, fYear);


                model.listProductWithVat5 = getvat5Product1;

                model.listNonTaxMilk = getNonTaxMilk;

                model.SaleValue = getvat5Product1.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                model.VatValue = getvat5Product1.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                model.GrossValue = getvat5Product1.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                model.Quantity = getvat5Product1.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);

                return View(model);
            }
        }

        private List<ProductWithVat5> GetVatALLProductDetail1(int retId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<ProductWithVat5> getvat5Product = new List<ProductWithVat5>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                  && row.ProductDemand.FyId == fYear
                                               && row.ProductDemand.Retailer_MSTR.Id == retId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)).ToList();

                var vatType = p_Details.GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().VatPercentage;
                    var getProductVat5 = p_Details.Where(row => row.VatPercentage == tax).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ProductWithVat5
                                        {
                                            Hsn_Code = q.Select(s => s.Product_MSTR.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = q.Sum(s => s.Amount),
                                            VatValue = q.Sum(s => s.Vat),
                                            GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                            Quantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    // getvat5Product = getProductVat5;

                    getvat5Product = getProductVat5.Concat(getvat5Product).ToList();

                }
                return getvat5Product;
            }

        }



        private List<NonTaxMilk> GetNonTaxMilk(int retId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            List<NonTaxMilk> list = new List<NonTaxMilk>();
            var scope = TransactionUtils.CreateTransactionScope();
            using (scope)
            {
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {


                    var milkMaster = db.MilkType_MSTR.Where(r => r.AreaId == area);

                    var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(row =>
                                        row.MilkDemand.AreaId == area
                                            //&& row.MilkDemand.FyId == fYear
                                     && row.MilkDemand.Retailer_MSTR.Id == retId
                                     && (row.MilkDemand.DateTime >= DateFrom)
                                     && (row.MilkDemand.DateTime <= DateTo)).ToList();


                    var getNonTaxMilk1 = details.GroupBy(g => g.MilkTypeId)
                      .Select(q =>
                          new
                          {
                              Id = q.Key,
                              //MilkType = milkMaster.Where(r => r.Id == q.Key).Select(s => s.MilkType).FirstOrDefault(),
                              Rate = q.Select(s => s.Rate).FirstOrDefault(),
                              VatValue = 0,
                              evening = q.Sum(s => s.EveningDemand),
                              morning = q.Sum(s => s.MorningDemand),
                          }).ToList();



                    var getNonTaxMilk = getNonTaxMilk1
                                    .Select(q =>
                                        new NonTaxMilk
                                        {
                                            Hsn_Code = milkMaster.Where(r => r.Id == q.Id).Select(s => s.Hsn_Code).FirstOrDefault(),
                                            MilkType = milkMaster.Where(r => r.Id == q.Id).Select(s => s.MilkType).FirstOrDefault(),
                                            SaleValue = (q.morning + q.evening) * q.Rate,
                                            VatValue = 0,
                                            GrossValue = (q.morning + q.evening) * q.Rate,
                                            Quantity = (q.morning + q.evening)
                                        }).ToList();

                    scope.Complete();
                    return getNonTaxMilk;
                }
            }

        }

        public ActionResult completeSales_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {


                return new ActionAsPdf("CompleteSales_PDF", new { area = areaId, fromDate = dateFrom, toDate = dateTo, zoneId = zoneId, finYr = fYear })
                {
                    FileName = "CompleteSalesReport.pdf",

                };
            }
            catch
            {
                return RedirectToAction("ConjugateSalesReport");
            }
        }

        [HttpGet]
        public ActionResult CompleteSales_PDF(int area, string fromDate, string toDate, int zoneId, int finYr)
        {

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;


            var dateFrom = fromDate;
            var dateTo = toDate;
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetVatALLProductDetail1(zoneId, dateFrom, dateTo, area, finYr);

                //List<ProductWithVat5> getvat5Product = GetVat5ProductDetail(zoneId, dateFrom, dateTo, area, finYr);
                //List<ProductWithVat13> getvat13Product = GetVat13ProductDetail(zoneId, dateFrom, dateTo, area, finYr);
                //List<ProductWithVat14> getvat14Product = GetVat14ProductDetail(zoneId, dateFrom, dateTo, area, finYr);
                //List<NonTaxProduct> getNonTaxProduct = GetNonTaxProduct(zoneId, dateFrom, dateTo, area, finYr);
                List<NonTaxMilk> getNonTaxMilk = GetNonTaxMilk(zoneId, dateFrom, dateTo, area, finYr);

                //model.listProductWithVat5 = getvat5Product;
                //model.listProductWithVat13 = getvat13Product;
                //model.listProductWithVat14 = getvat14Product;
                //model.listNonTaxProduct = getNonTaxProduct;
                model.listProductWithVat5 = getvat5Product1;
                model.listNonTaxMilk = getNonTaxMilk;
                //model.SaleValue = getvat5Product.Sum(s => s.SaleValue) + getvat13Product.Sum(s => s.SaleValue) + getvat14Product.Sum(s => s.SaleValue) + getNonTaxProduct.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                //model.VatValue = getvat5Product.Sum(s => s.VatValue) + getvat13Product.Sum(s => s.VatValue) + getvat14Product.Sum(s => s.VatValue) + getNonTaxProduct.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                //model.GrossValue = getvat5Product.Sum(s => s.GrossValue) + getvat13Product.Sum(s => s.GrossValue) + getvat14Product.Sum(s => s.GrossValue) + getNonTaxProduct.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                //model.Quantity = getvat5Product.Sum(s => s.Quantity) + getvat13Product.Sum(s => s.Quantity) + getvat14Product.Sum(s => s.Quantity) + getNonTaxProduct.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);

                model.SaleValue = getvat5Product1.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                model.VatValue = getvat5Product1.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                model.GrossValue = getvat5Product1.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                model.Quantity = getvat5Product1.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);

                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                return View(model);
            }


        }

        #endregion

        #region RETAILER GST REPORT
        public ActionResult RetailerGstReport()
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

        public ActionResult RetailerGstReportDetails(int retId, string dateFrom, string dateTo)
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


                var salesProduct = db.ProductDemandDetails.Where(r => r.ProductDemand.RetailerId == retId && r.ProductDemand.AreaId == areaId && r.ProductDemand.FyId == fYear && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo).ToList();

                var salesProduct1 = db.IceCreamDemandDetails.Where(r => r.IceCreamDemand.RetailerId == retId && r.IceCreamDemand.AreaId == areaId && r.IceCreamDemand.FyId == fYear && r.IceCreamDemand.DateTime >= DateFrom && r.IceCreamDemand.DateTime <= DateTo).ToList();

               


                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    InvoiceNo = s.ProductDemand.InvoiceNo,
                    Date = s.ProductDemand.Date,
                    DateTime = s.ProductDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,

                }).ToList();

                var salesProductList1 = salesProduct1.Select(s => new DateWiseSalesList
                {
                    InvoiceNo = s.IceCreamDemand.InvoiceNo,
                    Date = s.IceCreamDemand.Date,
                    DateTime = s.IceCreamDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.IceCreamProduct.RetailerPriceB * s.Demand,
                    VatPercentage = s.GstPercentage,
                    VatAmount = (s.GstPercentage * (s.IceCreamProduct.RetailerPriceB * s.Demand)) / 100,

                }).ToList();
                salesProductList = salesProductList.Concat(salesProductList1).ToList();

                model.salesVat = salesProductList.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date, g.VatPercentage, g.InvoiceNo }).Select(s => new DateWiseSalesList
                {
                    InvoiceNo = s.Key.InvoiceNo,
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

        #region DATE WISE SALES REPORT
        public ActionResult DateWiseSale()
        {
            return View();
        }

        public ActionResult DateWiseSalesDetails(string dateFrom, string dateTo)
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


                var salesProduct = db.ProductDemandDetails.Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo).ToList();
                var salesMilk = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    InvoiceNo = s.ProductDemand.InvoiceNo,
                    Date = s.ProductDemand.Date,
                    DateTime = s.ProductDemand.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,
                    RetailerName = s.ProductDemand.Retailer_MSTR.RetailerName,
                    RetailerId = s.ProductDemand.RetailerId

                }).ToList();

                var salesMilkList = salesMilk.Select(s => new DateWiseSalesList
                {
                    InvoiceNo = s.MilkDemand.InvoiceNo,
                    Date = s.MilkDemand.Date,
                    DateTime = s.MilkDemand.DateTime,
                    Quantity = s.MorningDemand ?? 0 + s.EveningDemand ?? 0,
                    MilkSaleValue = s.Rate * (s.MorningDemand ?? 0 + s.EveningDemand ?? 0),
                    VatPercentage = 1,
                    VatAmount = 0,
                    RetailerName = s.MilkDemand.Retailer_MSTR.RetailerName,
                    RetailerId = s.MilkDemand.RetailerId

                }).ToList();
                salesProductList = salesProductList.Concat(salesMilkList).ToList();
                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.InvoiceNo, g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    InvoiceNo = s.Key.InvoiceNo,
                    VatPercentage = s.Key.VatPercentage,
                    Date = s.Select(o => o.Date).FirstOrDefault(),
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.MilkSaleValue)), 2),
                    RetailerName = s.FirstOrDefault().RetailerName,
                    RetailerId = s.FirstOrDefault().RetailerId
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;

                return View(model);
            }
        }
        #endregion
    }
}
