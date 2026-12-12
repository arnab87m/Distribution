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
    public class GrossProfitReportController : Controller
    {
        //
        // GET: /GrossProffitReport/

        public ActionResult GrossProfit()
        {
            return View();
        }

        public ActionResult GrossProfitDetails(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GrossProfitModelView model = new GrossProfitModelView();
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);

                var milkSales = db.MilkDemands.Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Retailer_MSTR.ZoneCode)
                    .Select(s => new GrossProfitDetails
                    {
                        MilkSales = s.Sum(q => q.TotalDemand),
                        Zone = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var ProductSales = db.ProductDemands.Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Retailer_MSTR.ZoneCode)
                    .Select(s => new GrossProfitDetails
                    {
                        ProductSales = s.Sum(q => q.TotalDemand) + s.Sum(q => q.Vat),
                        Zone = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var MilkPurchase = db.MilkPurchases.Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Party_MSTR.ZoneId)
                    .Select(s => new GrossProfitDetails
                    {
                        MilkPurchase = s.Sum(q => q.TotalPurchaseAmount),
                        Zone = s.Select(q => q.Party_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var ProductPurchase = db.ProductPurchases.Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo).GroupBy(g => g.Party_MSTR.ZoneId)
                    .Select(s => new GrossProfitDetails
                    {
                        ProductPurchase = s.Sum(q => q.GrandTotal),
                        Zone = s.Select(q => q.Party_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var final = milkSales.Concat(ProductSales).Concat(MilkPurchase).Concat(ProductPurchase).ToList();
                var grossProfit = final.GroupBy(g => g.Zone).Select(s => new GrossProfitDetails
                {
                    MilkSales = s.Sum(q => q.MilkSales),
                    ProductSales = s.Sum(q => q.ProductSales),
                    MilkPurchase = s.Sum(q => q.MilkPurchase),
                    ProductPurchase = s.Sum(q => q.ProductPurchase),
                    grossProfit = ((s.Sum(q => q.MilkSales) + s.Sum(q => q.ProductSales)) - (s.Sum(q => q.MilkPurchase) + s.Sum(q => q.ProductPurchase))),
                    Zone = s.Key
                }).ToList();
                model.grossProfitList = grossProfit;
                return PartialView(model);
            }
        }


        public ActionResult GrossProfit_PDFLink(string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("GrossProfit_PDF", new { fromDate = DateFrom, toDate = DateTo, area = areaId }) { FileName = "GrossProfit.pdf" };
            }
            catch
            {
                return RedirectToAction("GrossProfit");
            }
        }

        [HttpGet]
        public ActionResult GrossProfit_PDF(DateTime fromDate, DateTime toDate, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GrossProfitModelView model = new GrossProfitModelView();

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.dateFrom = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateTo = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var milkSales = db.MilkDemands.Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate).GroupBy(g => g.Retailer_MSTR.ZoneCode)
                    .Select(s => new GrossProfitDetails
                    {
                        MilkSales = s.Sum(q => q.TotalDemand),
                        Zone = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var ProductSales = db.ProductDemands.Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate).GroupBy(g => g.Retailer_MSTR.ZoneCode)
                    .Select(s => new GrossProfitDetails
                    {
                        ProductSales = s.Sum(q => q.TotalDemand),
                        Zone = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var MilkPurchase = db.MilkPurchases.Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate).GroupBy(g => g.Party_MSTR.ZoneId)
                    .Select(s => new GrossProfitDetails
                    {
                        MilkPurchase = s.Sum(q => q.TotalPurchaseAmount),
                        Zone = s.Select(q => q.Party_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var ProductPurchase = db.ProductPurchases.Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate).GroupBy(g => g.Party_MSTR.ZoneId)
                    .Select(s => new GrossProfitDetails
                    {
                        ProductPurchase = s.Sum(q => q.GrandTotal),
                        Zone = s.Select(q => q.Party_MSTR.Zone_MSTR.Zone).FirstOrDefault()
                    }).ToList();

                var final = milkSales.Concat(ProductSales).Concat(MilkPurchase).Concat(ProductPurchase).ToList();
                var grossProfit = final.GroupBy(g => g.Zone).Select(s => new GrossProfitDetails
                {
                    MilkSales = s.Sum(q => q.MilkSales),
                    ProductSales = s.Sum(q => q.ProductSales),
                    MilkPurchase = s.Sum(q => q.MilkPurchase),
                    ProductPurchase = s.Sum(q => q.ProductPurchase),
                    grossProfit = ((s.Sum(q => q.MilkSales) + s.Sum(q => q.ProductSales)) - (s.Sum(q => q.MilkPurchase) + s.Sum(q => q.ProductPurchase))),
                    Zone = s.Key
                }).ToList();
                model.grossProfitList = grossProfit;
                return PartialView(model);
            }

        }

    }
}
