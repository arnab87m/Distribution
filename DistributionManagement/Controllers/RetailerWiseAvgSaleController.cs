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
    public class RetailerWiseAvgSaleController : Controller
    {
        //
        // GET: /RetailerWiseAvgSale/

        public ActionResult SaleComparison()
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

        public ActionResult SaleComparisonDetails(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId)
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
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays)+1;
             
                ComparisonModelView model = new ComparisonModelView();
                List<RetailerSalesComparison> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate, areaId,fYear);
                List<RetailerSalesComparison> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, areaId, fYear);
                var final = getPreviousList.Concat(getCurrentList).ToList();

                var FinalComparison = final.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(s => new RetailerSalesComparison
                {
                    RetailerName=s.Key.RetailerCode+" " +s.Key.RetailerName,
                    PreMilkAvg=Math.Round(Convert.ToDecimal( s.Sum(q=>q.PreMilkQuantity)/x),2),
                    PreProductAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2),
                    CurMilkAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2),
                    CurProductAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2),
                    TrendMilkPercent = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2) == 0 ?
                                       Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2) : 
                                       ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2))), //* 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2),
                    TrendProductPercent = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2) == 0
                                          ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2) : 
                                          ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2))) //* 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2)
                }).ToList();

                var AvgFinalComparison = final.GroupBy(g=>g.PartyId).Select(s => new AvgRetailerSalesComparison
                {
                  
                    PreMilkAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2),
                    PreProductAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2),
                    CurMilkAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2),
                    CurProductAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2),
                    TrendMilkPercent = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2) == 0 ?
                                       Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2) :
                                       ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2))), //* 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2),
                    TrendProductPercent = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2) == 0
                                          ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2) :
                                          ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2))) //* 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2)
                }).ToList();


                model.listSaleComparison = FinalComparison;
                model.AvglistSaleComparison = AvgFinalComparison;
                return View(model);

            }

        }


        private List<RetailerSalesComparison> GetPreviousList(int PartyId, string dateFrom, string dateTo,int areaId,int fYear)
        {
           
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
     
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
               
                var zoneId = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.ZoneId).FirstOrDefault();
                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId).ToList();
                var getNonTaxProduct = db.ProductDemandDetails.Include("ProductDemand").Where(row =>
                                                     row.ProductDemand.AreaId == areaId
                                                   //  && row.ProductDemand.FyId == fYear
                                                  && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                                  && (row.ProductDemand.DateTime >= DateFrom)
                                                  && (row.ProductDemand.DateTime <= DateTo)
                                                  ).GroupBy(g => new {g.ProductDemand.Retailer_MSTR.Id})
                                   .Select(q =>
                                       new RetailerSalesComparison
                                       {
                                           Id=q.Key.Id,
                                           //RetailerName = q.Select(s => s.ProductDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                          // RetailerCode = q.Select(s => s.ProductDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                           PreProQuantity = q.Sum(s => s.Demand),
                                       }).ToList();

                var getNonTaxMilk = db.MilkDemandDetails.Include("MilkDemand").Where(row =>
                                                 row.MilkDemand.AreaId == areaId
                                               //  && row.MilkDemand.FyId == fYear
                                              && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                              && (row.MilkDemand.DateTime >= DateFrom)
                                              && (row.MilkDemand.DateTime <= DateTo)
                                              ).GroupBy(g =>new{ g.MilkTypeId,g.MilkDemand.Retailer_MSTR.Id})
                               .Select(q =>
                                   new RetailerSalesComparison
                                   {
                                       Id=q.Key.Id,
                                       //RetailerName = q.Select(s => s.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                      // RetailerCode = q.Select(s => s.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                       PreMilkQuantity = q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand)
                                   }).ToList();

                var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                var final = nontax.GroupBy(g => new { g.Id}).Select(q => new RetailerSalesComparison
                {
PartyId=PartyId,
                 RetailerName = retailer.Where(r=>r.Id==q.Key.Id).Select(s => s.RetailerName).FirstOrDefault(),
                 RetailerCode = retailer.Where(r => r.Id == q.Key.Id).Select(s => s.RetailerCode).FirstOrDefault(),
                 PreMilkQuantity = q.Sum(s => s.PreMilkQuantity),
                 PreProQuantity = q.Sum(s => s.PreProQuantity),
                }).ToList();

                return final;
            }

        }

        private List<RetailerSalesComparison> GetCurrentList(int PartyId, string dateFrom, string dateTo,int areaId,int fYear)
        {
     
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
      
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var zoneId = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.ZoneId).FirstOrDefault();
                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == zoneId).ToList();
                var getNonTaxProduct = db.ProductDemandDetails.Include("ProductDemand").Where(row =>
                                                     row.ProductDemand.AreaId == areaId
                                                  //   && row.ProductDemand.FyId == fYear
                                                  && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                                  && (row.ProductDemand.DateTime >= DateFrom)
                                                  && (row.ProductDemand.DateTime <= DateTo)
                                                 ).GroupBy(g => new { g.ProductDemand.Retailer_MSTR.Id })
                                   .Select(q =>
                                       new RetailerSalesComparison
                                       {
                                           Id = q.Key.Id,
                                           //RetailerName = q.Select(s => s.ProductDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                                          // RetailerCode = q.Select(s => s.ProductDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                                           CurProQuantity = q.Sum(s => s.Demand),
                                       }).ToList();

                var x = db.MilkDemandDetails.Include("MilkDemand").Where(row =>
                                                 row.MilkDemand.AreaId == areaId
                                               //  && row.MilkDemand.FyId == fYear
                                              && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                              && (row.MilkDemand.DateTime >= DateFrom)
                                              && (row.MilkDemand.DateTime <= DateTo));

                var getNonTaxMilk = x.GroupBy(g => new {g.MilkDemand.Retailer_MSTR.Id })
                       .Select(q =>
                           new RetailerSalesComparison
                           {
                               Id = q.Key.Id,
                               // RetailerName = q.Select(s => s.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                               // RetailerCode = q.Select(s => s.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                               CurMilkQuantity = q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand)
                           }).ToList();

                //var getNonTaxMilk = db.MilkDemandDetails.Include("MilkDemand").Where(row =>
                //                                 row.MilkDemand.AreaId == areaId
                //                                 && row.MilkDemand.FyId == fYear
                //                              && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                //                              && (row.MilkDemand.DateTime >= DateFrom)
                //                              && (row.MilkDemand.DateTime <= DateTo)
                //                               ).GroupBy(g => new { g.MilkTypeId, g.MilkDemand.Retailer_MSTR.Id })
                //               .Select(q =>
                //                   new RetailerSalesComparison
                //                   {
                //                       Id = q.Key.Id,
                //                      // RetailerName = q.Select(s => s.MilkDemand.Retailer_MSTR.RetailerName).FirstOrDefault(),
                //                      // RetailerCode = q.Select(s => s.MilkDemand.Retailer_MSTR.RetailerCode).FirstOrDefault(),
                //                       CurMilkQuantity = q.Sum(s => s.MorningDemand) + q.Sum(s => s.MorningDemand)
                //                   }).ToList();

                var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                var final = nontax.GroupBy(g => new { g.Id}).Select(q => new RetailerSalesComparison
                {

                    //RetailerName = q.Key.RetailerName,
                   // RetailerCode = q.Key.RetailerCode,
                    RetailerName = retailer.Where(r => r.Id == q.Key.Id).Select(s => s.RetailerName).FirstOrDefault(),
                    RetailerCode = retailer.Where(r => r.Id == q.Key.Id).Select(s => s.RetailerCode).FirstOrDefault(),
                    CurMilkQuantity = q.Sum(s => s.CurMilkQuantity),
                    CurProQuantity = q.Sum(s => s.CurProQuantity),
                    PartyId = PartyId,
                }).ToList();

                return final;
            }

        }

        public ActionResult SaleComparison_PDFLink(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("SaleComparison_PDF", new { currentFromDate = currentFromDate, currentToDate = currentToDate, preFromDate = preFromDate,preToDate=preToDate,partyId=partyId, finYear = fYear, area = areaId }) { FileName = "ZoneWiseProductSales.pdf" };
            }
            catch
            {
                return RedirectToAction("SaleComparison");
            }
        }

        [HttpGet]
        public ActionResult SaleComparison_PDF(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId, int finYear, int area)
        {
            ViewBag.currentFromDate = currentFromDate;
            ViewBag.currentToDate = currentToDate;
            ViewBag.preFromDate = preFromDate;
            ViewBag.preToDate = preToDate;
          

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var CurDateFrom = DateTime.ParseExact(currentFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(currentToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateFrom = DateTime.ParseExact(preFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateTo = DateTime.ParseExact(preToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays)+1;
                ComparisonModelView model = new ComparisonModelView();
                List<RetailerSalesComparison> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate, area, finYear);
                List<RetailerSalesComparison> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, area, finYear);
                var final = getPreviousList.Concat(getCurrentList).ToList();

                var FinalComparison = final.GroupBy(g => new { g.RetailerName, g.RetailerCode }).Select(s => new RetailerSalesComparison
                {
                    RetailerName = s.Key.RetailerCode + " " + s.Key.RetailerName,
                    PreMilkAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2),
                    PreProductAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2),
                    CurMilkAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2),
                    CurProductAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2),
                    TrendMilkPercent = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2) == 0 ?
                                       Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2) :
                                       ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurMilkQuantity) / x), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2))), //* 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreMilkQuantity) / x), 2),
                    TrendProductPercent = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2) == 0
                                          ? Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2) :
                                          ((Math.Round(Convert.ToDecimal(s.Sum(q => q.CurProQuantity) / x), 2) - Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2))) //* 100) / Math.Round(Convert.ToDecimal(s.Sum(q => q.PreProQuantity) / x), 2)
                }).ToList();
                model.listSaleComparison = FinalComparison;
                return View(model);

            }

        }

    }
}
