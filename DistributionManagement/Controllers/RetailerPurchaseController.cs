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
    public class RetailerPurchaseController : Controller
    {
        #region PURCHASE REPORT
        public ActionResult DateWisePurchase()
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

        public ActionResult DateWisePurchaseReportDetailTest(int retailerId, string dateFrom, string dateTo)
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

                var purDetails1 = db.ProductDemandDetails.Include("ProductDemand").Where(r => r.ProductDemand.RetailerId == retailerId && r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo).ToList();


                //var productPurchase = db.ProductPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var purDetails = db.ProductDemandDetails.Include("ProductDemand").Where(r => r.ProductDemand.RetailerId == retailerId && r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo)
                    .GroupBy(g => new { g.ProductDemand.DateTime, g.VatPercentage }).Select(s => new ProductPurchaseList
                    {
                        DateTime = s.Key.DateTime,
                        vatPer = s.Key.VatPercentage,
                        Amount = s.Sum(q => q.Amount),
                        VatAmount = s.Sum(q => q.Vat),
                        Date = s.FirstOrDefault().ProductDemand.Date
                    }).ToList();

                model.vatDet = purDetails1.GroupBy(g => g.VatPercentage).Select(s => new VatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var milkPurchase = db.MilkDemands.Where(r => r.RetailerId == retailerId && r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
                    .Select(s => new PurchaseListMilk
                    {
                        DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                        Date = s.Key,
                        GrossMilkQuantity = s.Sum(q=>q.TotalDemand),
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

                var productPurchase = db.ProductPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var purDetails = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == areaId && r.ProductPurchase.FyId == fYear && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();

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







                var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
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

        public ActionResult DateWisePurchaseReport_PDFLink(int retailerId, string dateFrom, string dateTo)
        {
            //var culture = "es-AR";
            // string dateFormat = "dd/MM/yyyy";
            //  var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //  var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("DateWisePurchaseReport_PDF", new { retailerId = retailerId, area = areaId, dateFrom = dateFrom, dateTo = dateTo, fyd = fYear }) { FileName = "DateWisePurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("DateWisePurchase");
            }
        }

        [HttpGet]
        public ActionResult DateWisePurchaseReport_PDF(int retailerId, int area, string dateFrom, string dateTo, int fyd)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                List<MilkPurchaseList> modelList1 = new List<MilkPurchaseList>();


                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;
                ViewBag.Party = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerName).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var purDetails1 = db.ProductDemandDetails.Include("ProductDemand").Where(r => r.ProductDemand.RetailerId == retailerId && r.ProductDemand.AreaId == area && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo).ToList();


                var purDetails = db.ProductDemandDetails.Include("ProductDemand").Where(r => r.ProductDemand.RetailerId == retailerId && r.ProductDemand.AreaId == area && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo)
                    .GroupBy(g => new { g.ProductDemand.DateTime, g.VatPercentage }).Select(s => new ProductPurchaseList
                    {
                        DateTime = s.Key.DateTime,
                        vatPer = s.Key.VatPercentage,
                        Amount = s.Sum(q => q.Amount),
                        VatAmount = s.Sum(q => q.Vat),
                        Date = s.FirstOrDefault().ProductDemand.Date
                    }).ToList();

                model.vatDet = purDetails1.GroupBy(g => g.VatPercentage).Select(s => new VatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var milkPurchase = db.MilkDemands.Where(r => r.RetailerId == retailerId && r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Date)
                    .Select(s => new PurchaseListMilk
                    {
                        DateTime = s.Select(g => g.DateTime).FirstOrDefault(),
                        Date = s.Key,
                        GrossMilkQuantity = s.Sum(q => q.TotalDemand),
                    })
                    .ToList();

                model.milkPurchaseList = milkPurchase;
                model.productPurchaseList = purDetails;
                return View(model);

            }

        }

        #endregion

    }
}
