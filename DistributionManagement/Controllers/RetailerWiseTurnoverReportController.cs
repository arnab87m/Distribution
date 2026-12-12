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
    public class RetailerWiseTurnoverReportController : Controller
    {
        //
        // GET: /RetailerWiseTurnoverReport/

        public ActionResult Turnover()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.Party = party;
                return View();
            }
        }

        public ActionResult TurnoverDetails(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var CurDateFrom = DateTime.ParseExact(currentFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(currentToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateFrom = DateTime.ParseExact(preFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateTo = DateTime.ParseExact(preToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays);
                ComparisonModelView model = new ComparisonModelView();
                List<TurnOver> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate,areaId,fYear);
                List<TurnOver> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, areaId, fYear);
                var final = getPreviousList.Concat(getCurrentList).ToList();

                var FinalComparison = final.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(s => new TurnOver
                {
                    RetailerName = s.Key.RetailerCode + " " + s.Key.RetailerName,
                    CurMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2),
                    CurProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2),
                    PreMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2),
                    PreProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2),
                    TrendMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2) == 0 ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2) : ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2)) * 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2),
                    TrendProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2) == 0 ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2) : ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2)) * 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2)
                }).ToList();
                model.listTurnOver = FinalComparison;
                return View(model);

            }

        }


        private List<TurnOver> GetPreviousList(int PartyId, string dateFrom, string dateTo,int areaId,int fYear)
        {
           
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
    
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var zoneId = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.ZoneId).FirstOrDefault();
                var getNonTaxProduct = db.ProductDemands.Where(row =>
                                                     row.AreaId == areaId
                                                    // && row.FyId == fYear
                                                  && row.Retailer_MSTR.ZoneCode == zoneId
                                                  && (row.DateTime >= DateFrom)
                                                  && (row.DateTime <= DateTo)
                                                  ).GroupBy(g => g.RetailerId)
                                   .Select(q =>
                                       new TurnOver
                                       {
                                           RetailerName = q.Select(s => s.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                           RetailerCode = q.Select(s => s.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                           PreProductValue = q.Sum(s => s.TotalDemand) + q.Sum(s => s.Vat)
                                       }).ToList();

                var getNonTaxMilk = db.MilkDemands.Where(row =>
                                                 row.AreaId == areaId
                                                // && row.FyId == fYear
                                              && row.Retailer_MSTR.ZoneCode == zoneId
                                              && (row.DateTime >= DateFrom)
                                              && (row.DateTime <= DateTo)
                                              ).GroupBy(g => g.RetailerId)
                               .Select(q =>
                                   new TurnOver
                                   {
                                       RetailerName = q.Select(s => s.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                       RetailerCode = q.Select(s => s.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                       PreMilkValue = q.Sum(s => s.TotalDemand)
                                   }).ToList();

                var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                var final = nontax.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(q => new TurnOver
                {

                    RetailerName = q.Key.RetailerName,
                    RetailerCode = q.Key.RetailerCode,
                    PreMilkValue = q.Sum(s => s.PreMilkValue),
                    PreProductValue = q.Sum(s => s.PreProductValue),
                }).ToList();

                return final;
            }

        }

        private List<TurnOver> GetCurrentList(int PartyId, string dateFrom, string dateTo,int areaId,int fYear)
        {
           
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
     
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var zoneId = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.ZoneId).FirstOrDefault();
                var getNonTaxProduct = db.ProductDemands.Where(row =>
                                                    row.AreaId == areaId
                                                  //  && row.FyId == fYear
                                                 && row.Retailer_MSTR.ZoneCode == zoneId
                                                 && (row.DateTime >= DateFrom)
                                                 && (row.DateTime <= DateTo)
                                                 ).GroupBy(g => g.RetailerId)
                                  .Select(q =>
                                      new TurnOver
                                      {
                                          RetailerName = q.Select(s => s.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                          RetailerCode = q.Select(s => s.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                          CurProductValue = q.Sum(s => s.TotalDemand) + q.Sum(s => s.Vat)
                                      }).ToList();

                var getNonTaxMilk = db.MilkDemands.Where(row =>
                                                 row.AreaId == areaId
                                               //  && row.FyId == fYear
                                              && row.Retailer_MSTR.ZoneCode == zoneId
                                              && (row.DateTime >= DateFrom)
                                              && (row.DateTime <= DateTo)
                                              ).GroupBy(g => g.RetailerId)
                               .Select(q =>
                                   new TurnOver
                                   {
                                       RetailerName = q.Select(s => s.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                       RetailerCode = q.Select(s => s.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                       CurMilkValue = q.Sum(s => s.TotalDemand)
                                   }).ToList();


                var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                var final = nontax.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(q => new TurnOver
                {

                    RetailerName = q.Key.RetailerName,
                    RetailerCode = q.Key.RetailerCode,
                    CurMilkValue = q.Sum(s => s.CurMilkValue),
                    CurProductValue = q.Sum(s => s.CurProductValue),
                }).ToList();

                return final;
            }

        }

        public ActionResult Turnover_PDFLink(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("Turnover_PDF", new { currentFromDate = currentFromDate, currentToDate = currentToDate, preFromDate = preFromDate, preToDate = preToDate, partyId = partyId, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("Turnover");
            }
        }

        [HttpGet]
        public ActionResult Turnover_PDF(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId, int finYear, int area)
        {
            ViewBag.currentFromDate = currentFromDate;
            ViewBag.currentToDate = currentToDate;
            ViewBag.preFromDate = preFromDate;
            ViewBag.preToDate = preToDate;

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                ViewBag.party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var CurDateFrom = DateTime.ParseExact(currentFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(currentToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateFrom = DateTime.ParseExact(preFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateTo = DateTime.ParseExact(preToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
          
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays);
                ComparisonModelView model = new ComparisonModelView();
                List<TurnOver> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate, area, finYear);
                List<TurnOver> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, area, finYear);
                var final = getPreviousList.Concat(getCurrentList).ToList();

                var FinalComparison = final.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(s => new TurnOver
                {
                    RetailerName = s.Key.RetailerCode + " " + s.Key.RetailerName,
                    CurMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2),
                    CurProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2),
                    PreMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2),
                    PreProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2),
                    TrendMilkValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2) == 0 ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2) : ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkValue)), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2)) * 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkValue)), 2),
                    TrendProductValue = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2) == 0 ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2) : ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProductValue)), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2)) * 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProductValue)), 2)
                }).ToList();
                model.listTurnOver = FinalComparison;
                return View(model);

            }

        }

    }
}
