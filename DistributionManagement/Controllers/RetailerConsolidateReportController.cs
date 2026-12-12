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
    public class RetailerConsolidateReportController : Controller
    {
        //
        // GET: /RetailerConsolidateReport/

        public ActionResult RetailerConsoleReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);

                return View();
            }
        }



        public ActionResult RetailerConsoleReportDetails(int retailerId, string dateFrom, string dateTo)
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


                List<RetailerLedgerList> getMilkDtls = GetetailerMilkDetails(retailerId, dateFrom, dateTo,areaId,fYear);
                List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId, dateFrom, dateTo,areaId,fYear);


                List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                {
                    DateTime=s.Select(g=>g.DateTime).FirstOrDefault(),
                    Date = s.Key,
                    MilkeveningDemand = s.Sum(g => g.MilkeveningDemand),
                    MilkMorningDemand = s.Sum(g => g.MilkMorningDemand),
                    ProductDemand = s.Sum(g => g.ProductDemand)
                }).OrderBy(o=>o.DateTime).ToList();

                model.retailerLedgerList = final;
                return View(model);
            }
        }



        private List<RetailerLedgerList> GetetailerMilkDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {
           
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
         
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getMilkPurAmo = db.MilkDemands.Where(row =>
                                                  row.AreaId == areaId
                                                  && row.FyId == fYear
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime=q.DateTime,
                                        Date = q.Date,
                                        MilkMorningDemand = q.MilkDemandDetails.Sum(s => s.MorningDemand),
                                        MilkeveningDemand = q.MilkDemandDetails.Sum(s => s.EveningDemand)
                                    }).ToList();
                return getMilkPurAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerProductDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {
          
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
     
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPurAmo = db.ProductDemands.Where(row =>
                                                  row.AreaId == areaId
                                                  && row.FyId == fYear
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime=q.DateTime,
                                        Date = q.Date,
                                        ProductDemand = q.ProductDemandDetails.Sum(s => s.Demand)
                                    }).ToList();
                return getProPurAmo;
            }

        }


        public ActionResult RetailerConsoleReport_PDFLink(int retailerId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerConsoleReport_PDF", new { retailerId = retailerId, fromDate = dateFrom, toDate = dateTo, finYear = fYear, area = areaId }) { FileName = "PartyLedger.pdf" };
            }
            catch
            {
                return RedirectToAction("RetailerConsoleReport");
            }
        }

        [HttpGet]
        public ActionResult RetailerConsoleReport_PDF(int retailerId, string fromDate, string toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = fromDate;
                ViewBag.dateTo = toDate;
                ViewBag.RetailerCode = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerCode).FirstOrDefault();
                ViewBag.RetailerName = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerName).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();


                List<RetailerLedgerList> getMilkDtls = GetetailerMilkDetails(retailerId, fromDate, toDate,area,finYear);
                List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId, fromDate, toDate,area,finYear);


                List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                {
                    DateTime=s.Select(g=>g.DateTime).FirstOrDefault(),
                    Date = s.Key,
                    MilkeveningDemand = s.Sum(g => g.MilkeveningDemand),
                    MilkMorningDemand = s.Sum(g => g.MilkMorningDemand),
                    ProductDemand = s.Sum(g => g.ProductDemand)
                }).OrderBy(o=>o.DateTime).ToList();

                model.retailerLedgerList = final;
                return View(model);
            }

        }

        //public ActionResult Console_PDFLink(int retailerId, string dateFrom, string dateTo)
        //{
        //    long areaId = Convert.ToInt32(Session["areaid"]);
        //    int fYear = Convert.ToInt32(Session["fid"]);
        //    try
        //    {
        //        return new ActionAsPdf("Turnover_PDF", new { retailerId = retailerId, dateFrom = dateFrom, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
        //    }
        //    catch
        //    {
        //        return RedirectToAction("Turnover");
        //    }
        //}

        //[HttpGet]
        //public ActionResult Console_PDF(int retailerId, string dateFrom, string dateTo, int finYear, int area)
        //{
        //    ViewBag.currentFromDate = currentFromDate;
        //    ViewBag.currentToDate = currentToDate;
        //    ViewBag.preFromDate = preFromDate;
        //    ViewBag.preToDate = preToDate;

        //    using (sinhamarketingEntities db = new sinhamarketingEntities())
        //    {
        //        ViewBag.party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
        //        var culture = "es-AR";
        //        string dateFormat = "dd/MM/yyyy";
        //        var CurDateFrom = DateTime.ParseExact(currentFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
        //        var CurDateTo = DateTime.ParseExact(currentToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
        //        var PreDateFrom = DateTime.ParseExact(preFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
        //        var PreDateTo = DateTime.ParseExact(preToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));

        //        var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays);
        //        ComparisonModelView model = new ComparisonModelView();
        //        List<TurnOver> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate, area, finYear);
        //        List<TurnOver> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, area, finYear);
        //        var final = getPreviousList.Concat(getCurrentList).ToList();

        //        var FinalComparison = final.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(s => new TurnOver
        //        {
        //            RetailerName = s.Key.RetailerCode + " " + s.Key.RetailerName,
        //            CurMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2),
        //            CurProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2),
        //            PreMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2),
        //            PreProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2),
        //            TrendMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2) == 0 ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2) : ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2)) * 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2),
        //            TrendProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2) == 0 ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2) : ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2)) * 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2)
        //        }).ToList();
        //        model.listTurnOver = FinalComparison;
        //        return View(model);

        //    }

        //}



    }
}
