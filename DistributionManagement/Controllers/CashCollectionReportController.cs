using DistributionManagement.Models;
using Rotativa;//----------------------For PDF
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class CashCollectionReportController : Controller
    {
        //
        // GET: /CashCollectionReport/

        #region ZONE WISE CASH SUMMARY
        public ActionResult ZoneWiseCashSummary()
        {
            return View();
        }

        public ActionResult ZoneWiseCashSummaryDetails(string fromDate, string toDate)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ///var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                ///

                var milkDeposite = db.MilkDemands
                   .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                   .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.BankId })
                   .Select(s => new MilkDemandList
                   {
                       ZoneId = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Id).FirstOrDefault(),
                       zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                       zoneName = s.Key.Zone,
                       DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                       BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                       zoneArea = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Area).FirstOrDefault(),

                   }).ToList();

                var productDeposite = db.ProductDemands
                    .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                    .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.BankId })
                    .Select(s => new MilkDemandList
                    {
                        ZoneId = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Id).FirstOrDefault(),
                        zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                        zoneName = s.Key.Zone,
                        DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                        BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                        zoneArea = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Area).FirstOrDefault(),
                    }).ToList();


                //var milkDeposite = db.MilkDemands
                //      .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Bank_MSTR.Name.ToLower() == "cash")
                //      .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone })
                //      .Select(s => new MilkDemandList
                //      {
                //          //zoneCode=zone.Where(q=>q.Zone==s.Key.Zone).Select(r=>r.ZoneCode).FirstOrDefault(),
                //          zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                //          zoneName = s.Key.Zone,
                //          DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //          DepositeAmountBank = 0,
                //          DepositeThrough = "Cash"
                //      }).ToList();

                //var milkDepositeBank = db.MilkDemands
                //      .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Bank_MSTR.Name.ToLower() != "cash")
                //      .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone })
                //      .Select(s => new MilkDemandList
                //      {
                //          //zoneCode=zone.Where(q=>q.Zone==s.Key.Zone).Select(r=>r.ZoneCode).FirstOrDefault(),
                //          zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                //          zoneName = s.Key.Zone,
                //          DepositeAmountBank = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //          DepositeAmountCash = 0,
                //          DepositeThrough = "Bank"
                //      }).ToList();

                //var productDeposite = db.ProductDemands
                //       .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Bank_MSTR.Name.ToLower() == "cash")
                //       .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone })
                //       .Select(s => new MilkDemandList
                //       {
                //           // zoneCode = zone.Where(q => q.Zone == s.Key.Zone).Select(r => r.ZoneCode).FirstOrDefault(),
                //           zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                //           zoneName = s.Key.Zone,
                //           DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //           DepositeAmountBank = 0,
                //           DepositeThrough = "Cash"
                //       }).ToList();

                //var productDepositeBank = db.ProductDemands
                //      .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Bank_MSTR.Name.ToLower() != "cash")
                //      .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone })
                //      .Select(s => new MilkDemandList
                //      {
                //          // zoneCode = zone.Where(q => q.Zone == s.Key.Zone).Select(r => r.ZoneCode).FirstOrDefault(),
                //          zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                //          zoneName = s.Key.Zone,
                //          DepositeAmountBank = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //          DepositeAmountCash = 0,
                //          DepositeThrough = "Bank"
                //      }).ToList();

                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();
                //var final = depositeDetails.GroupBy(q => new { q.zoneCode, q.zoneName }).Select(s => new MilkDemandList
                //{
                //    zoneCode = s.Key.zoneCode,
                //    zoneName = s.Key.zoneName,
                //    DepositeAmountCash = s.Sum(j => j.DepositeAmountCash),
                //    DepositeAmountBank = s.Sum(j => j.DepositeAmountBank),
                //    //DepositeThrough=s.Key.DepositeThrough
                //}).ToList();
                var zrtlist = depositeDetails.Select(d => new MilkDemandList { zoneCode = d.zoneCode }).ToList();
                List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.zoneCode }).Select(d => new MilkDemandList { zoneCode = d.Key.zoneCode }).ToList();

                ViewBag.ZRT = zrt;
                var final = depositeDetails.GroupBy(q => new { q.ZoneId, q.zoneCode, q.zoneName, q.BankName }).Select(s => new MilkDemandList
                {
                    ZoneId = s.Key.ZoneId,
                    zoneCode = s.Key.zoneCode,
                    zoneName = s.Key.zoneName,
                    DepositeAmountCash = s.Sum(j => j.DepositeAmountCash),
                    BankName = s.Key.BankName,
                    dateFrom = fromDate,
                    dateTo = toDate,
                    zoneArea = s.Select(q => q.zoneArea).FirstOrDefault(),
                    //DepositeThrough=s.Key.DepositeThrough
                }).ToList();
                model.milkDemandList = final;
                return PartialView(model);
            }

        }

        public ActionResult RetailerWiseCashCollection(string fromDate, string toDate, int zoneId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var milkDeposite = db.MilkDemands
                   .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Retailer_MSTR.ZoneCode == zoneId)
                   .Select(s => new MilkDemandList
                   {
                       RetailerCode = s.Retailer_MSTR.RetailerCode,
                       Address = s.Retailer_MSTR.Address == null ? "NA" : s.Retailer_MSTR.Address,
                       DepositeAmount = s.Deposite,
                       // BankName=s.Bank_MSTR.Name
                   }).ToList();

                var productDeposite = db.ProductDemands
                    .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Retailer_MSTR.ZoneCode == zoneId)
                    .Select(s => new MilkDemandList
                    {
                        RetailerCode = s.Retailer_MSTR.RetailerCode,
                        Address = s.Retailer_MSTR.Address == null ? "NA" : s.Retailer_MSTR.Address,
                        DepositeAmount = s.Deposite,
                        //BankName = s.Bank_MSTR.Name
                    }).ToList();


                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();

                var final = depositeDetails.GroupBy(g => g.RetailerCode).Select(s => new MilkDemandList
                {
                    dateFrom = fromDate,
                    dateTo = toDate,
                    ZoneId = zoneId,
                    RetailerCode = s.Key,
                    Address = s.Select(o => o.Address).FirstOrDefault(),
                    DepositeAmount = s.Sum(o => o.DepositeAmount),
                    //  BankName=s.FirstOrDefault().BankName
                }).ToList();
                model.milkDemandList = final;
                return PartialView(model);
            }
        }

        [HttpGet]
        public ActionResult ZoneWiseCashSummary_PDFLink(string fromDate, string toDate)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            try
            {
                return new ActionAsPdf("ZoneWiseCashSummary_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo }) { FileName = "ZoneWiseCashSummary.pdf" };
            }
            catch
            {
                return RedirectToAction("ZoneWiseCashSummary");
            }
        }

        [HttpGet]
        public ActionResult ZoneWiseCashSummary_PDF(int area, DateTime fromDate, DateTime toDate)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
            ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ///var zone = db.Zone_MSTR.Where(r => r.AreaId == areaId).ToList();
                //var milkDeposite = db.MilkDemands
                //      .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate && r.Bank_MSTR.Name.ToLower() == "cash")
                //      .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone })
                //      .Select(s => new MilkDemandList
                //      {
                //          //zoneCode=zone.Where(q=>q.Zone==s.Key.Zone).Select(r=>r.ZoneCode).FirstOrDefault(),
                //          zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                //          zoneName = s.Key.Zone,
                //          DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //      }).ToList();

                //var productDeposite = db.ProductDemands
                //       .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate && r.Bank_MSTR.Name.ToLower() == "cash")
                //       .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone })
                //       .Select(s => new MilkDemandList
                //       {
                //           // zoneCode = zone.Where(q => q.Zone == s.Key.Zone).Select(r => r.ZoneCode).FirstOrDefault(),
                //           zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                //           zoneName = s.Key.Zone,
                //           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                //       }).ToList();

                var milkDeposite = db.MilkDemands
               .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate)
               .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.BankId })
               .Select(s => new MilkDemandList
               {
                   //zoneCode=zone.Where(q=>q.Zone==s.Key.Zone).Select(r=>r.ZoneCode).FirstOrDefault(),
                   zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                   zoneName = s.Key.Zone,
                   DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                   BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                   zoneArea = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Area).FirstOrDefault(),
               }).ToList();

                var productDeposite = db.ProductDemands
                    .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate)
                    .GroupBy(q => new { q.Retailer_MSTR.Zone_MSTR.Zone, q.BankId })
                    .Select(s => new MilkDemandList
                    {
                        // zoneCode = zone.Where(q => q.Zone == s.Key.Zone).Select(r => r.ZoneCode).FirstOrDefault(),
                        zoneCode = s.Select(q => q.Retailer_MSTR.Zone_MSTR.ZoneCode).FirstOrDefault(),
                        zoneName = s.Key.Zone,
                        DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                        BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                        zoneArea = s.Select(q => q.Retailer_MSTR.Zone_MSTR.Area).FirstOrDefault(),
                    }).ToList();

                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();
                var zrtlist = depositeDetails.Select(d => new MilkDemandList { zoneCode = d.zoneCode }).ToList();
                List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.zoneCode }).Select(d => new MilkDemandList { zoneCode = d.Key.zoneCode }).ToList();

                ViewBag.ZRT = zrt;
                var final = depositeDetails.GroupBy(q => new { q.zoneCode, q.zoneName, q.BankName }).Select(s => new MilkDemandList
                {
                    zoneCode = s.Key.zoneCode,
                    zoneName = s.Key.zoneName,
                    DepositeAmountCash = s.Sum(j => j.DepositeAmountCash),
                    BankName = s.Key.BankName,
                    zoneArea = s.Select(q => q.zoneArea).FirstOrDefault(),
                    //DepositeThrough=s.Key.DepositeThrough
                }).ToList();
                model.milkDemandList = final;


                return PartialView(model);
            }
        }


        public ActionResult retailerWiseCollection_PDFLink(string dateFrom, string dateTo, int zoneId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("retailerWiseCollection_PDF", new { dateFrom = dateFrom, dateTo = dateTo, zoneId = zoneId, area = areaId }) { FileName = "RetailerWiseCashCollection.pdf" };
            }
            catch
            {
                return RedirectToAction("ZoneWiseCashSummary");
            }
        }

        [HttpGet]
        public ActionResult retailerWiseCollection_PDF(string dateFrom, string dateTo, int zoneId, int area)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.zoneName = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var milkDeposite = db.MilkDemands
                   .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Retailer_MSTR.ZoneCode == zoneId)
                   .Select(s => new MilkDemandList
                   {
                       RetailerCode = s.Retailer_MSTR.RetailerCode,
                       Address = s.Retailer_MSTR.Address == null ? "NA" : s.Retailer_MSTR.Address,
                       DepositeAmount = s.Deposite
                   }).ToList();

                var productDeposite = db.ProductDemands
                    .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Retailer_MSTR.ZoneCode == zoneId)
                    .Select(s => new MilkDemandList
                    {
                        RetailerCode = s.Retailer_MSTR.RetailerCode,
                        Address = s.Retailer_MSTR.Address == null ? "NA" : s.Retailer_MSTR.Address,
                        DepositeAmount = s.Deposite
                    }).ToList();


                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();

                var final = depositeDetails.GroupBy(g => g.RetailerCode).Select(s => new MilkDemandList
                {
                    RetailerCode = s.Key,
                    Address = s.Select(o => o.Address).FirstOrDefault(),
                    DepositeAmount = s.Sum(o => o.DepositeAmount)
                }).ToList();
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
                var milkDeposite = db.MilkDemands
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

                var productDeposite = db.ProductDemands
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

                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();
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
                var milkDeposite = db.MilkDemands
                      .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId && r.Retailer_MSTR.ZoneCode == zoneId)

                      .Select(s => new MilkDemandList
                      {
                          RetailerCode = s.Retailer_MSTR.RetailerCode,
                          Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                          DepositeAmount = s.Deposite,
                          zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                          ZoneId = s.Retailer_MSTR.ZoneCode
                      }).ToList();

                var productDeposite = db.ProductDemands
                       .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId && r.Retailer_MSTR.ZoneCode == zoneId)

                       .Select(s => new MilkDemandList
                       {
                           RetailerCode = s.Retailer_MSTR.RetailerCode,
                           Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                           DepositeAmount = s.Deposite,
                           zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                           ZoneId = s.Retailer_MSTR.ZoneCode
                       }).ToList();

                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();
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
                var milkDeposite = db.MilkDemands
                      .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate && r.Retailer_MSTR.ZoneCode == zoneId)
                      .GroupBy(q => new { q.BankId })
                      .Select(s => new MilkDemandList
                      {
                          BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                          DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                      }).ToList();

                var productDeposite = db.ProductDemands
                       .Where(r => r.AreaId == area && r.DateTime >= fromDate && r.DateTime <= toDate && r.Retailer_MSTR.ZoneCode == zoneId)
                       .GroupBy(q => new { q.BankId })
                       .Select(s => new MilkDemandList
                       {
                           BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                           DepositeAmount = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                       }).ToList();

                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();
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
                var milkDeposite = db.MilkDemands
                      .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId)

                      .Select(s => new MilkDemandList
                      {
                          RetailerCode = s.Retailer_MSTR.RetailerCode,
                          Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                          DepositeAmount = s.Deposite,
                          zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                          ZoneId = s.Retailer_MSTR.ZoneCode
                      }).ToList();

                var productDeposite = db.ProductDemands
                       .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.BankId == bankId)

                       .Select(s => new MilkDemandList
                       {
                           RetailerCode = s.Retailer_MSTR.RetailerCode,
                           Address = s.Retailer_MSTR.Address == null ? "Na" : s.Retailer_MSTR.Address,
                           DepositeAmount = s.Deposite,
                           zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                           ZoneId = s.Retailer_MSTR.ZoneCode
                       }).ToList();

                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();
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

        #region DATE WISE BANK COLLECTION
        public ActionResult DateWiseCashSummary()
        {
            return View();
        }

        public ActionResult DateWiseCashSummaryDetails(string fromDate, string toDate)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var milkDeposite = db.MilkDemands
                   .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                   .GroupBy(q => new { q.DateTime, q.BankId })
                   .Select(s => new MilkDemandList
                   {
                       DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                       BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),
                       Date = s.Select(q => q.Date).FirstOrDefault()
                   }).ToList();

                var productDeposite = db.ProductDemands
                    .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo)
                    .GroupBy(q => new { q.DateTime, q.BankId })
                    .Select(s => new MilkDemandList
                    {
                        Date = s.Select(q => q.Date).FirstOrDefault(),
                        DepositeAmountCash = s.Sum(g => g.Deposite) == null ? 0 : s.Sum(g => g.Deposite),
                        BankName = s.Select(q => q.Bank_MSTR.Name).FirstOrDefault(),

                    }).ToList();


                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();

                var zrtlist = depositeDetails.Select(d => new MilkDemandList { zoneCode = d.zoneCode }).ToList();
                List<MilkDemandList> zrt = zrtlist.GroupBy(d => new { d.zoneCode }).Select(d => new MilkDemandList { zoneCode = d.Key.zoneCode }).ToList();

                ViewBag.ZRT = zrt;
                var final = depositeDetails.GroupBy(q => new { q.Date, q.BankName }).Select(s => new MilkDemandList
                {
                    Date = s.Key.Date,
                    DepositeAmountCash = s.Sum(j => j.DepositeAmountCash),
                    BankName = s.Key.BankName,
                    dateFrom = fromDate,
                    dateTo = toDate,

                }).ToList();
                model.milkDemandList = final;
                return PartialView(model);
            }

        }
        #endregion

        #region DAY COLLECTION REPORT
        public ActionResult DayCollection()
        {
            return View();
        }

        public ActionResult DayCollectionDetails(string fromDate, string toDate)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            long areaId = Convert.ToInt32(Session["areaid"]);

            var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var milkDeposite = db.MilkDemands
               .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Deposite != 0 && r.Deposite != null)
               //.GroupBy(q => new { q.RetailerId, q.BankId })
               .Select(s => new MilkDemandList
               {
                   DepositeAmountCash = s.Deposite == null ? 0 : s.Deposite,
                   BankName = s.Bank_MSTR.Name,
                   Date = s.Date,
                   RetailerName = s.Retailer_MSTR.RetailerName,
                   RetailerCode = s.Retailer_MSTR.RetailerCode,
                   zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                   RetailerId = s.RetailerId,
                   RouteName = "Milk Entry"
               }).ToList();

                var productDeposite = db.ProductDemands
                    .Where(r => r.AreaId == areaId && r.DateTime == DateFrom && r.Deposite != 0 && r.Deposite != null)
                    //.GroupBy(q => new { q.RetailerId, q.BankId })
                    .Select(s => new MilkDemandList
                    {
                        Date = s.Date,
                        DepositeAmountCash = s.Deposite,
                        BankName = s.Bank_MSTR.Name,
                        RetailerName = s.Retailer_MSTR.RetailerName,
                        RetailerCode = s.Retailer_MSTR.RetailerCode,
                        zoneName = s.Retailer_MSTR.Zone_MSTR.Zone,
                        RouteName = "Product Entry",
                        RetailerId = s.RetailerId
                    }).ToList();


                var depositeDetails = milkDeposite.Concat(productDeposite).ToList();

                var final = depositeDetails.Select(s => new MilkDemandList
                {
                    Date = s.Date,
                    DepositeAmountCash = s.DepositeAmountCash,
                    BankName = s.BankName,
                    RetailerName = s.RetailerName,
                    RetailerCode = s.RetailerCode,
                    zoneName = s.zoneName,
                    RouteName = s.RouteName
                }).ToList();

                return PartialView(final);
            }
        }
        #endregion
    }
}
