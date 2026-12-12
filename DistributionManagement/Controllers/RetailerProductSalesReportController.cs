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
    public class RetailerProductSalesReportController : Controller
    {
        public ActionResult ProductSalesReport()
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

        public ActionResult ProductSalesReportDetails(string dateFrom, string dateTo, int zoneId, int routeId)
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


                var demandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                        .Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo && r.ProductDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.ProductDemand.Retailer_MSTR.ProductRoute == routeId)
                    //.GroupBy(q => new { reId = q.ProductDemand.Retailer_MSTR.Id, pId = q.Product_MSTR.Id })
                        .Select(s => new ProductDistributionList
                        {
                            Date = s.ProductDemand.Date,
                            RetailerId = s.ProductDemand.RetailerId,
                            ProductId = s.ProductId,
                            ProductName = s.Product_MSTR.BasicProduct_MSTR.ProductName,
                            PackSize = s.Product_MSTR.PackSize,
                            PackUnit = s.Product_MSTR.PackUnit_MSTR.Description,
                            Quantity = s.Demand == null ? 0 : s.Demand,
                            RetailerName = s.ProductDemand.Retailer_MSTR.RetailerCode + " " + s.ProductDemand.Retailer_MSTR.RetailerName,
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

        public ActionResult RetailerProductSales_PDFLink(string dateFrom, string dateTo, int zoneId, int routeId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerProductSales_PDF", new { dateFrom = dateFrom, dateTo = dateTo, zoneId = zoneId, routeId = routeId, finYear = fYear, areaId = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductSalesReport");
            }
        }

        [HttpGet]
        public ActionResult RetailerProductSales_PDF(string dateFrom, string dateTo, int zoneId, int routeId, int finYear, int areaId)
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


                var demandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                        .Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo && r.ProductDemand.Retailer_MSTR.Zone_MSTR.Id == zoneId && r.ProductDemand.Retailer_MSTR.ProductRoute == routeId)

                        .Select(s => new ProductDistributionList
                        {
                            Date = s.ProductDemand.Date,
                            RetailerId = s.ProductDemand.RetailerId,
                            ProductId = s.ProductId,
                            ProductName = s.Product_MSTR.BasicProduct_MSTR.ProductName,
                            PackSize = s.Product_MSTR.PackSize,
                            PackUnit = s.Product_MSTR.PackUnit_MSTR.Description,
                            Quantity = s.Demand==null?0:s.Demand,
                            RetailerName = s.ProductDemand.Retailer_MSTR.RetailerCode + " " + s.ProductDemand.Retailer_MSTR.RetailerName,

                        }).OrderBy(m => m.RetailerId).ToList();


                model.productDistributionList = demandDetails;


                return PartialView(model);

            }

        }

    }
}
