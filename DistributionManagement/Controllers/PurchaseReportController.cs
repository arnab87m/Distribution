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
    public class PurchaseReportController : Controller
    {
        //
        // GET: /PurchaseReport/

        #region MILK PURCHASE
        public ActionResult MilkPurchaseReport()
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
        public ActionResult MilkPurchaseReportDetail(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                MilkPurchaseReportModelView model = new MilkPurchaseReportModelView();
                List<MilkPurchaseList> modelList = new List<MilkPurchaseList>();
                List<MilkPurchaseListMain> modelList1 = new List<MilkPurchaseListMain>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                var purDetails = db.MilkPurchaseDetails.Where(r => r.MilkPurchase.PartyId == PartyId && r.MilkPurchase.AreaId == areaId && r.MilkPurchase.FyId == fYear && r.MilkPurchase.DateTime >= DateFrom && r.MilkPurchase.DateTime <= DateTo).ToList();
                foreach (var item in milkPurchase)
                {
                    var r1 = new MilkPurchaseList();
                    r1.Amount = item.TotalPurchaseAmount;
                    r1.InvoiceNo = item.ChallanNo;
                    r1.Date = item.Date;
                    r1.DateTime = item.DateTime;
                    var details = purDetails.Where(r => r.PurchaseId == item.Id).ToList();
                    foreach (var item1 in details)
                    {
                        r1.MilkName += " " + item1.MilkType_MSTR.MilkType + "(" + item1.Quantity + ")";
                    }
                    modelList.Add(r1);
                }

                var totalMilk = purDetails.GroupBy(g => new { g.MilkTypeId, g.MilkType_MSTR.MilkType }).ToList();
                foreach (var item3 in totalMilk)
                {
                    var r2 = new MilkPurchaseListMain();
                    r2.IndividualMilkName += " " + item3.Key.MilkType + "(" + item3.Sum(s => s.Quantity) + ")";
                    modelList1.Add(r2);
                }
                model.milkPurchaseListMain = modelList1;
                model.milkPurchaseList = modelList.OrderBy(r=>r.DateTime).ToList();
                return View(model);

            }
        }

        public ActionResult MilkPurchase_PDFLink(int PartyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("MilkPurchase_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, partyId = PartyId }) { FileName = "MilkPurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("MilkPurchaseReport");
            }
        }

        [HttpGet]
        public ActionResult MilkPurchase_PDF(int area, DateTime fromDate, DateTime toDate, int finYear, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                MilkPurchaseReportModelView model = new MilkPurchaseReportModelView();
                List<MilkPurchaseList> modelList = new List<MilkPurchaseList>();
                List<MilkPurchaseListMain> modelList1 = new List<MilkPurchaseListMain>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var milkPurchase = db.MilkPurchases.Where(r => r.PartyId == partyId && r.AreaId == area && r.FyId == finYear && r.DateTime >= fromDate && r.DateTime <= toDate).ToList();
                var purDetails = db.MilkPurchaseDetails.Where(r => r.MilkPurchase.PartyId == partyId && r.MilkPurchase.AreaId == area && r.MilkPurchase.FyId == finYear && r.MilkPurchase.DateTime >= fromDate && r.MilkPurchase.DateTime <= toDate).ToList();
                foreach (var item in milkPurchase)
                {
                    var r1 = new MilkPurchaseList();
                    r1.Amount = item.TotalPurchaseAmount;
                    r1.InvoiceNo = item.ChallanNo;
                    r1.Date = item.Date;
                    var details = purDetails.Where(r => r.PurchaseId == item.Id).ToList();
                    foreach (var item1 in details)
                    {
                        r1.MilkName += " " + item1.MilkType_MSTR.MilkType + "(" + item1.Quantity + ")";
                    }
                    modelList.Add(r1);
                }

                var totalMilk = purDetails.GroupBy(g => new { g.MilkTypeId, g.MilkType_MSTR.MilkType }).ToList();
                foreach (var item3 in totalMilk)
                {
                    var r2 = new MilkPurchaseListMain();
                    r2.IndividualMilkName += " " + item3.Key.MilkType + "(" + item3.Sum(s => s.Quantity) + ")";
                    modelList1.Add(r2);
                }
                model.milkPurchaseListMain = modelList1;

                model.milkPurchaseList = modelList;
                return View(model);

            }

        }
        #endregion

        #region PRODUCT PURCHASE
        public ActionResult ProductPurchaseReport()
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

        public ActionResult ProductPurchaseReportDetail(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductSalesReportModelView model = new ProductSalesReportModelView();
                List<ZoneProductSalesList> modelList = new List<ZoneProductSalesList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                // int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var salesProduct = db.ProductPurchaseDetails.Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).ToList();

                model.salesVat = salesProduct.GroupBy(g => g.VatPercentage).Select(s => new SalesVatDetails { vatPer = s.FirstOrDefault().VatPercentage }).ToList();

                var salesProductList = salesProduct.Select(s => new DateWiseSalesList
                {
                    Date = s.ProductPurchase.Date,
                    DateTime = s.ProductPurchase.DateTime,
                    Quantity = s.Demand,
                    SalesAmount = s.Product_MSTR.PurchasePriceB * s.Demand,
                    VatPercentage = s.VatPercentage,
                    VatAmount = (s.VatPercentage * (s.Product_MSTR.PurchasePriceB * s.Demand)) / 100,
                    ChallanNo=s.ProductPurchase.ChallanNo
                }).ToList();

                var FinalSalesProduct = salesProductList.GroupBy(g => new { g.Date, g.VatPercentage }).Select(s => new DateWiseSalesList
                {
                    VatPercentage = s.Key.VatPercentage,
                    Date = s.Key.Date,
                    DateTime = s.Select(o => o.DateTime).FirstOrDefault(),
                    Amount4Vat = Math.Round(Convert.ToDecimal(s.Sum(q => q.VatAmount)), 2),
                    Amount = Math.Round(Convert.ToDecimal(s.Sum(q => q.SalesAmount)), 2),
                    MilkSaleValue = 0,ChallanNo=s.FirstOrDefault().ChallanNo
                }).OrderBy(o => o.DateTime).ToList();

                model.dateWiseSalesList = FinalSalesProduct;


                return View(model);

            }
        }

        public ActionResult ProductPurchase_PDFLink(int PartyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("ProductPurchase_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, partyId = PartyId }) { FileName = "ProductPurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("ProductPurchaseReport");
            }
        }

        [HttpGet]
        public ActionResult ProductPurchase_PDF(int area, DateTime fromDate, DateTime toDate, int finYear, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                var productPurchase = db.ProductPurchases.Where(r => r.PartyId == partyId && r.AreaId == area && r.FyId == finYear && r.DateTime >= fromDate && r.DateTime <= toDate).ToList();
                var purDetails = db.ProductPurchaseDetails.ToList();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                foreach (var item in productPurchase)
                {
                    var r1 = new ProductPurchaseList();
                    r1.Date = item.Date;
                    r1.InvoiceNo = item.ChallanNo;
                    r1.GrossAmount = item.GrandTotal;
                    var details = purDetails.Where(r => r.ProductPurchaseId == item.Id).ToList();
                    r1.ExemptedAmount = details.Where(r => r.Vat == 0).Sum(s => s.Amount);
                    r1.FiveAmount = details.Where(r => r.VatPercentage == 5).Sum(s => s.Amount);
                    r1.FiveVat = details.Where(r => r.VatPercentage == 5).Sum(s => s.Vat);
                    r1.ThirteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Amount);
                    r1.ThirteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(13.50)).Sum(s => s.Vat);
                    r1.FourteenAmount = details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Amount);
                    r1.FourteenVat = details.Where(r => r.VatPercentage == Convert.ToDecimal(14.50)).Sum(s => s.Vat);
                    modelList.Add(r1);
                }

                model.productPurchaseList = modelList;
                return View(model);

            }

        }
        #endregion

        #region DEPO WISE MILK PURCHASE
        public ActionResult DepoWiseMilkPurchaseReport()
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

                var Depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.DepoCode + "-" + s.Name
                }).ToList();
                ViewBag.depo = Depo;
                return View();
            }
        }

        public ActionResult DepoWiseMilkPurchaseReportDetail(int depoId, int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                MilkPurchaseReportModelView model = new MilkPurchaseReportModelView();
                List<MilkPurchaseList> modelList = new List<MilkPurchaseList>();
                List<MilkPurchaseListMain> modelList1 = new List<MilkPurchaseListMain>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var milkPurchase = db.MilkPurchases.Where(r => r.DepoId == depoId && r.PartyId == PartyId && r.AreaId == areaId && r.FyId == fYear && r.DateTime >= DateFrom && r.DateTime <= DateTo).ToList();
                //var purDetails = db.MilkPurchaseDetails.ToList();
                var purDetails = db.MilkPurchaseDetails.Where(r => r.MilkPurchase.DepoId == depoId && r.MilkPurchase.PartyId == PartyId && r.MilkPurchase.AreaId == areaId && r.MilkPurchase.FyId == fYear && r.MilkPurchase.DateTime >= DateFrom && r.MilkPurchase.DateTime <= DateTo).ToList();
                foreach (var item in milkPurchase)
                {
                    var r1 = new MilkPurchaseList();
                    r1.DepoName = item.Depo_MSTR.Name;
                    r1.Amount = item.TotalPurchaseAmount;
                    r1.InvoiceNo = item.ChallanNo;
                    r1.Date = item.Date;
                    r1.DateTime = item.DateTime;
                    var details = purDetails.Where(r => r.PurchaseId == item.Id).ToList();
                    foreach (var item1 in details)
                    {
                        r1.MilkName += " " + item1.MilkType_MSTR.MilkType + " (" + item1.Quantity + ") ";

                    }
                    r1.TotalDemand = details.Sum(s => s.Quantity);
                    modelList.Add(r1);
                }
                var totalMilk = purDetails.GroupBy(g => new { g.MilkTypeId, g.MilkType_MSTR.MilkType }).ToList();
                foreach (var item3 in totalMilk)
                {
                    var r2 = new MilkPurchaseListMain();
                    r2.IndividualMilkName += " " + item3.Key.MilkType + "(" + item3.Sum(s => s.Quantity) + ")";
                    modelList1.Add(r2);
                }
                model.milkPurchaseListMain = modelList1;
                model.milkPurchaseList = modelList.OrderBy(o=>o.DateTime).ToList();
                return View(model);

            }
        }

        public ActionResult DepoWiseMilk_PDFLink(int depoId, int PartyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("DepoWiseMilk_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, partyId = PartyId, depoId = depoId }) { FileName = "DepoWiseMilkPurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("DepoWiseMilkPurchaseReport");
            }
        }

        [HttpGet]
        public ActionResult DepoWiseMilk_PDF(int area, DateTime fromDate, DateTime toDate, int finYear, int partyId, int depoId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                MilkPurchaseReportModelView model = new MilkPurchaseReportModelView();
                List<MilkPurchaseList> modelList = new List<MilkPurchaseList>();
                List<MilkPurchaseListMain> modelList1 = new List<MilkPurchaseListMain>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Depo = db.Depo_MSTR.Where(r => r.Id == depoId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var milkPurchase = db.MilkPurchases.Where(r => r.DepoId == depoId && r.PartyId == partyId && r.AreaId == area && r.FyId == finYear && r.DateTime >= fromDate && r.DateTime <= toDate).ToList();
                var purDetails = db.MilkPurchaseDetails.Where(r => r.MilkPurchase.DepoId == depoId && r.MilkPurchase.PartyId == partyId && r.MilkPurchase.AreaId == area && r.MilkPurchase.FyId == finYear && r.MilkPurchase.DateTime >= fromDate && r.MilkPurchase.DateTime <= toDate).ToList();
                foreach (var item in milkPurchase)
                {
                    var r1 = new MilkPurchaseList();
                    r1.DepoName = item.Depo_MSTR.Name;
                    r1.Amount = item.TotalPurchaseAmount;
                    r1.InvoiceNo = item.ChallanNo;
                    r1.Date = item.Date;
                    r1.DateTime = item.DateTime;
                    var details = purDetails.Where(r => r.PurchaseId == item.Id).ToList();
                    foreach (var item1 in details)
                    {
                        r1.MilkName += " " + item1.MilkType_MSTR.MilkType + " (" + item1.Quantity + ") ";

                    }
                    r1.TotalDemand = details.Sum(s => s.Quantity);
                    modelList.Add(r1);
                }
                var totalMilk = purDetails.GroupBy(g => new { g.MilkTypeId, g.MilkType_MSTR.MilkType }).ToList();
                foreach (var item3 in totalMilk)
                {
                    var r2 = new MilkPurchaseListMain();
                    r2.IndividualMilkName += " " + item3.Key.MilkType + "(" + item3.Sum(s => s.Quantity) + ")";
                    modelList1.Add(r2);
                }
                model.milkPurchaseListMain = modelList1;
                model.milkPurchaseList = modelList.OrderBy(o=>o.DateTime).ToList();
                return View(model);

            }

        }
        #endregion

        #region PHYSICAL PRODUCT PURCHASE
        public ActionResult PhycicalProductPurchaseReport()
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

        public ActionResult PhycicalProductPurchaseReportDetail(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
              

                var x = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == PartyId && r.ProductPurchase.AreaId == areaId
                                             && r.ProductPurchase.FyId == fYear && r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).GroupBy(g => g.ProductPurchase.DateTime).ToList();


                var totalProduct = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();

                

                foreach (var item1 in x)
                {
                    var r2 = new ProductPurchaseList();
                    var proaWise = item1.GroupBy(g => g.ProductId).ToList();
                    decimal? totQuan = 0;
                    foreach (var item3 in proaWise)
                    {
                        var quan = totalProduct.Where(r => r.Id == item3.FirstOrDefault().ProductId).FirstOrDefault();
                        var unit = quan.PackUnit_MSTR.Code;
                        if (unit.ToLower() == "gm")
                        {
                            var pur = item3.Sum(s => s.Demand) * quan.PackSize;
                            var inkg = pur / 1000;
                            totQuan = totQuan + inkg;
                        }

                        if (unit.ToLower() == "ml")
                        {
                            var pur2 = item3.Sum(s => s.Demand) * quan.PackSize;
                            var inkg1 = pur2 / 1000;
                            totQuan = totQuan + inkg1;
                        }

                        if (unit.ToLower()=="kg")
                        {
                            var pur1 = item3.Sum(s => s.Demand) * quan.PackSize;
                            totQuan = totQuan +pur1;
                        }
                    }

                    r2.GrossQuantity = totQuan;
                    r2.Date = item1.FirstOrDefault().ProductPurchase.Date;
                    modelList.Add(r2);
                }

                model.productPurchaseList = modelList;
                return View(model);

            }
        }

        public ActionResult PhysicalProductPurchase_PDFLink(int PartyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("PhysicalProductPurchase_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, finYear = fYear, partyId = PartyId }) { FileName = "PhysicalProductPurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("PhycicalProductPurchaseReport");
            }
        }

        [HttpGet]
        public ActionResult PhysicalProductPurchase_PDF(int area, DateTime fromDate, DateTime toDate, int finYear, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ProductPurchaseReportModelView model = new ProductPurchaseReportModelView();
                List<ProductPurchaseList> modelList = new List<ProductPurchaseList>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var x = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.PartyId == partyId && r.ProductPurchase.AreaId == area
                                             && r.ProductPurchase.FyId == finYear && r.ProductPurchase.DateTime >= fromDate && r.ProductPurchase.DateTime <= toDate).GroupBy(g => g.ProductPurchase.DateTime).ToList();


                var totalProduct = db.Product_MSTR.Where(r => r.AreaId == area).ToList();



                foreach (var item1 in x)
                {
                    var r2 = new ProductPurchaseList();
                    var proaWise = item1.GroupBy(g => g.ProductId).ToList();
                    decimal? totQuan = 0;
                    foreach (var item3 in proaWise)
                    {
                        var quan = totalProduct.Where(r => r.Id == item3.FirstOrDefault().ProductId).FirstOrDefault();
                        var unit = quan.PackUnit_MSTR.Code;
                        if (unit == "gm")
                        {
                            var pur = item3.Sum(s => s.Demand) * quan.PackSize;
                            var inkg = pur / 1000;
                            totQuan = totQuan + inkg;
                        }

                        if (unit == "ML")
                        {
                            var pur2 = item3.Sum(s => s.Demand) * quan.PackSize;
                            var inkg1 = pur2 / 1000;
                            totQuan = totQuan + inkg1;
                        }

                        if (unit == "Kg")
                        {
                            var pur1 = item3.Sum(s => s.Demand) * quan.PackSize;
                            totQuan = totQuan + pur1;
                        }
                    }

                    r2.GrossQuantity = totQuan;
                    r2.Date = item1.FirstOrDefault().ProductPurchase.Date;
                    modelList.Add(r2);
                }

                model.productPurchaseList = modelList;
                return View(model);
            }

        }
        #endregion
    }
}
