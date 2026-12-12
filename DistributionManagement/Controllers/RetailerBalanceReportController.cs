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
    public class RetailerBalanceReportController : Controller
    {
        //
        // GET: /RetailerBalanceReport/

        public ActionResult RetailerBalanceReport()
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
        public ActionResult GetRetailerBalanceDetails(int zoneId, string dateFrom, string dateTo)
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

                var totalRetailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true && r.ZoneCode == zoneId).ToList();
                var MilkDemandDetails = db.MilkDemandDetails.Where(r => r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo && r.MilkDemand.AreaId == areaId && r.MilkDemand.Retailer_MSTR.ZoneCode==zoneId).ToList();
                var ProductDemandDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo && r.ProductDemand.AreaId == areaId && r.ProductDemand.Retailer_MSTR.ZoneCode==zoneId).ToList();

                var getRegSearchDtlsList = totalRetailer.Select(r => new
                                         {

                                             RetailerId = r.Id,
                                             RetailerCode = r.RetailerCode,
                                             RetailerName = r.RetailerName,
                                             RetailerAddress = r.Address,
                                             Zone = r.Zone_MSTR.Zone,
                                            // OpeningBalance = r.FYear_OpeningBalance.Where(s => s.RetailerId == r.Id && s.AreaId == areaId).Select(o => o.OpeningBalance).FirstOrDefault() ?? 0,
                                             OpeningBalance = GetRetailerClosingDetails(r.Id, areaId, dateFrom),
                                             //  MilkPurAmo = r.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                                             //  prodAmoOnly = r.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                                             // prodAmoVat = r.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Vat) ?? 0,
                                               milkDepo = r.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime >= DateFrom && row.DateTime<=DateTo)).Sum(s => s.Deposite) ?? 0,
                                               proDepo = r.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime >= DateFrom && row.DateTime<=DateTo)).Sum(s => s.Deposite) ?? 0,
                                             // depoAmo = r.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.FyId == fYear && row.PartyId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0,
                                             penalAmo = r.RetailerDiscounts.Where(row => row.AreaId == areaId && row.FyId == fYear && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0,

                                             getMilkPurchaseAmont = MilkDemandDetails.Where(row => row.MilkDemand.RetailerId == r.Id).Select(q => new
                                                {
                                                   // Date = q.MilkDemand.Date,
                                                    MilkAmount = ((q.MorningDemand + q.EveningDemand) * q.Rate) ?? 0,
                                                }),

                                             getProductPurchaseAmount = ProductDemandDetails.Where(row => row.ProductDemand.RetailerId == r.Id).Select(q => new
                                          {
                                             // Date = q.ProductDemand.Date,
                                              ProductAmount = (q.Amount + q.Vat) ?? 0,
                                          }),


                                             getPenAmo = r.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime >= DateFrom) && (row.DateTime <= DateTo)
                                                       ).Select(q => new
                                            {
                                                //Date = q.Date,
                                                DiscountAmount = q.DiscountAmount ?? 0
                                            }),


                                         }).ToList();



                ListParty = getRegSearchDtlsList.Select(s => new RetailerLedgerList
                {
                    RetailerCode = s.RetailerCode,
                    RetailerName = s.RetailerName,
                    RetailerAddress = s.RetailerAddress == null ? "NA" : s.RetailerAddress,
                    OpeningBalance = (s.OpeningBalance),
                    MilkAmount = s.getMilkPurchaseAmont.Sum(g => g.MilkAmount),
                    ProductAmount = s.getProductPurchaseAmount.Sum(g => g.ProductAmount),
                    DepositeAmount =s.proDepo+ s.milkDepo,
                    PenaltyAmount = s.getPenAmo.Sum(g => g.DiscountAmount),
                    //ClosingBalance = ((s.OpeningBalance + s.milkDepo + s.proDepo+s.getProductPurchaseAmount.Sum(g => g.DepositeAmount)+s.getMilkPurchaseAmont.Sum(g => g.DepositeAmount))
                    //                  - (s.getMilkPurchaseAmont.Sum(g => g.MilkAmount) + s.getProductPurchaseAmount.Sum(g => g.ProductAmount) + s.getPenAmo.Sum(g => g.DiscountAmount))),
                    //ClosingBalance = (
                    //                   (
                    //                        (s.OpeningBalance + s.milkDepo + s.proDepo) -
                    //                            (s.MilkPurAmo + s.prodAmoOnly + s.prodAmoVat + s.penalAmo)
                    //                    )
                    //              + s.getProductPurchaseAmount.Sum(g => g.DepositeAmount)
                    //              + s.getMilkPurchaseAmont.Sum(g => g.DepositeAmount))
                    //- (s.getMilkPurchaseAmont.Sum(g => g.MilkAmount)
                    //+ s.getProductPurchaseAmount.Sum(g => g.ProductAmount)
                    //+ s.getPenAmo.Sum(g => g.DiscountAmount))
                }).ToList();

                model.ClosingBalanceFinal = (ListParty.Sum(s => s.DepositeAmount) + ListParty.Sum(s => s.OpeningBalance) + ListParty.Sum(s => s.PenaltyAmount)) - (ListParty.Sum(s => s.MilkAmount) + ListParty.Sum(s => s.ProductAmount));
                model.retailerLedgerList = ListParty;

                return View(model);
            }
        }



        private decimal? GetRetailerClosingDetails(long? retailerId, long? areaId, string dateFrom)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                var milkDemand = db.MilkDemands.Where(row =>  row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var productDemand = db.ProductDemands.Where(row => row.RetailerId == retailerId && (row.DateTime < DateFrom));


                var details = db.MilkDemandDetails.Where(row => row.MilkDemand.RetailerId == retailerId
                                            && (row.MilkDemand.DateTime < DateFrom)
                                            ).Select(q =>
                                 new RetailerLedgerList
                                 {
                                     MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                                 });

                //var getProPurAmo = db.ProductDemands.Where(row =>
                //                            row.AreaId == areaId

                //                         && row.RetailerId == retailerId
                //                         && (row.DateTime < DateFrom)

                //                         )
                //          .Select(q =>
                //              new RetailerLedgerList
                //              {
                //                  DateTime = q.DateTime,
                //                  Date = q.Date,
                //                  ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
                //                  // DepositeAmount = q.Deposite
                //              });

                var getProPurAmo = db.ProductDemandDetails.Where(row => row.ProductDemand.RetailerId == retailerId
                                        && (row.ProductDemand.DateTime < DateFrom)

                                        )
                         .Select(q =>
                             new RetailerLedgerList
                             {
                                // DateTime = q.ProductDemand.DateTime,
                                // Date = q.ProductDemand.Date,
                                 ProductAmount = q.Amount + q.Vat,
                                 // DepositeAmount = q.Deposite
                             });



                var getMilkPurAmo = details.Sum(s => s.MilkAmount) ?? 0;

                var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

                var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

                //var prodAmo = prodAmoOnly + prodAmoVat;

                var prodAmo = getProPurAmo.Sum(s => s.ProductAmount) ?? 0;
                var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;

                var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;

                var totDepo = milkDepo + proDepo;

                var depoAmo = db.PartyPayment_Penalty.Where(row =>  row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.RetailerDiscounts.Where(row => row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + (penalAmo));

                return OpeningBalanceFinal;
            }

        }

        public ActionResult RetailerBalance_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerBalance_PDF", new { zone = zoneId, fromDate = dateFrom, toDate = dateTo, finYear = fYear, area = areaId }) { FileName = "Retailer_Balance.pdf" };
            }
            catch
            {
                return RedirectToAction("RetailerBalanceReport");
            }
        }

        [HttpGet]
        public ActionResult RetailerBalance_PDF(int zone, string fromDate, string toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(fromDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(toDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = fromDate;
                ViewBag.dateTo = toDate;
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();

              
           
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();

                var totalRetailer = db.Retailer_MSTR.Where(r => r.AreaId == area && r.IsActive == true && r.ZoneCode == zone).ToList();
                var MilkDemandDetails = db.MilkDemandDetails.Where(r => r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo && r.MilkDemand.AreaId == area && r.MilkDemand.Retailer_MSTR.ZoneCode == zone).ToList();
                var ProductDemandDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.DateTime >= DateFrom && r.ProductDemand.DateTime <= DateTo && r.ProductDemand.AreaId == area && r.ProductDemand.Retailer_MSTR.ZoneCode == zone).ToList();

                var getRegSearchDtlsList = totalRetailer.Select(r => new
                {

                    RetailerId = r.Id,
                    RetailerCode = r.RetailerCode,
                    RetailerName = r.RetailerName,
                    RetailerAddress = r.Address,
                    Zone = r.Zone_MSTR.Zone,
                    // OpeningBalance = r.FYear_OpeningBalance.Where(s => s.RetailerId == r.Id && s.AreaId == areaId).Select(o => o.OpeningBalance).FirstOrDefault() ?? 0,
                    OpeningBalance = GetRetailerClosingDetails(r.Id, area, fromDate),
                    //  MilkPurAmo = r.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                    //  prodAmoOnly = r.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.TotalDemand) ?? 0,
                    // prodAmoVat = r.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Vat) ?? 0,
                    milkDepo = r.MilkDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime >= DateFrom && row.DateTime <= DateTo)).Sum(s => s.Deposite) ?? 0,
                    proDepo = r.ProductDemands.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime >= DateFrom && row.DateTime <= DateTo)).Sum(s => s.Deposite) ?? 0,
                    // depoAmo = r.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.FyId == fYear && row.PartyId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0,
                    penalAmo = r.RetailerDiscounts.Where(row => row.AreaId == area && row.FyId == finYear && row.RetailerId == r.Id && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0,

                    getMilkPurchaseAmont = MilkDemandDetails.Where(row => row.MilkDemand.RetailerId == r.Id).Select(q => new
                    {
                        // Date = q.MilkDemand.Date,
                        MilkAmount = ((q.MorningDemand + q.EveningDemand) * q.Rate) ?? 0,
                    }),

                    getProductPurchaseAmount = ProductDemandDetails.Where(row => row.ProductDemand.RetailerId == r.Id).Select(q => new
                    {
                        // Date = q.ProductDemand.Date,
                        ProductAmount = (q.Amount + q.Vat) ?? 0,
                    }),


                    getPenAmo = r.RetailerDiscounts.Where(row => row.AreaId == area && row.RetailerId == r.Id && (row.DateTime >= DateFrom) && (row.DateTime <= DateTo)
                                                       ).Select(q => new
                                                       {
                                                           //Date = q.Date,
                                                           DiscountAmount = q.DiscountAmount ?? 0
                                                       }),


                }).ToList();



                ListParty = getRegSearchDtlsList.Select(s => new RetailerLedgerList
                {
                    RetailerCode = s.RetailerCode,
                    RetailerName = s.RetailerName,
                    RetailerAddress = s.RetailerAddress == null ? "NA" : s.RetailerAddress,
                    OpeningBalance = (s.OpeningBalance),
                    MilkAmount = s.getMilkPurchaseAmont.Sum(g => g.MilkAmount),
                    ProductAmount = s.getProductPurchaseAmount.Sum(g => g.ProductAmount),
                    DepositeAmount = s.proDepo + s.milkDepo,
                    PenaltyAmount = s.getPenAmo.Sum(g => g.DiscountAmount),
                    //ClosingBalance = ((s.OpeningBalance + s.milkDepo + s.proDepo+s.getProductPurchaseAmount.Sum(g => g.DepositeAmount)+s.getMilkPurchaseAmont.Sum(g => g.DepositeAmount))
                    //                  - (s.getMilkPurchaseAmont.Sum(g => g.MilkAmount) + s.getProductPurchaseAmount.Sum(g => g.ProductAmount) + s.getPenAmo.Sum(g => g.DiscountAmount))),
                    //ClosingBalance = (
                    //                   (
                    //                        (s.OpeningBalance + s.milkDepo + s.proDepo) -
                    //                            (s.MilkPurAmo + s.prodAmoOnly + s.prodAmoVat + s.penalAmo)
                    //                    )
                    //              + s.getProductPurchaseAmount.Sum(g => g.DepositeAmount)
                    //              + s.getMilkPurchaseAmont.Sum(g => g.DepositeAmount))
                    //- (s.getMilkPurchaseAmont.Sum(g => g.MilkAmount)
                    //+ s.getProductPurchaseAmount.Sum(g => g.ProductAmount)
                    //+ s.getPenAmo.Sum(g => g.DiscountAmount))
                }).ToList();

                model.ClosingBalanceFinal = (ListParty.Sum(s => s.DepositeAmount) + ListParty.Sum(s => s.OpeningBalance) + ListParty.Sum(s => s.PenaltyAmount)) - (ListParty.Sum(s => s.MilkAmount) + ListParty.Sum(s => s.ProductAmount));
                model.retailerLedgerList = ListParty;

                return View(model);
            }

        }

    }
}
