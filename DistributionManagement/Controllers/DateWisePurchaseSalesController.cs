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
    public class DateWisePurchaseSalesController : Controller
    {
        //
        // GET: /DateWisePurchaseSales/


        #region PURCHASE REPORT
        public ActionResult DateWisePurchase()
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

        public ActionResult DateWisePurchaseReportDetailTest(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                List<MilkPurchaseList> modelList1 = new List<MilkPurchaseList>();

                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var purDetails1 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == areaId && r.ProductPurchase.FyId == fYear && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();


                //var productPurchase = db.ProductPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var purDetails = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == areaId && r.ProductPurchase.FyId == fYear && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo)
                    .GroupBy(g => new { g.ProductPurchase.DateTime, g.VatPercentage }).Select(s => new ProductPurchaseList
                    {
                        DateTime = s.Key.DateTime,
                        vatPer = s.Key.VatPercentage,
                        Amount = s.Sum(q => q.Amount),
                        VatAmount = s.Sum(q => q.Vat),
                        Date=s.FirstOrDefault().ProductPurchase.Date
                    }).ToList();

                model.vatDet = purDetails1.GroupBy(g => g.VatPercentage).Select(s =>new VatDetails{vatPer= s.FirstOrDefault().VatPercentage}).ToList();

                var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId  && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
                    .Select(s => new PurchaseListMilk
                    {
                        DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                        Date = s.Key,
                        GrossMilkQuantity = s.Sum(g => g.TotalPurchaseAmount),
                    })
                    .ToList();

                model.milkPurchaseList = milkPurchase;
                model.productPurchaseList = purDetails;
                return View(model);

            }
        }

        public ActionResult DateWisePurchaseReportDetail(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                List<MilkPurchaseList> modelList1 = new List<MilkPurchaseList>();

                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var productPurchase = db.ProductPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId  && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var purDetails = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == areaId  && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();

                // var taxType = purDetails.GroupBy(g => g.VatPercentage).ToList();
                foreach (var item in productPurchase)
                {
                    // List<VatDetails> VDet = new List<VatDetails>();
                    var r1 = new ProductPurchaseList();
                    r1.DateTime = item.DateTime;
                    r1.Date = item.Date;
                    r1.GrossAmount = item.GrandTotal;
                    var details = purDetails.Where(r => r.ProductPurchaseId == item.Id).ToList();
                    //foreach (var item1 in taxType)
                    //{
                    //    var vatPercentage = item1.FirstOrDefault().VatPercentage;
                    //    VDet.Add(new VatDetails
                    //    {
                    //        vatAmo = details.Where(r => r.Vat == vatPercentage).Sum(s => s.Amount),
                    //        vatPer = vatPercentage,
                    //        onlyVat = details.Where(r => r.Vat == vatPercentage).Sum(s => s.Vat),
                    //    });

                    //}
                    //r1.vatDet = VDet;
                    r1.ExemptedAmount = details.Where(r => r.Vat == 0).Sum(s => s.Amount);
                    r1.FiveAmount = details.Where(r => r.VatPercentage == 5).Sum(s => s.Amount);
                    r1.FiveVat = details.Where(r => r.VatPercentage == 5).Sum(s => s.Vat);
                    r1.ThirteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Amount);
                    r1.ThirteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Vat);
                    r1.FourteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Amount);
                    r1.FourteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Vat);
                    r1.SixAmount = details.Where(r => r.VatPercentage == 6).Sum(s => s.Amount);
                    r1.SixVat = details.Where(r => r.VatPercentage == 6).Sum(s => s.Vat);
                    r1.FifteenAmount = details.Where(r => r.VatPercentage == 15).Sum(s => s.Amount);
                    r1.FifteeneVat = details.Where(r => r.VatPercentage == 15).Sum(s => s.Vat);
                    modelList.Add(r1);
                }

                var final = modelList.GroupBy(g => g.Date).Select(s => new ProductPurchaseList
                {
                    DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                    Date = s.Key,
                    GrossAmount = s.Sum(g => g.GrossAmount),
                    ExemptedAmount = s.Sum(g => g.ExemptedAmount),
                    FiveAmount = s.Sum(g => g.FiveAmount),
                    FiveVat = s.Sum(g => g.FiveVat),
                    ThirteenAmount = s.Sum(g => g.ThirteenAmount),
                    ThirteenVat = s.Sum(g => g.ThirteenVat),
                    FourteenAmount = s.Sum(g => g.FourteenAmount),
                    FourteenVat = s.Sum(g => g.FourteenVat),
                    SixAmount = s.Sum(g => g.SixAmount),
                    SixVat = s.Sum(g => g.SixVat),
                    FifteenAmount = s.Sum(g => g.FifteenAmount),
                    FifteeneVat = s.Sum(g => g.FifteeneVat),
                }).ToList();







                var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId  && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
                    .Select(s => new ProductPurchaseList
                    {
                        DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                        Date = s.Key,
                        GrossAmountMilk = s.Sum(g => g.TotalPurchaseAmount),
                    })
                    .ToList();

                var FinalList = final.Concat(milkPurchase).GroupBy(g => g.Date).Select(s => new ProductPurchaseList
                {
                    DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                    Date = s.Key,
                    GrossAmount = s.Sum(g => g.GrossAmount) + s.Sum(g => g.GrossAmountMilk),
                    ExemptedAmount = s.Sum(g => g.ExemptedAmount),
                    FiveAmount = s.Sum(g => g.FiveAmount),
                    FiveVat = s.Sum(g => g.FiveVat),
                    ThirteenAmount = s.Sum(g => g.ThirteenAmount),
                    ThirteenVat = s.Sum(g => g.ThirteenVat),
                    FourteenAmount = s.Sum(g => g.FourteenAmount),
                    FourteenVat = s.Sum(g => g.FourteenVat),
                    SixAmount = s.Sum(g => g.SixAmount),
                    SixVat = s.Sum(g => g.SixVat),
                    FifteenAmount = s.Sum(g => g.FifteenAmount),
                    FifteeneVat = s.Sum(g => g.FifteeneVat),
                    GrossAmountMilk = s.Sum(g => g.GrossAmountMilk),
                }).OrderBy(o => o.DateTime).ToList();

                model.productPurchaseList = FinalList;
                return View(model);

            }
        }

        public ActionResult DateWisePurchaseReport_PDFLink(int PartyId, string dateFrom, string dateTo)
        {
            //var culture = "es-AR";
            // string dateFormat = "dd/MM/yyyy";
            //  var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //  var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("DateWisePurchaseReport_PDF", new { PartyId = PartyId, area = areaId, dateFrom = dateFrom, dateTo = dateTo, fyd = fYear }) { FileName = "DateWisePurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("DateWisePurchase");
            }
        }

        [HttpGet]
        public ActionResult DateWisePurchaseReport_PDF(int PartyId, int area, string dateFrom, string dateTo, int fyd)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                List<MilkPurchaseList> modelList1 = new List<MilkPurchaseList>();


                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                //var productPurchase = db.ProductPurchases.Where(r => r.PartyId == PartyId && r.AreaId == area && r.FyId == fyd && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                //var purDetails = db.ProductPurchaseDetails.ToList();
                //foreach (var item in productPurchase)
                //{
                //    var r1 = new ProductPurchaseList();
                //    r1.DateTime = item.DateTime;
                //    r1.Date = item.Date;
                //    r1.GrossAmount = item.GrandTotal;
                //    var details = purDetails.Where(r => r.ProductPurchaseId == item.Id).ToList();
                //    r1.ExemptedAmount = details.Where(r => r.Vat == 0).Sum(s => s.Amount);
                //    r1.FiveAmount = details.Where(r => r.VatPercentage == 5).Sum(s => s.Amount);
                //    r1.FiveVat = details.Where(r => r.VatPercentage == 5).Sum(s => s.Vat);
                //    r1.ThirteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Amount);
                //    r1.ThirteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Vat);
                //    r1.FourteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Amount);
                //    r1.FourteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Vat);
                //    r1.SixAmount = details.Where(r => r.VatPercentage == 6).Sum(s => s.Amount);
                //    r1.SixVat = details.Where(r => r.VatPercentage == 6).Sum(s => s.Vat);
                //    r1.FifteenAmount = details.Where(r => r.VatPercentage == 15).Sum(s => s.Amount);
                //    r1.FifteeneVat = details.Where(r => r.VatPercentage == 15).Sum(s => s.Vat);
                //    modelList.Add(r1);
                //}

                //var final = modelList.GroupBy(g => g.Date).Select(s => new ProductPurchaseList
                //{
                //    DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                //    Date = s.Key,
                //    GrossAmount = s.Sum(g => g.GrossAmount),
                //    ExemptedAmount = s.Sum(g => g.ExemptedAmount),
                //    FiveAmount = s.Sum(g => g.FiveAmount),
                //    FiveVat = s.Sum(g => g.FiveVat),
                //    ThirteenAmount = s.Sum(g => g.ThirteenAmount),
                //    ThirteenVat = s.Sum(g => g.ThirteenVat),
                //    FourteenAmount = s.Sum(g => g.FourteenAmount),
                //    FourteenVat = s.Sum(g => g.FourteenVat),
                //    SixAmount = s.Sum(g => g.SixAmount),
                //    SixVat = s.Sum(g => g.SixVat),
                //    FifteenAmount = s.Sum(g => g.FifteenAmount),
                //    FifteeneVat = s.Sum(g => g.FifteeneVat),
                //}).ToList();


                //var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == PartyId && r.AreaId == area && r.FyId == fyd && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
                //    .Select(s => new ProductPurchaseList
                //    {
                //        DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                //        Date = s.Key,
                //        GrossAmountMilk = s.Sum(g => g.TotalPurchaseAmount),
                //    })
                //    .ToList();

                //var FinalList = final.Concat(milkPurchase).GroupBy(g => g.Date).Select(s => new ProductPurchaseList
                //{
                //    DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                //    Date = s.Key,
                //    GrossAmount = s.Sum(g => g.GrossAmount) + s.Sum(g => g.GrossAmountMilk),
                //    ExemptedAmount = s.Sum(g => g.ExemptedAmount),
                //    FiveAmount = s.Sum(g => g.FiveAmount),
                //    FiveVat = s.Sum(g => g.FiveVat),
                //    ThirteenAmount = s.Sum(g => g.ThirteenAmount),
                //    ThirteenVat = s.Sum(g => g.ThirteenVat),
                //    FourteenAmount = s.Sum(g => g.FourteenAmount),
                //    FourteenVat = s.Sum(g => g.FourteenVat),
                //    SixAmount = s.Sum(g => g.SixAmount),
                //    SixVat = s.Sum(g => g.SixVat),
                //    FifteenAmount = s.Sum(g => g.FifteenAmount),
                //    FifteeneVat = s.Sum(g => g.FifteeneVat),
                //    GrossAmountMilk = s.Sum(g => g.GrossAmountMilk),
                //}).OrderBy(o => o.DateTime).ToList();

                //model.productPurchaseList = FinalList;


                var purDetails1 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == area && r.ProductPurchase.FyId == fyd && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();


                //var productPurchase = db.ProductPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var purDetails = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == area && r.ProductPurchase.FyId == fyd && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo)
                    .GroupBy(g => new { g.ProductPurchase.DateTime, g.VatPercentage }).Select(s => new ProductPurchaseList
                    {
                        DateTime = s.Key.DateTime,
                        vatPer = s.Key.VatPercentage,
                        Amount = s.Sum(q => q.Amount),
                        VatAmount = s.Sum(q => q.Vat),
                        Date = s.FirstOrDefault().ProductPurchase.Date
                    }).ToList();

                model.vatDet = purDetails1.GroupBy(g => g.VatPercentage).Select(s => new VatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == PartyId && r.AreaId == area && r.FyId == fyd && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
                    .Select(s => new PurchaseListMilk
                    {
                        DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                        Date = s.Key,
                        GrossMilkQuantity = s.Sum(g => g.TotalPurchaseAmount),
                    })
                    .ToList();

                model.milkPurchaseList = milkPurchase;
                model.productPurchaseList = purDetails;
                return View(model);
                
            }

        }

        #endregion

        #region Sales Report
        public ActionResult DateWiseSalesReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);

                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Area
                }).ToList();
                ViewBag.zone = Zone;
                return View();
            }
        }

        public ActionResult DateWiseSalesReportAll(int zoneId, string dateFrom, string dateTo)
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


                var salesProduct = db.ProductPurchaseDetails.Where(r => r.ProductPurchase.Party_MSTR.ZoneId == zoneId && r.ProductPurchase.AreaId == areaId && r.ProductPurchase.FyId == fYear && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductPurchase.Date,
                    DateTime = s.ProductPurchase.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date,g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    VatPercentage=s.Key.VatPercentage,
                    Date = s.Key.Date,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();


                var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Include("MilkType_MSTR").Where(row =>
                                                 row.MilkPurchase.AreaId == areaId
                                                 //&& row.MilkPurchase.FyId == fYear
                                              && row.MilkPurchase.Party_MSTR.ZoneId == zoneId
                                              && (row.MilkPurchase.DateTime >= DateFrom)
                                              && (row.MilkPurchase.DateTime <= DateTo)
                                              )
                               .Select(q =>
                                   new DateWiseSalesList
                                   {
                                       Date = q.MilkPurchase.Date,
                                       DateTime = q.MilkPurchase.DateTime,
                                       MilkSaleValue = q.Quantity * q.MilkType_MSTR.MilkSalesRate_MSTR.Where(r => r.MilkCode == q.MilkTypeId).Select(s => s.RetailerPrice).FirstOrDefault(),
                                       VatAmount = 0,
                                   }).ToList();

                var FinalMilk = getNonTaxMilk.GroupBy(g => g.Date).Select(s => new MilsSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                }).OrderBy(o => o.DateTime).ToList();

                //var Final = FinalSalesProduct.Concat(FinalMilk).GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                //{
                //    Date = s.Key,
                //    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                //    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                //    ThirteenVat = s.Sum(q => q.ThirteenVat),
                //    ThirteenAmount = s.Sum(q => q.ThirteenAmount),
                //    FiveAmount = s.Sum(q => q.FiveAmount),
                //    ExemptedAmount = s.Sum(q => q.ExemptedAmount),
                //    FiveVat = s.Sum(q => q.FiveVat),
                //    FourteenVat = s.Sum(q => q.FourteenVat),
                //    FourteenAmount = s.Sum(q => q.FourteenAmount)
                //}).OrderBy(o => o.DateTime).ToList();
                model.dateWiseSalesList = FinalSalesProduct;
                model.milkList = FinalMilk;

                return View(model);

            }
        }

        

        public ActionResult DateWiseSalesReportDetail(int zoneId, string dateFrom, string dateTo)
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


                var salesProduct = db.ProductPurchaseDetails.Where(r => r.ProductPurchase.Party_MSTR.ZoneId == zoneId && r.ProductPurchase.AreaId == areaId  && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();



                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductPurchase.Date,
                    DateTime = s.ProductPurchase.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    ThirteenVat = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(q => q.VatAmount)), 2),
                    ThirteenAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(q => q.SalesAmount)), 2),
                    FourteenVat = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(q => q.VatAmount)), 2),
                    FourteenAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(q => q.SalesAmount)), 2),
                    FiveAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(5.00)).Sum(q => q.SalesAmount)), 2),
                    FiveVat = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(5.00)).Sum(q => q.VatAmount)), 2),
                    ExemptedAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(0.00)).Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();


                var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Include("MilkType_MSTR").Where(row =>
                                                 row.MilkPurchase.AreaId == areaId
                                               //  && row.MilkPurchase.FyId == fYear
                                              && row.MilkPurchase.Party_MSTR.ZoneId == zoneId
                                              && (row.MilkPurchase.DateTime >= DateFrom)
                                              && (row.MilkPurchase.DateTime <= DateTo)
                                              )
                               .Select(q =>
                                   new DateWiseSalesList
                                   {
                                       Date = q.MilkPurchase.Date,
                                       DateTime = q.MilkPurchase.DateTime,
                                       MilkSaleValue = q.Quantity * q.MilkType_MSTR.MilkSalesRate_MSTR.Where(r => r.MilkCode == q.MilkTypeId).Select(s => s.RetailerPrice).FirstOrDefault(),
                                       VatAmount = 0,
                                   }).ToList();

                var FinalMilk = getNonTaxMilk.GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                    ThirteenVat = 0,
                    ThirteenAmount = 0,
                    FiveAmount = 0,
                    ExemptedAmount = 0,
                    FiveVat = 0,
                    FourteenAmount = 0,
                    FourteenVat = 0
                }).OrderBy(o => o.DateTime).ToList();

                var Final = FinalSalesProduct.Concat(FinalMilk).GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                    ThirteenVat = s.Sum(q => q.ThirteenVat),
                    ThirteenAmount = s.Sum(q => q.ThirteenAmount),
                    FiveAmount = s.Sum(q => q.FiveAmount),
                    ExemptedAmount = s.Sum(q => q.ExemptedAmount),
                    FiveVat = s.Sum(q => q.FiveVat),
                    FourteenVat = s.Sum(q => q.FourteenVat),
                    FourteenAmount = s.Sum(q => q.FourteenAmount)
                }).OrderBy(o => o.DateTime).ToList();
                model.dateWiseSalesList = Final;

                return View(model);

            }
        }

        public ActionResult DateWiseSalesReport_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            //var culture = "es-AR";
            // string dateFormat = "dd/MM/yyyy";
            //  var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //  var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("DateWiseSalesReport_PDF", new { zoneId = zoneId, area = areaId, dateFrom = dateFrom, dateTo = dateTo, fyd = fYear }) { FileName = "DateWisePurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("DateWiseSalesReport");
            }
        }

        [HttpGet]
        public ActionResult DateWiseSalesReport_PDF_dup(int zoneId, int area, string dateFrom, string dateTo, int fyd)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;
                ViewBag.Party = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var salesProduct = db.ProductPurchaseDetails.Where(r => r.ProductPurchase.Party_MSTR.ZoneId == zoneId && r.ProductPurchase.AreaId == area && r.ProductPurchase.FyId == fyd && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();



                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductPurchase.Date,
                    DateTime = s.ProductPurchase.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.RetailerPriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.RetailerPriceB * s.Demand)) / 100,

                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    ThirteenVat = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(q => q.VatAmount)), 2),
                    ThirteenAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(q => q.SalesAmount)), 2),
                    FourteenVat = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(q => q.VatAmount)), 2),
                    FourteenAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(q => q.SalesAmount)), 2),
                    FiveAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(5.00)).Sum(q => q.SalesAmount)), 2),
                    FiveVat = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(5.00)).Sum(q => q.VatAmount)), 2),
                    ExemptedAmount = Math.Round(Convert.ToDecimal(s.Where(r => r.VatPercentage == Convert.ToDecimal(0.00)).Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0
                }).OrderBy(o => o.DateTime).ToList();


                var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Include("MilkType_MSTR").Where(row =>
                                                 row.MilkPurchase.AreaId == area
                                                 && row.MilkPurchase.FyId == fyd
                                              && row.MilkPurchase.Party_MSTR.ZoneId == zoneId
                                              && (row.MilkPurchase.DateTime >= DateFrom)
                                              && (row.MilkPurchase.DateTime <= DateTo)
                                              )
                               .Select(q =>
                                   new DateWiseSalesList
                                   {
                                       Date = q.MilkPurchase.Date,
                                       DateTime = q.MilkPurchase.DateTime,
                                       MilkSaleValue = q.Quantity * q.MilkType_MSTR.MilkSalesRate_MSTR.Where(r => r.MilkCode == q.MilkTypeId).Select(s => s.RetailerPrice).FirstOrDefault(),
                                       VatAmount = 0,
                                   }).ToList();

                var FinalMilk = getNonTaxMilk.GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                    ThirteenVat = 0,
                    ThirteenAmount = 0,
                    FiveAmount = 0,
                    ExemptedAmount = 0,
                    FiveVat = 0,
                    FourteenAmount = 0,
                    FourteenVat = 0
                }).OrderBy(o => o.DateTime).ToList();

                var Final = FinalSalesProduct.Concat(FinalMilk).GroupBy(g => g.Date).Select(s => new DateWiseSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                    ThirteenVat = s.Sum(q => q.ThirteenVat),
                    ThirteenAmount = s.Sum(q => q.ThirteenAmount),
                    FiveAmount = s.Sum(q => q.FiveAmount),
                    ExemptedAmount = s.Sum(q => q.ExemptedAmount),
                    FiveVat = s.Sum(q => q.FiveVat),
                    FourteenVat = s.Sum(q => q.FourteenVat),
                    FourteenAmount = s.Sum(q => q.FourteenAmount)
                }).OrderBy(o => o.DateTime).ToList();
                model.dateWiseSalesList = Final;

                return View(model);

            }

        }

        [HttpGet]
        public ActionResult DateWiseSalesReport_PDF(int zoneId, int area, string dateFrom, string dateTo, int fyd)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;
                ViewBag.Party = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));



                var salesProduct = db.ProductPurchaseDetails.Where(r => r.ProductPurchase.Party_MSTR.ZoneId == zoneId && r.ProductPurchase.AreaId == area && r.ProductPurchase.FyId == fyd && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductPurchase.Date,
                    DateTime = s.ProductPurchase.DateTime,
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


                var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Include("MilkType_MSTR").Where(row =>
                                                 row.MilkPurchase.AreaId == area
                                                 && row.MilkPurchase.FyId == fyd
                                              && row.MilkPurchase.Party_MSTR.ZoneId == zoneId
                                              && (row.MilkPurchase.DateTime >= DateFrom)
                                              && (row.MilkPurchase.DateTime <= DateTo)
                                              )
                               .Select(q =>
                                   new DateWiseSalesList
                                   {
                                       Date = q.MilkPurchase.Date,
                                       DateTime = q.MilkPurchase.DateTime,
                                       MilkSaleValue = q.Quantity * q.MilkType_MSTR.MilkSalesRate_MSTR.Where(r => r.MilkCode == q.MilkTypeId).Select(s => s.RetailerPrice).FirstOrDefault(),
                                       VatAmount = 0,
                                   }).ToList();

                var FinalMilk = getNonTaxMilk.GroupBy(g => g.Date).Select(s => new MilsSalesList
                {
                    Date = s.Key,
                    DateTime = s.Select(q => q.DateTime).FirstOrDefault(),
                    MilkSaleValue = s.Sum(q => q.MilkSaleValue),
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;
                model.milkList = FinalMilk;

                return View(model);

            }

        }
        #endregion

    }
}
