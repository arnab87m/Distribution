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
    public class CompletePurchaseReportController : Controller
    {
        //
        // GET: /CompletePurchaseReport/


        public ActionResult ConjugatePurchaseReport()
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

        public ActionResult ConjugatePurchaseReportDetails(int partyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                ConjugatePurchaseModelView model = new ConjugatePurchaseModelView();
                List<PurchaseProductAllVat> AllVat = new List<PurchaseProductAllVat>();
                List<PurchaseProductAllVat> AllVat1 = new List<PurchaseProductAllVat>();

                //=====================NEW INTEGRATION FOR DYNAMIC TAX RATE======================================================
                var taxType = db.ProductPurchaseDetails.Where(m => m.ProductPurchase.PartyId == partyId && m.ProductPurchase.AreaId == areaId
                                                               && m.ProductPurchase.DateTime >= DateFrom
                                                               && m.ProductPurchase.DateTime <= DateTo).GroupBy(g => g.VatPercentage).ToList();

                var taxType1 = db.IceCreamPurchaseDetails.Where(m => m.IceCreamPurchase.PartyId == partyId && m.IceCreamPurchase.AreaId == areaId
                                               && m.IceCreamPurchase.DateTime >= DateFrom
                                               && m.IceCreamPurchase.DateTime <= DateTo).GroupBy(g => g.GstPercentage).ToList();

                foreach (var item in taxType)
                {

                    var getProductVat5 = db.ProductPurchaseDetails.Include("ProductPurchase").Include("Product_MSTR").Where(row =>
                                                   row.ProductPurchase.AreaId == areaId
                                                   && row.ProductPurchase.FyId == fYear
                                                && row.ProductPurchase.PartyId == partyId
                                                && (row.ProductPurchase.DateTime >= DateFrom)
                                                && (row.ProductPurchase.DateTime <= DateTo)
                                                && (row.VatPercentage == item.Key)
                                                ).GroupBy(g => g.ProductId)
                                 .Select(q =>
                                     new PurchaseProductAllVat
                                     {
                                         Hsn_Code = q.Select(s => s.Product_MSTR.Hsn_Code).FirstOrDefault(),
                                         TaxRate = item.Key,
                                         ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                         PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                         UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                         SaleValue = q.Sum(s => s.Amount),
                                         VatValue = q.Sum(s => s.Vat),
                                         GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                         Quantity = q.Sum(s => s.Demand),
                                         KgUnit = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Code).FirstOrDefault(),
                                     }).ToList();

                    AllVat = getProductVat5.Concat(AllVat).ToList();
                }

                foreach (var item in taxType1)
                {

                    var getProductVat51 = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(row =>
                                                   row.IceCreamPurchase.AreaId == areaId
                                                   && row.IceCreamPurchase.FyId == fYear
                                                && row.IceCreamPurchase.PartyId == partyId
                                                && (row.IceCreamPurchase.DateTime >= DateFrom)
                                                && (row.IceCreamPurchase.DateTime <= DateTo)
                                                && (row.GstPercentage == item.Key)
                                                ).GroupBy(g => g.IceProductId)
                                 .Select(q =>
                                     new PurchaseProductAllVat
                                     {
                                         Hsn_Code = q.Select(s => s.IceCreamProduct.Hsn_Code).FirstOrDefault(),
                                         TaxRate = item.Key,
                                         ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                         PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                         UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                         SaleValue = q.Sum(s => s.Amount),
                                         VatValue = q.Sum(s => s.Gst),
                                         GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Gst),
                                         Quantity = q.Sum(s => s.Demand),
                                         KgUnit= q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Code).FirstOrDefault()
                                     }).ToList();

                    AllVat1 = getProductVat51.Concat(AllVat1).ToList();
                }


                AllVat = AllVat.Concat(AllVat1).ToList();
                List<PurchaseNonTaxMilk> getNonTaxMilk = GetNonTaxMilk(partyId, dateFrom, dateTo, areaId, fYear);
                model.listNonTaxMilk = getNonTaxMilk;
                model.listAllProduct = AllVat;
                model.SaleValue = AllVat.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                model.VatValue = AllVat.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                model.GrossValue = AllVat.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                model.Quantity = AllVat.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);
                model.taxList = AllVat.GroupBy(g=>g.TaxRate).Select(s => new TaxList { TaxRate = s.Key }).ToList();

                //  List<PurchaseProductWithVat5> getvat5Product = GetVat5ProductDetail(partyId, dateFrom, dateTo, areaId, fYear);
                //  List<PurchaseProductWithVat13> getvat13Product = GetVat13ProductDetail(partyId, dateFrom, dateTo, areaId, fYear);
                //  List<PurchaseProductWithVat14> getvat14Product = GetVat14ProductDetail(partyId, dateFrom, dateTo, areaId, fYear);
                //  List<PurchaseNonTaxProduct> getNonTaxProduct = GetNonTaxProduct(partyId, dateFrom, dateTo, areaId, fYear);
                //  List<PurchaseNonTaxMilk> getNonTaxMilk = GetNonTaxMilk(partyId, dateFrom, dateTo, areaId, fYear);
                //  model.listProductWithVat5 = getvat5Product;
                //  model.listProductWithVat13 = getvat13Product;
                //  model.listProductWithVat14 = getvat14Product;
                //  model.listNonTaxProduct = getNonTaxProduct;
                //  model.listNonTaxMilk = getNonTaxMilk;
                //  model.SaleValue = getvat5Product.Sum(s => s.SaleValue) + getvat13Product.Sum(s => s.SaleValue) + getvat14Product.Sum(s => s.SaleValue) + getNonTaxProduct.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                //  model.VatValue = getvat5Product.Sum(s => s.VatValue) + getvat13Product.Sum(s => s.VatValue) + getvat14Product.Sum(s => s.VatValue) + getNonTaxProduct.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                //  model.GrossValue = getvat5Product.Sum(s => s.GrossValue) + getvat13Product.Sum(s => s.GrossValue) + getvat14Product.Sum(s => s.GrossValue) + getNonTaxProduct.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                //  model.Quantity = getvat5Product.Sum(s => s.Quantity) + getvat13Product.Sum(s => s.Quantity) + getvat14Product.Sum(s => s.Quantity) + getNonTaxProduct.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);
                return View(model);
            }
        }

        private List<PurchaseProductWithVat5> GetVat5ProductDetail(int partyId, string dateFrom, string dateTo, int area, int finYr)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProductVat5 = db.ProductPurchaseDetails.Include("ProductPurchase").Include("Product_MSTR").Where(row =>
                                                  row.ProductPurchase.AreaId == area
                                                  && row.ProductPurchase.FyId == finYr
                                               && row.ProductPurchase.PartyId == partyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == 5)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new PurchaseProductWithVat5
                                    {
                                        ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getProductVat5;
            }

        }

        private List<PurchaseProductWithVat13> GetVat13ProductDetail(int partyId, string dateFrom, string dateTo, int area, int finYr)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? vat = Convert.ToDecimal(13.50);

                var getProductVat13 = db.ProductPurchaseDetails.Include("ProductPurchase").Include("Product_MSTR").Where(row =>
                                                  row.ProductPurchase.AreaId == area
                                                  && row.ProductPurchase.FyId == finYr
                                               && row.ProductPurchase.PartyId == partyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == vat)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new PurchaseProductWithVat13
                                    {
                                        ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getProductVat13;
            }

        }

        private List<PurchaseProductWithVat14> GetVat14ProductDetail(int partyId, string dateFrom, string dateTo, int area, int finYr)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? vat = Convert.ToDecimal(14.50);

                var getProductVat14 = db.ProductPurchaseDetails.Include("ProductPurchase").Include("Product_MSTR").Where(row =>
                                                  row.ProductPurchase.AreaId == area
                                                  && row.ProductPurchase.FyId == finYr
                                               && row.ProductPurchase.PartyId == partyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == vat)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new PurchaseProductWithVat14
                                    {
                                        ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getProductVat14;
            }

        }

        private List<PurchaseNonTaxProduct> GetNonTaxProduct(int partyId, string dateFrom, string dateTo, int area, int finYr)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var vat = Convert.ToDecimal(0.00);
                var getNonTaxProduct = db.ProductPurchaseDetails.Include("ProductPurchase").Include("Product_MSTR").Where(row =>
                                                  row.ProductPurchase.AreaId == area
                                                  && row.ProductPurchase.FyId == finYr
                                               && row.ProductPurchase.PartyId == partyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == vat || row.VatPercentage == null)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new PurchaseNonTaxProduct
                                    {
                                        ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getNonTaxProduct;
            }

        }

        private List<PurchaseNonTaxMilk> GetNonTaxMilk(int partyId, string dateFrom, string dateTo, int area, int finYr)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Include("MilkType_MSTR").Where(row =>
                                                  row.MilkPurchase.AreaId == area
                                                  && row.MilkPurchase.FyId == finYr
                                               && row.MilkPurchase.PartyId == partyId
                                               && (row.MilkPurchase.DateTime >= DateFrom)
                                               && (row.MilkPurchase.DateTime <= DateTo)
                                               ).GroupBy(g => g.MilkTypeId)
                                .Select(q =>
                                    new PurchaseNonTaxMilk
                                    {
                                        MilkType = q.Select(s => s.MilkType_MSTR.MilkType).FirstOrDefault(),
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = 0,
                                        GrossValue = q.Sum(s => s.Amount),
                                        Quantity = q.Sum(s => s.Quantity)
                                    }).ToList();
                return getNonTaxMilk;
            }

        }

        public ActionResult completePurhase_PDFLink(int partyId, string dateFrom, string dateTo)
        {
            int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            try
            {
                return new ActionAsPdf("CompletePurchase_PDF", new { area = areaId, fromDate = DateFrom, toDate = DateTo, partyId = partyId, finYr = fYear }) { FileName = "CompletePurchaseReport.pdf" };
            }
            catch
            {
                return RedirectToAction("ConjugatePurchaseReport");
            }
        }

        [HttpGet]
        public ActionResult CompletePurchase_PDF(int area, DateTime fromDate, DateTime toDate, int partyId, int finYr)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == partyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var dateFrom = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ConjugatePurchaseModelView model = new ConjugatePurchaseModelView();
                List<PurchaseProductAllVat> AllVat = new List<PurchaseProductAllVat>();

                var taxType = db.ProductPurchaseDetails.Where(m => m.ProductPurchase.PartyId == partyId && m.ProductPurchase.AreaId == area
                                                   && m.ProductPurchase.DateTime >= fromDate
                                                   && m.ProductPurchase.DateTime <= toDate).GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in taxType)
                {

                    var getProductVat5 = db.ProductPurchaseDetails.Include("ProductPurchase").Include("Product_MSTR").Where(row =>
                                                   row.ProductPurchase.AreaId == area
                                                   && row.ProductPurchase.FyId == finYr
                                                && row.ProductPurchase.PartyId == partyId
                                                && (row.ProductPurchase.DateTime >= fromDate)
                                                && (row.ProductPurchase.DateTime <= toDate)
                                                && (row.VatPercentage == item.Key)
                                                ).GroupBy(g => g.ProductId)
                                 .Select(q =>
                                     new PurchaseProductAllVat
                                     {
                                         TaxRate = item.Key,
                                         ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                         PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                         UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                         SaleValue = q.Sum(s => s.Amount),
                                         VatValue = q.Sum(s => s.Vat),
                                         GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                         Quantity = q.Sum(s => s.Demand),
                                         KgUnit= q.Select(s => s.Product_MSTR.PackUnit_MSTR.Code).FirstOrDefault(),
                                     }).ToList();

                    AllVat = getProductVat5.Concat(AllVat).ToList();
                }

                List<PurchaseNonTaxMilk> getNonTaxMilk = GetNonTaxMilk(partyId, dateFrom, dateTo, area, finYr);
                model.listNonTaxMilk = getNonTaxMilk;
                model.listAllProduct = AllVat;
                model.SaleValue = AllVat.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                model.VatValue = AllVat.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                model.GrossValue = AllVat.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                model.Quantity = AllVat.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);
                model.taxList = taxType.Select(s => new TaxList { TaxRate = s.Key }).ToList();

                //List<PurchaseProductWithVat5> getvat5Product = GetVat5ProductDetail(partyId, dateFrom, dateTo, area, finYr);
                //List<PurchaseProductWithVat13> getvat13Product = GetVat13ProductDetail(partyId, dateFrom, dateTo, area, finYr);
                //List<PurchaseProductWithVat14> getvat14Product = GetVat14ProductDetail(partyId, dateFrom, dateTo, area, finYr);
                //List<PurchaseNonTaxProduct> getNonTaxProduct = GetNonTaxProduct(partyId, dateFrom, dateTo, area, finYr);
                //List<PurchaseNonTaxMilk> getNonTaxMilk = GetNonTaxMilk(partyId, dateFrom, dateTo, area, finYr);
                //model.listProductWithVat5 = getvat5Product;
                //model.listProductWithVat13 = getvat13Product;
                //model.listProductWithVat14 = getvat14Product;
                //model.listNonTaxProduct = getNonTaxProduct;
                //model.listNonTaxMilk = getNonTaxMilk;
                //model.SaleValue = getvat5Product.Sum(s => s.SaleValue) + getvat13Product.Sum(s => s.SaleValue) + getvat14Product.Sum(s => s.SaleValue) + getNonTaxProduct.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                //model.VatValue = getvat5Product.Sum(s => s.VatValue) + getvat13Product.Sum(s => s.VatValue) + getvat14Product.Sum(s => s.VatValue) + getNonTaxProduct.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                //model.GrossValue = getvat5Product.Sum(s => s.GrossValue) + getvat13Product.Sum(s => s.GrossValue) + getvat14Product.Sum(s => s.GrossValue) + getNonTaxProduct.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                //model.Quantity = getvat5Product.Sum(s => s.Quantity) + getvat13Product.Sum(s => s.Quantity) + getvat14Product.Sum(s => s.Quantity) + getNonTaxProduct.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);
                return View(model);
            }

        }

    }
}
