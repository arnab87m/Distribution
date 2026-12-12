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
using System.Drawing;
using Rotativa.Options;
using System.Data.Entity.Validation;

namespace DistributionManagement.Controllers
{
    public class LedgerReportController : Controller
    {
        //
        // GET: /LedgerReport/

        #region PARTY LEDGER
        public ActionResult CreatePartyLedger()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;
                return View();
            }
        }

        public ActionResult GetPartyLedgerDetails(int partyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                PartyLedgerModelView model = new PartyLedgerModelView();
                List<PartyLedgerList> ListParty = new List<PartyLedgerList>();

                ViewBag.fromDate = dateFrom;
                ViewBag.toDate = dateTo;
                ViewBag.party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();

                decimal? getCloDtls = GetClosingDetails(partyId, dateFrom, areaId, fYear);
                List<PartyLedgerList> getMilkDtls = GetMilkDetails(partyId, dateFrom, dateTo, areaId, fYear);
                List<PartyLedgerList> getProductDtls = GetProductDetails(partyId, dateFrom, dateTo, areaId, fYear);
                List<PartyLedgerList> getIceDtls = GetIceCreamDetails(partyId, dateFrom, dateTo, areaId, fYear);
                List<PartyLedgerList> getPenaltyDtls = GetPenaltyDetails(partyId, dateFrom, dateTo, areaId, fYear);
                List<PartyLedgerList> getDepositeDtls = GetDepositeDetails(partyId, dateFrom, dateTo, areaId, fYear);
                List<PartyLedgerList> concatList = getMilkDtls.Concat(getProductDtls).Concat(getIceDtls)
                    .Concat(getPenaltyDtls).Concat(getDepositeDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => new { g.Date, g.DateTime }).Select(s => new PartyLedgerList
                {
                    DateTime = s.Key.DateTime,
                    Date = s.Key.Date,
                    MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                    ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                    PenaltyAmount = s.Sum(q => q.PenaltyAmount) ?? 0,
                    IceCreamAmount = s.Sum(q => q.IceCreamAmount) ?? 0,
                    DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                    CalculateBalance = (s.Sum(q => q.MilkAmount) + s.Sum(q => q.ProductAmount) + s.Sum(q => q.PenaltyAmount)) - s.Sum(q => q.DepositeAmount)
                }).OrderBy(o => o.DateTime).ToList();

                model.OpeningBalanceFinal = getCloDtls;
                model.partyLedgerList = final;
                return View(model);
            }
        }

        private decimal? GetClosingDetails(int partyId, string dateFrom, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var openingBal = db.OpeningBalances.Where(r => r.PartyId == partyId && r.AreaId == areaId).Select(s => s.OpeningBalance1).FirstOrDefault() ?? 0;

                var getMilkPurAmo = db.MilkPurchases.Where(row => row.AreaId == areaId && row.PartyId == partyId && (row.DateTime < DateFrom)).Sum(s => s.TotalPurchaseAmount) ?? 0;

                var prodAmo = db.ProductPurchases.Where(row => row.AreaId == areaId && row.PartyId == partyId && (row.DateTime < DateFrom)).Sum(s => s.GrandTotal) ?? 0;

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == partyId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == partyId && (row.DateTime < DateFrom)).Sum(s => s.Penalty) ?? 0;

                var OpeningBalanceFinal = (openingBal + depoAmo) - (getMilkPurAmo + prodAmo + penalAmo);

                return OpeningBalanceFinal;
            }

        }
        private List<PartyLedgerList> GetMilkDetails(int partyId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getMilkPurAmo = db.MilkPurchases.Where(row =>
                                                  row.AreaId == areaId
                                               // && row.FyId == fYear
                                               && row.PartyId == partyId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new PartyLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        MilkAmount = q.TotalPurchaseAmount
                                    }).ToList();
                return getMilkPurAmo;
            }

        }

        private List<PartyLedgerList> GetProductDetails(int partyId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPurAmo = db.ProductPurchases.Where(row =>
                                                  row.AreaId == areaId
                                               // && row.FyId == fYear
                                               && row.PartyId == partyId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new PartyLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        ProductAmount = q.GrandTotal
                                    }).ToList();
                return getProPurAmo;
            }

        }

        private List<PartyLedgerList> GetIceCreamDetails(int partyId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPurAmo = db.IceCreamPurchases.Where(row =>
                                                  row.AreaId == areaId
                                               // && row.FyId == fYear
                                               && row.PartyId == partyId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new PartyLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        IceCreamAmount = q.GrandTotal
                                    }).ToList();
                return getProPurAmo;
            }

        }

        private List<PartyLedgerList> GetPenaltyDetails(int partyId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getPenAmo = db.PartyPayment_Penalty.Where(row =>
                                                  row.AreaId == areaId
                                               //  && row.FyId == fYear
                                               && row.PartyId == partyId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new PartyLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        PenaltyAmount = q.Penalty
                                    }).ToList();
                return getPenAmo;
            }

        }

        private List<PartyLedgerList> GetDepositeDetails(int partyId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getDepoAmo = db.PartyPayment_Penalty.Where(row =>
                                                  row.AreaId == areaId
                                               //&& row.FyId == fYear
                                               && row.PartyId == partyId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new PartyLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        DepositeAmount = q.Deposite
                                    }).ToList();
                return getDepoAmo;
            }

        }

        public ActionResult PartyLedger_PDFLink(int partyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("PartyLedger_PDF", new { partyId = partyId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, area = areaId }) { FileName = "PartyLedger.pdf" };
            }
            catch
            {
                return RedirectToAction("CreatePartyLedger");
            }
        }

        [HttpGet]
        public ActionResult PartyLedger_PDF(int partyId, DateTime fromDate, DateTime toDate, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.fromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.toDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                var dateFrom = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();

                PartyLedgerModelView model = new PartyLedgerModelView();
                List<PartyLedgerList> ListParty = new List<PartyLedgerList>();

                decimal? getCloDtls = GetClosingDetails(partyId, dateFrom, area, finYear);
                List<PartyLedgerList> getMilkDtls = GetMilkDetails(partyId, dateFrom, dateTo, area, finYear);
                List<PartyLedgerList> getProductDtls = GetProductDetails(partyId, dateFrom, dateTo, area, finYear);
                List<PartyLedgerList> getPenaltyDtls = GetPenaltyDetails(partyId, dateFrom, dateTo, area, finYear);
                List<PartyLedgerList> getDepositeDtls = GetDepositeDetails(partyId, dateFrom, dateTo, area, finYear);
                List<PartyLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                    .Concat(getPenaltyDtls).Concat(getDepositeDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => new { g.Date, g.DateTime }).Select(s => new PartyLedgerList
                {

                    Date = s.Key.Date,
                    DateTime = s.Key.DateTime,
                    MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                    ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                    PenaltyAmount = s.Sum(q => q.PenaltyAmount) ?? 0,
                    DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                    CalculateBalance = (s.Sum(q => q.MilkAmount) + s.Sum(q => q.ProductAmount) + s.Sum(q => q.PenaltyAmount)) - s.Sum(q => q.DepositeAmount)
                }).OrderBy(o => o.DateTime).ToList();


                model.OpeningBalanceFinal = getCloDtls;
                model.partyLedgerList = final;
                return View(model);
            }

        }
        #endregion


        #region RETAILER LEDGER
        public ActionResult CreateRetailerLedger(string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            return View();
        }

        public ActionResult RetailerOwnLedger()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var userId = Convert.ToInt32(Session["userid"]);
                var retailerCode = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.RetailerCode).FirstOrDefault();
                var retailerId = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.RetailerCode == retailerCode).Select(s => s.Id).FirstOrDefault();
                ViewBag.ReatailerCode = retailerCode;
                ViewBag.ReatailerId = retailerId;
                return View();
            }
        }

        public JsonResult chkRetailerDtls(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var retailer = db.Retailer_MSTR.Where(p => p.Id == id && p.AreaId == areaId)
                                       .Select(p => new
                                       {
                                           RetailerCode = p.RetailerCode,
                                           RetailerName = p.RetailerName,
                                           Id = p.Id,
                                       }).FirstOrDefault();
                return Json(retailer, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetRetailerLedgerDetails(int retailerId, string dateFrom, string dateTo)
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

                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.RetailerCode = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerCode).FirstOrDefault();
                ViewBag.RetailerName = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerName).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();


                List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                List<RetailerLedgerList> getDepositeDtls = GetRetailerDepositeDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                decimal? getCloDtls = GetRetailerClosingDetails(retailerId, dateFrom, areaId, fYear);
                // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                    .Concat(getPenaltyDtls).Concat(getDepositeDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => new { g.Date, g.DateTime }).Select(s => new RetailerLedgerList
                {
                    DateTime = s.Key.DateTime,
                    Date = s.Key.Date,
                    MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                    ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                    DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                    DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                    CalculateBalance = (s.Sum(q => q.MilkAmount) + s.Sum(q => q.ProductAmount) - (-s.Sum(q => q.DiscountAmount))) - s.Sum(q => q.DepositeAmount),
                    FromDate = dateFrom,
                    ToDate = dateTo,
                    RetailerId = retailerId
                }).OrderBy(o => o.DateTime).ToList();

                //==========================================MILK TYPE WISE REPORT===================

                List<MilkDemandList> milkDemandList = new List<MilkDemandList>();

                List<MilkDemandDetail> milkDetail = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                   .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                   .ToList();
                   


                var mordemandDetails = milkDetail
                   .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                   .Select(s => new MilkDemandList
                   {
                       dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                       MilkType = s.Key.MilkType,
                       ShiftType = "M",
                       MorningDemand = s.Sum(d => d.MorningDemand),
                       // EveningDemand = s.Sum(d => d.EveningDemand),
                       Date = s.Key.Date
                   }).OrderBy(o => o.dateTime).ToList();

                var evendemandDetails = milkDetail
                       .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                       .Select(s => new MilkDemandList
                       {
                           dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                           MilkType = s.Key.MilkType,
                           ShiftType = "E",
                           MorningDemand = s.Sum(d => d.EveningDemand),
                           // EveningDemand = s.Sum(d => d.EveningDemand),
                           Date = s.Key.Date
                       }).OrderBy(o => o.dateTime).ToList();
                var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.dateTime).ToList();
                model.milkDemandList = demandDetails;



                //var getPartyList = db.Party_MSTR.Where(r => r.AreaId == areaId && r.Id == partyId)
                //    .Select(s => new
                //    {
                //        Milk = s.MilkPurchases.Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo).Select(q => new { MilkAmount = q.TotalPurchaseAmount, date = q.DateTime }),
                //        Product = s.ProductPurchases.Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo).Select(q => new { ProductAmount = q.TotalDemand, date = q.DateTime }),
                //        Penalty = s.PartyPayment_Penalty.Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo).Select(q => new { PenaltyAmount = q.Penalty, date = q.DateTime }),
                //        Deposite = s.PartyPayment_Penalty.Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo).Select(q => new { DepositeAmount = q.Deposite, date = q.DateTime })
                //    }).ToList();
                model.OpeningBalanceFinal = getCloDtls;
                model.retailerLedgerList = final;
                return View(model);
            }
        }


        private decimal? GetRetailerClosingDetails(int retailerId, string dateFrom, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));


                var details = db.MilkDemandDetails.Where(row =>
                                               row.MilkDemand.AreaId == areaId
                                            // && row.MilkDemand.FyId == fYear
                                            && row.MilkDemand.RetailerId == retailerId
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

                var getProPurAmo = db.ProductDemandDetails.Where(row =>
                                           row.ProductDemand.AreaId == areaId

                                        && row.ProductDemand.RetailerId == retailerId
                                        && (row.ProductDemand.DateTime < DateFrom)

                                        )
                         .Select(q =>
                             new RetailerLedgerList
                             {
                                 DateTime = q.ProductDemand.DateTime,
                                 Date = q.ProductDemand.Date,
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

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + (penalAmo));

                return OpeningBalanceFinal;
            }

        }
        private List<RetailerLedgerList> GetRetailerMilkDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                //var totalAmount = 0;
                var details = db.MilkDemandDetails.Where(row =>
                                                  row.MilkDemand.AreaId == areaId
                                               // && row.MilkDemand.FyId == fYear
                                               && row.MilkDemand.RetailerId == retailerId
                                               && (row.MilkDemand.DateTime >= DateFrom)
                                               && (row.MilkDemand.DateTime <= DateTo)
                                               ).Select(q =>
                                    new RetailerLedgerList
                                    {
                                        //DepositeAmount = q.MilkDemand.Deposite,
                                        DateTime = q.MilkDemand.DateTime,
                                        Date = q.MilkDemand.Date,
                                        Id = q.MilkDemandId,
                                        MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                                    }).ToList();

                var getMilkPurAmo = details.GroupBy(g => g.DateTime)
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        //DepositeAmount = q.Where(r => r.DepositeAmount != 0).FirstOrDefault() == null ? 0 : q.Where(r => r.DepositeAmount != 0).FirstOrDefault().DepositeAmount,
                                        DateTime = q.FirstOrDefault().DateTime,
                                        Date = q.FirstOrDefault().Date,
                                        Id = q.FirstOrDefault().Id,
                                        MilkAmount = q.Sum(s => s.MilkAmount)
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

                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
                                        // DepositeAmount = q.Deposite
                                    }).ToList();
                return getProPurAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerDiscountDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getPenAmo = db.RetailerDiscounts.Where(row =>
                                                  row.AreaId == areaId

                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        DiscountAmount = q.DiscountAmount
                                    }).ToList();
                return getPenAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerDepositeDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getDepAmo = db.MilkDemands.Where(row =>
                                                  row.AreaId == areaId
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        DepositeAmount = q.Deposite
                                    }).ToList();

                var getDepAmo_Pro = db.ProductDemands.Where(row =>
                                                 row.AreaId == areaId
                                              && row.RetailerId == retailerId
                                              && (row.DateTime >= DateFrom)
                                              && (row.DateTime <= DateTo)
                                              )
                               .Select(q =>
                                   new RetailerLedgerList
                                   {
                                       DateTime = q.DateTime,
                                       Date = q.Date,
                                       DepositeAmount = q.Deposite
                                   }).ToList();
                List<RetailerLedgerList> depoList = getDepAmo.Concat(getDepAmo_Pro).ToList();
                // getDepAmo.Concat(getDepAmo_Pro).ToList();
                return depoList;
            }

        }


        public ActionResult RetailerLedger_PDFLink(int retailerId, string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {

                return new ActionAsPdf("RetailerLedger_PDF", new { retailerId = retailerId, fromDate = dateFrom, toDate = dateTo, finYear = fYear, area = areaId })
                {
                    FileName = "RetailerLedger.pdf",
                    PageSize = Rotativa.Options.Size.A4,
                    PageOrientation = Orientation.Landscape,
                    PageMargins = { Left = 10, Right = 10 }
                };
            }
            catch
            {
                return RedirectToAction("CreateRetailerLedger");
            }
        }

        [HttpGet]
        public ActionResult RetailerLedger_PDF(int retailerId, string fromDate, string toDate, int finYear, int area)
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

                decimal? getCloDtls = GetRetailerClosingDetails(retailerId, fromDate, area, finYear);
                List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetails(retailerId, fromDate, toDate, area, finYear);
                List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId, fromDate, toDate, area, finYear);
                List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetails(retailerId, fromDate, toDate, area, finYear);
                // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                    .Concat(getPenaltyDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                {
                    Date = s.Key,
                    MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                    ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                    DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                    DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                    CalculateBalance = (s.Sum(q => q.MilkAmount) + s.Sum(q => q.ProductAmount) - s.Sum(q => q.DiscountAmount)) - s.Sum(q => q.DepositeAmount)
                }).ToList();

                model.OpeningBalanceFinal = getCloDtls;
                model.retailerLedgerList = final;
                return View(model);
            }

        }


        #endregion

        #region All RETAILER LEDGER


        private decimal? GetRetailerClosingDetailsALL(long retailerId, string dateFrom, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                //var milkdemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.FyId == fYear && row.RetailerId == retailerId && (row.DateTime < DateFrom)).ToList();
                //var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.FyId == fYear && row.RetailerId == retailerId && (row.DateTime < DateFrom)).ToList();
                //var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId && r.FYearId == fYear).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;

                //var getMilkPurAmo = milkdemand.Sum(s => s.TotalDemand) ?? 0;

                //var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

                //var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

                //var prodAmo = prodAmoOnly + prodAmoVat;

                //var milkDepo = milkdemand.Sum(s => s.Deposite) ?? 0;

                //var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;

                //var totDepo = milkDepo + proDepo;

                //var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.FyId == fYear && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                //var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.FyId == fYear && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                //var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + penalAmo);

                var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var getMilkPurAmo = milkDemand.Sum(s => s.TotalDemand) ?? 0;

                var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

                var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

                var prodAmo = prodAmoOnly + prodAmoVat;

                var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;

                var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;

                var totDepo = milkDepo + proDepo;

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + penalAmo);

                return OpeningBalanceFinal;
            }

        }
        private List<RetailerLedgerList> GetRetailerMilkDetailsALL(long retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getMilkPurAmo = db.MilkDemands.Where(row =>
                                                  row.AreaId == areaId
                                               // && row.FyId == fYear
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        RetailerId = retailerId,
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        MilkAmount = q.TotalDemand == null ? 0 : q.TotalDemand,
                                        DepositeAmount = q.Deposite == null ? 0 : q.Deposite
                                    }).ToList();
                return getMilkPurAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerProductDetailsALL(long retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPurAmo = db.ProductDemands.Where(row =>
                                                  row.AreaId == areaId
                                               //&& row.FyId == fYear
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        RetailerId = retailerId,
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
                                        DepositeAmount = q.Deposite == null ? 0 : q.Deposite
                                    }).ToList();
                return getProPurAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerDiscountDetailsALL(long retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getPenAmo = db.RetailerDiscounts.Where(row =>
                                                  row.AreaId == areaId
                                               //&& row.FyId == fYear
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        RetailerId = retailerId,
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        DiscountAmount = q.DiscountAmount == null ? 0 : q.DiscountAmount
                                    }).ToList();
                return getPenAmo;
            }

        }


        public ActionResult RetailerLedger_PDFLinkALL(string dateFrom, string dateTo)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("RetailerLedger_PDFALL", new { fromDate = dateFrom, toDate = dateTo, finYear = fYear, area = areaId }) { FileName = "RetailerKedgerAll.pdf" };
            }
            catch
            {
                return RedirectToAction("CreateRetailerLedger");
            }
        }

        [HttpGet]
        public ActionResult RetailerLedger_PDFALL(string fromDate, string toDate, int finYear, int area)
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
                List<RetailerLedgerModelView> model = new List<RetailerLedgerModelView>();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();
                var retailerList = db.Retailer_MSTR.Where(r => r.AreaId == area).ToList();
                try
                {
                    foreach (var item in retailerList)
                    {

                        int retailerId = Convert.ToInt32(item.Id);
                        decimal? getCloDtls = GetRetailerClosingDetails(retailerId, fromDate, area, finYear);
                        List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetails(retailerId, fromDate, toDate, area, finYear);
                        List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId, fromDate, toDate, area, finYear);
                        List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetails(retailerId, fromDate, toDate, area, finYear);
                        List<RetailerLedgerList> getDepositeDtls = GetRetailerDepositeDetails(retailerId, fromDate, toDate, area, finYear);
                        // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                        List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                            .Concat(getPenaltyDtls).Concat(getDepositeDtls).OrderBy(o => o.Date).ToList();

                        var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                        {
                            Date = s.Key,
                            MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                            ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                            DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                            DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                            CalculateBalance = ((s.Sum(q => q.MilkAmount) ?? 0) + (s.Sum(q => q.ProductAmount) ?? 0) - (s.Sum(q => q.DiscountAmount) ?? 0)) - (s.Sum(q => q.DepositeAmount) ?? 0)
                        }).ToList();

                        List<MilkDemandList> milkDemandList = new List<MilkDemandList>();


                        var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                           .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                           .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                           .Select(s => new MilkDemandList
                           {
                               dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                               MilkType = s.Key.MilkType,
                               ShiftType = "M",
                               MorningDemand = s.Sum(d => d.MorningDemand),
                               // EveningDemand = s.Sum(d => d.EveningDemand),
                               Date = s.Key.Date
                           }).OrderBy(o => o.dateTime).ToList();

                        var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                               .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                               .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                               .Select(s => new MilkDemandList
                               {
                                   dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                                   MilkType = s.Key.MilkType,
                                   ShiftType = "E",
                                   MorningDemand = s.Sum(d => d.EveningDemand),
                                   // EveningDemand = s.Sum(d => d.EveningDemand),
                                   Date = s.Key.Date
                               }).OrderBy(o => o.dateTime).ToList();
                        var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.dateTime).ToList();

                        model.Add(new RetailerLedgerModelView
                        {
                            RetailerName = item.RetailerName,
                            RetailerCode = item.RetailerCode,
                            OpeningBalanceFinal = getCloDtls,
                            retailerLedgerList = final,
                            milkDemandList = demandDetails

                        });

                    }
                    return View(model);
                }
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                        }
                    }
                    throw;
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    return RedirectToAction("ShowAllUser", new { Err = "User details  not  saved successfully.." });

                }

            }


        }

        public ActionResult DirectRetailerAll(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int area = Convert.ToInt32(Session["areaid"]);
                int finYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                List<RetailerLedgerModelView> model = new List<RetailerLedgerModelView>();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();
                var retailerList = db.Retailer_MSTR.Where(r => r.AreaId == area).ToList();
                foreach (var item in retailerList)
                {
                    long retailerId = item.Id;
                    decimal? getCloDtls = GetRetailerClosingDetailsALL(retailerId, dateFrom, area, finYear);
                    List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetailsALL(retailerId, dateFrom, dateTo, area, finYear);
                    List<RetailerLedgerList> getProductDtls = GetRetailerProductDetailsALL(retailerId, dateFrom, dateTo, area, finYear);
                    List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetailsALL(retailerId, dateFrom, dateTo, area, finYear);

                    // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                    List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                        .Concat(getPenaltyDtls).OrderBy(o => o.Date).ToList();

                    var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                    {
                        Date = s.Key,
                        MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                        ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                        DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                        DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                        CalculateBalance = ((s.Sum(q => q.MilkAmount) ?? 0) + (s.Sum(q => q.ProductAmount) ?? 0) - (s.Sum(q => q.DiscountAmount) ?? 0)) - (s.Sum(q => q.DepositeAmount) ?? 0)

                    }).ToList();
                    model.Add(new RetailerLedgerModelView
                    {
                        RetailerName = item.RetailerName,
                        RetailerCode = item.RetailerCode,
                        OpeningBalanceFinal = getCloDtls,
                        retailerLedgerList = final
                    });
                }
                return View(model);

            }


        }

        #endregion

        #region RETAILER LEDGER FOR ICE CREAM
        public ActionResult RetailerIceCreamLedger(string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            return View();
        }

        public ActionResult GetIceCreamLedgerDetails(int retailerId, string dateFrom, string dateTo)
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

                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.RetailerCode = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerCode).FirstOrDefault();
                ViewBag.RetailerName = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerName).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();


                List<RetailerLedgerList> getIceDtls = RetailerIceCreamDetails(retailerId, dateFrom, dateTo, areaId, fYear);

                decimal? getCloDtls = GetRetailerIceCreamClosingDetails(retailerId, dateFrom, areaId, fYear);
                // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                List<RetailerLedgerList> concatList = getIceDtls.OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => new { g.Date, g.DateTime }).Select(s => new RetailerLedgerList
                {
                    DateTime = s.Key.DateTime,
                    Date = s.Key.Date,
                    IceCreamAmount = s.Sum(q => q.IceCreamAmount) ?? 0,
                    DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                    CalculateBalance = (s.Sum(q => q.IceCreamAmount) - s.Sum(q => q.DepositeAmount)),
                    FromDate = dateFrom,
                    ToDate = dateTo,
                    RetailerId = retailerId
                }).OrderBy(o => o.DateTime).ToList();



                model.OpeningBalanceFinal = getCloDtls;
                model.retailerLedgerList = final;
                return View(model);
            }
        }

        private decimal? GetRetailerIceCreamClosingDetails(int retailerId, string dateFrom, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                //  var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                //  var milkDemand = db..Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var IceDemand = db.IceCreamDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));


                //var details = db.MilkDemandDetails.Where(row =>
                //                               row.MilkDemand.AreaId == areaId
                //                                   // && row.MilkDemand.FyId == fYear
                //                            && row.MilkDemand.RetailerId == retailerId
                //                            && (row.MilkDemand.DateTime < DateFrom)
                //                            ).Select(q =>
                //                 new RetailerLedgerList
                //                 {
                //                     MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                //                 });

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

                var getProPurAmo = db.IceCreamDemandDetails.Where(row =>
                                           row.IceCreamDemand.AreaId == areaId

                                        && row.IceCreamDemand.RetailerId == retailerId
                                        && (row.IceCreamDemand.DateTime < DateFrom)

                                        )
                         .Select(q =>
                             new RetailerLedgerList
                             {
                                 DateTime = q.IceCreamDemand.DateTime,
                                 Date = q.IceCreamDemand.Date,
                                 ProductAmount = q.Amount + q.Gst,
                                 // DepositeAmount = q.Deposite
                             });



                // var getMilkPurAmo = details.Sum(s => s.MilkAmount) ?? 0;

                var prodAmoOnly = IceDemand.Sum(s => s.TotalDemand) ?? 0;

                var prodAmoVat = IceDemand.Sum(s => s.TotalGST) ?? 0;

                //var prodAmo = prodAmoOnly + prodAmoVat;

                var prodAmo = getProPurAmo.Sum(s => s.ProductAmount) ?? 0;
                //  var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;

                var proDepo = IceDemand.Sum(s => s.Deposite) ?? 0;

                var totDepo = proDepo;

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                //  var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (totDepo - prodAmo);

                return OpeningBalanceFinal;
            }

        }

        private List<RetailerLedgerList> RetailerIceCreamDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPurAmo = db.IceCreamDemands.Where(row =>
                                                  row.AreaId == areaId

                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        IceCreamAmount = q.IceCreamDemandDetails.Sum(s => s.Amount) + q.IceCreamDemandDetails.Sum(s => s.Gst),
                                        DepositeAmount = q.Deposite
                                        // DepositeAmount = q.Deposite
                                    }).ToList();
                return getProPurAmo;
            }

        }

        #endregion



        public ActionResult DeliverySMS(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                General tc = new General();
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                //List<RetailerLedgerModelView> model = new List<RetailerLedgerModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                int finYear = Convert.ToInt32(Session["fid"]);
                var toDay = DateTime.Today;

                var retailerList = db.Retailer_MSTR.Where(r => r.AreaId == area).ToList();

                //string fromDate = nextDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                //string toDate = nextDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                List<RetailerLedgerList> strlist = new List<RetailerLedgerList>();
                string fromDate = dateFrom;
                string ToDate = dateTo;
                var DateTo = DateTime.ParseExact(ToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var nextDay = DateTo.AddDays(1);
                string toDate = nextDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                foreach (var item in retailerList)
                {
                    var mobileNo = Convert.ToString(item.MobileNo == null ? 0 : item.MobileNo);
                    long retailerId = item.Id;
                    decimal? getCloDtls = GetRetailerClosingDetailsALL(retailerId, fromDate, area, finYear);
                    List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetailsALL(retailerId, fromDate, toDate, area, finYear);
                    List<RetailerLedgerList> getProductDtls = GetRetailerProductDetailsALL(retailerId, fromDate, toDate, area, finYear);
                    List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetailsALL(retailerId, fromDate, toDate, area, finYear);

                    // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                    if (getMilkDtls.Count() != 0 || getProductDtls.Count() != 0)
                    {
                        List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                            .Concat(getPenaltyDtls).OrderBy(o => o.Date).ToList();

                        // var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                        var final = concatList.GroupBy(g => g.RetailerId).Select(s => new RetailerLedgerList
                        {
                            Date = toDate,
                            FromDate = fromDate,
                            MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                            ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                            DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                            DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                            CalculateBalance = ((s.Sum(q => q.MilkAmount) ?? 0) + (s.Sum(q => q.ProductAmount) ?? 0) - (s.Sum(q => q.DiscountAmount) ?? 0)) - (s.Sum(q => q.DepositeAmount) ?? 0)
                        }).ToList();
                        //model.Add(new RetailerLedgerModelView
                        //{
                        //    RetailerName = item.RetailerName,
                        //    RetailerCode = item.RetailerCode,
                        //    OpeningBalanceFinal = getCloDtls,
                        //    retailerLedgerList = final
                        //});
                        string msgBody = "As on:" + final.FirstOrDefault().Date
                                         + "From Date:" + final.FirstOrDefault().FromDate
                                         + ",Bal:" + "(" + (getCloDtls - final.FirstOrDefault().CalculateBalance) + ")"
                                         + ",M:" + final.FirstOrDefault().MilkAmount
                                         + ",P:" + final.FirstOrDefault().ProductAmount
                                         + ",D:" + final.FirstOrDefault().DepositeAmount
                                         + ".";
                       // tc.sendSMS(mobileNo, msgBody);
                        // tc.sendSMS("9163725532", msgBody);
                        strlist.Add(new RetailerLedgerList
                        {
                            BodyMessage = msgBody,
                            MobileNumber = mobileNo
                        });
                    }
                }
                model.retailerLedgerList = strlist;
                return View(model);
                //  return RedirectToAction("CreateRetailerLedger", new { Msg = "Message Sending Process Completed" });
            }
        }
        public ActionResult DeliverySMSTest(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                General tc = new General();
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                //List<RetailerLedgerModelView> model = new List<RetailerLedgerModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                int finYear = Convert.ToInt32(Session["fid"]);
                var toDay = DateTime.Today;

                var retailerList = db.Retailer_MSTR.Where(r => r.AreaId == area).ToList();

                //string fromDate = nextDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                //string toDate = nextDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                List<RetailerLedgerList> strlist = new List<RetailerLedgerList>();
                string fromDate = dateFrom;
                string ToDate = dateTo;
                var DateTo = DateTime.ParseExact(ToDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var nextDay = DateTo.AddDays(10);
                string toDate = nextDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                foreach (var item in retailerList)
                {
                    var mobileNo = Convert.ToString(item.MobileNo == null ? 0 : item.MobileNo);
                    long retailerId = item.Id;
                    decimal? getCloDtls = GetRetailerClosingDetailsALL(retailerId, toDate, area, finYear);
                    List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetailsALL(retailerId, fromDate, toDate, area, finYear);
                    List<RetailerLedgerList> getProductDtls = GetRetailerProductDetailsALL(retailerId, fromDate, toDate, area, finYear);
                    List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetailsALL(retailerId, fromDate, toDate, area, finYear);

                    // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                    if (getMilkDtls.Count() != 0 || getProductDtls.Count() != 0)
                    {
                        List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                            .Concat(getPenaltyDtls).OrderBy(o => o.Date).ToList();

                        // var final = concatList.GroupBy(g => g.Date).Select(s => new RetailerLedgerList
                        var final = concatList.GroupBy(g => g.RetailerId).Select(s => new RetailerLedgerList
                        {
                            Date = dateTo,
                            FromDate = fromDate,
                            MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                            ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                            DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                            DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                            CalculateBalance = ((s.Sum(q => q.MilkAmount) ?? 0) + (s.Sum(q => q.ProductAmount) ?? 0) - (s.Sum(q => q.DiscountAmount) ?? 0)) - (s.Sum(q => q.DepositeAmount) ?? 0)
                        }).ToList();
                        //model.Add(new RetailerLedgerModelView
                        //{
                        //    RetailerName = item.RetailerName,
                        //    RetailerCode = item.RetailerCode,
                        //    OpeningBalanceFinal = getCloDtls,
                        //    retailerLedgerList = final
                        //});
                        string msgBody = "As on:" + final.FirstOrDefault().Date
                                         + "From Date:" + final.FirstOrDefault().FromDate
                                         + ",Bal:" + "(" + getCloDtls + ")"
                                         + ",M:" + final.FirstOrDefault().MilkAmount
                                         + ",P:" + final.FirstOrDefault().ProductAmount
                                         + ",D:" + final.FirstOrDefault().DepositeAmount
                                         + ".";
                        // tc.sendSMS(mobileNo, msgBody);
                        //tc.sendSMS("9051051512", msgBody);
                        strlist.Add(new RetailerLedgerList
                        {
                            BodyMessage = msgBody,
                            MobileNumber = mobileNo
                        });
                    }


                }
                model.retailerLedgerList = strlist;
                return View(model);


            }
        }
    }
}
