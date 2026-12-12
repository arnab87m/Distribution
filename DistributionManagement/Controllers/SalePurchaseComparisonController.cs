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
    public class SalePurchaseComparisonController : Controller
    {
        //
        // GET: /SalePurchaseComparison/

        public ActionResult Comparison()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                List<SelectListItem> li = new List<SelectListItem>();
                li.Add(new SelectListItem { Text = "Purchase", Value = "1" });
                li.Add(new SelectListItem { Text = "Sales", Value = "2" });
                ViewBag.List = li;

                var party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.Party = party;

                return View();
            }
        }

        public ActionResult ComparisonDetails(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId, int salePur)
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
                var x =Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays)+1;
                ComparisonModelView model = new ComparisonModelView();
                List<ComparisonList> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate, salePur,areaId,fYear);
                List<ComparisonList> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, salePur, areaId, fYear);
                var final = getPreviousList.Concat(getCurrentList).ToList();

                var FinalComparison = final.GroupBy(g => new { g.ProductName, g.PackSize, g.UnitDesciption }).Select(s => new ComparisonList
                {
                    BusinessType = s.Select(q => q.BusinessType).FirstOrDefault(),
                    ProductName = s.Key.ProductName,
                    PackSize = s.Key.PackSize,
                    UnitDesciption = s.Key.UnitDesciption,
                    CurQuantity =s.Sum(q => q.CurQuantity),
                    PreQuantity = s.Sum(q => q.PreQuantity),
                    CurAvg = (s.Sum(q => q.CurQuantity)/x),
                    PreAvg = Math.Round(Convert.ToDecimal( s.Sum(q => q.PreQuantity)/x),2),
                    TrendQuantity = s.Sum(q => q.CurQuantity) - s.Sum(q => q.PreQuantity),
                    TrendPercentage =Math.Round(Convert.ToDecimal( s.Sum(q => q.PreQuantity)==0?0:((s.Sum(q => q.CurQuantity) - s.Sum(q => q.PreQuantity)) * 100) / s.Sum(q => q.PreQuantity)),2)
                   
                }).ToList();
                model.listComparison = FinalComparison;
                return View(model);

            }
        }

        private List<ComparisonList> GetPreviousList(int PartyId, string dateFrom, string dateTo, int salpur,int areaId,int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (salpur == 1)
                {
                    var getNonTaxProduct = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                      row.ProductPurchase.AreaId == areaId
                                                    //  && row.ProductPurchase.FyId == fYear
                                                   && row.ProductPurchase.Party_MSTR.Id == PartyId
                                                   && (row.ProductPurchase.DateTime >= DateFrom)
                                                   && (row.ProductPurchase.DateTime <= DateTo)
                                                   ).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ComparisonList
                                        {
                                            BusinessType="P",
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            PreQuantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Where(row =>
                                                     row.MilkPurchase.AreaId == areaId
                                                   //  && row.MilkPurchase.FyId == fYear
                                                  && row.MilkPurchase.Party_MSTR.Id == PartyId
                                                  && (row.MilkPurchase.DateTime >= DateFrom)
                                                  && (row.MilkPurchase.DateTime <= DateTo)
                                                  ).GroupBy(g => g.MilkTypeId)
                                   .Select(q =>
                                       new ComparisonList
                                       {
                                           BusinessType = "M",
                                           ProductName = q.Select(s => s.MilkType_MSTR.MilkType).FirstOrDefault(),
                                           PackSize = 0,
                                           UnitDesciption = "",
                                           PreQuantity = q.Sum(s => s.Quantity)
                                       }).ToList();

                    var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                    var final = nontax.GroupBy(g => new { g.ProductName, g.PackSize, g.UnitDesciption }).Select(q => new ComparisonList
                    {
                        BusinessType=q.Select(s=>s.BusinessType).FirstOrDefault(),
                        ProductName = q.Key.ProductName,
                        PackSize = q.Key.PackSize,
                        UnitDesciption = q.Key.UnitDesciption,
                        PreQuantity = q.Sum(s => s.PreQuantity)
                    }).ToList();

                    return final;

                }

                else {

                    var zoneId = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.ZoneId).FirstOrDefault();
                    var getNonTaxProduct = db.ProductDemandDetails.Include("ProductDemand").Where(row =>
                                                         row.ProductDemand.AreaId == areaId
                                                      //   && row.ProductDemand.FyId == fYear
                                                      && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                                      && (row.ProductDemand.DateTime >= DateFrom)
                                                      && (row.ProductDemand.DateTime <= DateTo)
                                                      ).GroupBy(g => g.ProductId)
                                       .Select(q =>
                                           new ComparisonList
                                           {
                                               BusinessType = "P",
                                               ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                               PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                               UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                               PreQuantity = q.Sum(s => s.Demand)
                                           }).ToList();

                    var getNonTaxMilk = db.MilkDemandDetails.Include("MilkDemand").Where(row =>
                                                     row.MilkDemand.AreaId == areaId
                                                   //  && row.MilkDemand.FyId == fYear
                                                  && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                                  && (row.MilkDemand.DateTime >= DateFrom)
                                                  && (row.MilkDemand.DateTime <= DateTo)
                                                  ).GroupBy(g => g.MilkTypeId)
                                   .Select(q =>
                                       new ComparisonList
                                       {
                                           BusinessType = "M",
                                           ProductName = q.Select(s => s.MilkType_MSTR.MilkType).FirstOrDefault(),
                                           PackSize = 0,
                                           UnitDesciption = "",
                                           PreQuantity = q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand)
                                       }).ToList();

                    var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                    var final = nontax.GroupBy(g => new { g.ProductName, g.PackSize, g.UnitDesciption }).Select(q => new ComparisonList
                    {
                        BusinessType = q.Select(s => s.BusinessType).FirstOrDefault(),
                        ProductName = q.Key.ProductName,
                        PackSize = q.Key.PackSize,
                        UnitDesciption = q.Key.UnitDesciption,
                        PreQuantity = q.Sum(s => s.PreQuantity)
                    }).ToList();

                    return final;
                }

              
            }

        }

        private List<ComparisonList> GetCurrentList(int PartyId, string dateFrom, string dateTo, int salpur,int areaId,int fYear)
        {
       
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
     
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (salpur == 1)
                {
                    var getNonTaxProduct = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                      row.ProductPurchase.AreaId == areaId
                                                   //   && row.ProductPurchase.FyId == fYear
                                                   && row.ProductPurchase.Party_MSTR.Id == PartyId
                                                   && (row.ProductPurchase.DateTime >= DateFrom)
                                                   && (row.ProductPurchase.DateTime <= DateTo)
                                                   ).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ComparisonList
                                        {
                                            BusinessType = "P",
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            CurQuantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Where(row =>
                                                     row.MilkPurchase.AreaId == areaId
                                                 //    && row.MilkPurchase.FyId == fYear
                                                  && row.MilkPurchase.Party_MSTR.Id == PartyId
                                                  && (row.MilkPurchase.DateTime >= DateFrom)
                                                  && (row.MilkPurchase.DateTime <= DateTo)
                                                  ).GroupBy(g => g.MilkTypeId)
                                   .Select(q =>
                                       new ComparisonList
                                       {
                                           BusinessType = "M",
                                           ProductName = q.Select(s => s.MilkType_MSTR.MilkType).FirstOrDefault(),
                                           PackSize = 0,
                                           UnitDesciption = "",
                                           CurQuantity = q.Sum(s => s.Quantity)
                                       }).ToList();

                    var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                    var final = nontax.GroupBy(g => new { g.ProductName, g.PackSize, g.UnitDesciption }).Select(q => new ComparisonList
                    {
                        BusinessType = q.Select(s => s.BusinessType).FirstOrDefault(),
                        ProductName = q.Key.ProductName,
                        PackSize = q.Key.PackSize,
                        UnitDesciption = q.Key.UnitDesciption,
                        CurQuantity = q.Sum(s => s.CurQuantity)
                    }).ToList();

                    return final;

                }

                else
                {

                    var zoneId = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.ZoneId).FirstOrDefault();
                    var getNonTaxProduct = db.ProductDemandDetails.Include("ProductDemand").Where(row =>
                                                         row.ProductDemand.AreaId == areaId
                                                       //  && row.ProductDemand.FyId == fYear
                                                      && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                                      && (row.ProductDemand.DateTime >= DateFrom)
                                                      && (row.ProductDemand.DateTime <= DateTo)
                                                      ).GroupBy(g => g.ProductId)
                                       .Select(q =>
                                           new ComparisonList
                                           {
                                               BusinessType = "P",
                                               ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                               PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                               UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                               CurQuantity = q.Sum(s => s.Demand)
                                           }).ToList();

                    var getNonTaxMilk = db.MilkDemandDetails.Include("MilkDemand").Where(row =>
                                                     row.MilkDemand.AreaId == areaId
                                                 //    && row.MilkDemand.FyId == fYear
                                                  && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                                  && (row.MilkDemand.DateTime >= DateFrom)
                                                  && (row.MilkDemand.DateTime <= DateTo)
                                                  ).GroupBy(g => g.MilkTypeId)
                                   .Select(q =>
                                       new ComparisonList
                                       {
                                           BusinessType = "M",
                                           ProductName = q.Select(s => s.MilkType_MSTR.MilkType).FirstOrDefault(),
                                           PackSize = 0,
                                           UnitDesciption = "",
                                           CurQuantity = q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand)
                                       }).ToList();

                    var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                    var final = nontax.GroupBy(g => new { g.ProductName, g.PackSize, g.UnitDesciption }).Select(q => new ComparisonList
                    {
                        BusinessType = q.Select(s => s.BusinessType).FirstOrDefault(),
                        ProductName = q.Key.ProductName,
                        PackSize = q.Key.PackSize,
                        UnitDesciption = q.Key.UnitDesciption,
                        CurQuantity = q.Sum(s => s.CurQuantity)
                    }).ToList();

                    return final;
                }


            }

        }

        public ActionResult Comparison_PDFLink(string currentFromDate, string currentToDate, string preFromDate, string preToDate, int partyId, int salePur)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("Comparison_PDF", new { partyId = partyId, currentFromDate = currentFromDate, currentToDate = currentToDate, preFromDate = preFromDate, preToDate = preToDate, finYear = fYear, area = areaId, salePur = salePur }) { FileName = "Comarison.pdf" };
            }
            catch
            {
                return RedirectToAction("Comparison");
            }
        }

        [HttpGet]
        public ActionResult Comparison_PDF(int partyId, string currentFromDate, string currentToDate, string preFromDate, string preToDate, int finYear, int area, int salePur)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.currentFrom = currentFromDate;
                ViewBag.currentTo = currentToDate;
                ViewBag.preFrom = preFromDate;
                ViewBag.preTo =preToDate;
                ViewBag.party = db.Party_MSTR.Where(r=>r.Id==partyId).Select(s=>s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                if (salePur == 1)
                {
                    ViewBag.salpur = "Sales";
                }
                else { ViewBag.salpur = "Purchase"; }
                var CurDateFrom = DateTime.ParseExact(currentFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var CurDateTo = DateTime.ParseExact(currentToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateFrom = DateTime.ParseExact(preFromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var PreDateTo = DateTime.ParseExact(preToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
               
                var x = Convert.ToDecimal((CurDateTo - CurDateFrom).TotalDays)+1;
                ComparisonModelView model = new ComparisonModelView();
                List<ComparisonList> getPreviousList = GetPreviousList(partyId, preFromDate, preToDate, salePur,area,finYear);
                List<ComparisonList> getCurrentList = GetCurrentList(partyId, currentFromDate, currentToDate, salePur,area,finYear);
                var final = getPreviousList.Concat(getCurrentList).ToList();

                var FinalComparison = final.GroupBy(g => new { g.ProductName, g.PackSize, g.UnitDesciption }).Select(s => new ComparisonList
                {
                    BusinessType = s.Select(q => q.BusinessType).FirstOrDefault(),
                    ProductName = s.Key.ProductName,
                    PackSize = s.Key.PackSize,
                    UnitDesciption = s.Key.UnitDesciption,
                    CurQuantity = s.Sum(q => q.CurQuantity),
                    PreQuantity = s.Sum(q => q.PreQuantity),
                    CurAvg = (s.Sum(q => q.CurQuantity) / x),
                    PreAvg = Math.Round(Convert.ToDecimal(s.Sum(q => q.PreQuantity) / x), 2),
                    TrendQuantity = s.Sum(q => q.CurQuantity) - s.Sum(q => q.PreQuantity),
                    TrendPercentage = s.Sum(q => q.PreQuantity) == 0 ? 0 : ((s.Sum(q => q.CurQuantity) - s.Sum(q => q.PreQuantity)) * 100) / s.Sum(q => q.PreQuantity)

                }).ToList();
                model.listComparison = FinalComparison;
                return View(model);
            }

        }

    }
}
