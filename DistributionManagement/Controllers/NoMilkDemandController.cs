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
    public class NoMilkDemandController : Controller
    {
        //
        // GET: /NoMilkDemand/

        public ActionResult NoMilk()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                long areaId = Convert.ToInt32(Session["areaid"]);
                List<SelectListItem> li = new List<SelectListItem>();
                li.Add(new SelectListItem { Text = "Morning", Value = "1" });
                li.Add(new SelectListItem { Text = "Evening", Value = "2" });
                ViewBag.shift = li;

                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Zone
                }).ToList();
                ViewBag.zone = zoneCode;
                return View();
            }
        }

        public ActionResult NoMilkDetails(string date, int zoneId, int shiftId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                long areaId = Convert.ToInt32(Session["areaid"]);
                DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
                List<NoDemandList> noDemandList = new List<NoDemandList>();
                if (shiftId == 1)
                {
                    var details = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == areaId && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.DateTime == Date && r.MorningDemand != 0).ToList();
                    // var noDemand = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId && !r.MilkDemands.Any(q => q.RetailerId == r.Id && q.DateTime == Date)).ToList();
                    var noDemand = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId && r.IsActive == true).ToList();

                    var result = noDemand.Where(p => !details.Any(p2 => p2.MilkDemand.RetailerId == p.Id)).Select(s => new NoDemandList
                    {
                        RetailerCode = s.RetailerCode,
                        RetailerAddress = s.Address,
                        RetailerName = s.RetailerName
                    }).OrderBy(o => o.RetailerCode).ToList();
                    model.noMilkDemandList = result;


                }

                if (shiftId == 2)
                {
                    var details = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == areaId && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.DateTime == Date && r.EveningDemand != 0).ToList();
                    // var noDemand = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId && !r.MilkDemands.Any(q => q.RetailerId == r.Id && q.DateTime == Date)).ToList();
                    var noDemand = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId && r.IsActive == true).ToList();

                    var result = noDemand.Where(p => !details.Any(p2 => p2.MilkDemand.RetailerId == p.Id)).Select(s => new NoDemandList
                    {
                        RetailerCode = s.RetailerCode,
                        RetailerAddress = s.Address,
                        RetailerName = s.RetailerName
                    }).OrderBy(o => o.RetailerCode).ToList();
                    model.noMilkDemandList = result;
                }
                return PartialView(model);
            }
        }

        public ActionResult NoMilkDemand_PDFLink(string date, int zoneId, int shiftId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            try
            {
                return new ActionAsPdf("NoMilkDemand_PDF", new { area = areaId, fromDate = DateFrom, zoneId = zoneId, shiftId = shiftId }) { FileName = "NoMilkDemand.pdf" };
            }
            catch
            {
                return RedirectToAction("NoMilk");
            }
        }

        [HttpGet]
        public ActionResult NoMilkDemand_PDF(int area, DateTime fromDate, int zoneId, int shiftId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
                List<NoDemandList> noDemandList = new List<NoDemandList>();
                if (shiftId == 1)
                {
                    var details = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == area && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.DateTime == fromDate && r.MorningDemand != 0).ToList();

                    var noDemand = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zoneId && r.IsActive == true).ToList();

                    var result = noDemand.Where(p => !details.Any(p2 => p2.MilkDemand.RetailerId == p.Id)).Select(s => new NoDemandList
                    {
                        RetailerCode = s.RetailerCode,
                        RetailerAddress = s.Address,
                        RetailerName = s.RetailerName
                    }).OrderBy(o => o.RetailerCode).ToList();
                    model.noMilkDemandList = result;

                }

                if (shiftId == 2)
                {
                    var details = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == area && r.MilkDemand.Retailer_MSTR.ZoneCode == zoneId && r.MilkDemand.DateTime == fromDate && r.EveningDemand != 0).ToList();

                    var noDemand = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zoneId && r.IsActive == true).ToList();

                    var result = noDemand.Where(p => !details.Any(p2 => p2.MilkDemand.RetailerId == p.Id)).Select(s => new NoDemandList
                    {
                        RetailerCode = s.RetailerCode,
                        RetailerAddress = s.Address,
                        RetailerName = s.RetailerName
                    }).OrderBy(o => o.RetailerCode).ToList();
                    model.noMilkDemandList = result;

                }
                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                return PartialView(model);
            }

        }

        public ActionResult DeleteAllTransaction()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                long areaId = Convert.ToInt32(Session["areaid"]);
                if (areaId == 4)
                {
                    var milkdemand_Details = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == areaId).ToList();
                    ViewBag.milkdemand_Details = milkdemand_Details.Count();
                    foreach (var item in milkdemand_Details)
                    {
                        db.MilkDemandDetails.Remove(item);
                    }



                    var milkDemand = db.MilkDemands.Where(r => r.AreaId == areaId).ToList();
                    ViewBag.milkDemand = milkDemand.Count();
                    foreach (var item in milkDemand)
                    {
                        db.MilkDemands.Remove(item);
                    }

                    var productDemandDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.AreaId == areaId).ToList();
                    ViewBag.productDemandDetails = productDemandDetails.Count();
                    foreach (var item in productDemandDetails)
                    {
                        db.ProductDemandDetails.Remove(item);
                    }

                    var productDemand = db.ProductDemands.Where(r => r.AreaId == areaId).ToList();
                    ViewBag.productDemand = productDemand.Count();
                    foreach (var item in productDemand)
                    {
                        db.ProductDemands.Remove(item);
                    }

                    var milkPurchaseDetails = db.MilkPurchaseDetails.Where(r => r.MilkPurchase.AreaId == areaId).ToList();
                    ViewBag.milkPurchaseDetails = milkPurchaseDetails.Count();
                    foreach (var item in milkPurchaseDetails)
                    {
                        db.MilkPurchaseDetails.Remove(item);
                    }

                    var milkPurchase = db.MilkPurchases.Where(r => r.AreaId == areaId).ToList();
                    ViewBag.milkPurchase = milkPurchase.Count();
                    foreach (var item in milkPurchase)
                    {
                        db.MilkPurchases.Remove(item);
                    }

                    var productPurchaseDetails = db.ProductPurchaseDetails.Where(r => r.ProductPurchase.AreaId == areaId).ToList();
                    ViewBag.productPurchaseDetails = productPurchaseDetails.Count();
                    foreach (var item in productPurchaseDetails)
                    {
                        db.ProductPurchaseDetails.Remove(item);
                    }

                    var productPurchase = db.ProductPurchases.Where(r => r.AreaId == areaId).ToList();
                    ViewBag.productPurchase = productPurchase.Count();
                    foreach (var item in productPurchase)
                    {
                        db.ProductPurchases.Remove(item);
                    }
                    db.SaveChanges();
                }
                return RedirectToAction("DashBoard", "Home", new { id = areaId });
            }
        }

    }
}
