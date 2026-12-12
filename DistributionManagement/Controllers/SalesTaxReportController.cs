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
    public class SalesTaxReportController : Controller
    {
        //
        // GET: /SalesTaxReport/

        public ActionResult SaleTax()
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

        public ActionResult SalesTaxReportDetail(int PartyId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                // int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                SaleTaxModelView model = new SaleTaxModelView();

                var vatPercentage = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.DateTime >= DateFrom && r.ProductPurchase.DateTime <= DateTo).GroupBy(g => g.VatPercentage).ToList();

                List<Purchase> getvat5Product1 = GetVat5ProductDetail1(PartyId, dateFrom, dateTo, areaId);

                List<PurchaseDetails> listPurchase = new List<PurchaseDetails>();
                List<SalesDetails> listSales = new List<SalesDetails>();
                List<SalesDetails> listSales1 = new List<SalesDetails>();


                var vat = Convert.ToDecimal(13.5);
                var vat14 = Convert.ToDecimal(14.5);
                foreach (var item in getvat5Product1)
                {
                    listPurchase.Add(new PurchaseDetails
                    {
                        Section = item.Section,
                        NetPurchaseValue = item.SaleValue,
                        VatAmount = item.VatValue,
                        GrossValue = item.GrossValue,
                        Quantity = item.Quantity,
                        VatPercentage = item.VatPercentage
                    });
                }
                model.listPurchaseDetails = listPurchase;


                var partyzone = db.Party_MSTR.FirstOrDefault(p => p.Id == PartyId && p.AreaId == areaId).ZoneId;

                var productSalesRate = db.Product_MSTR.Where(r => r.AreaId == areaId).Select(s => new { Id = s.Id, RetailerPriceB = s.RetailerPriceB, RetailerPriceN=s.RetailerPriceN }).ToList();
                var productSalesRate1 = db.IceCreamProducts.Where(r => r.AreaId == areaId).Select(s => new { Id=s.Id,RetailerPriceB= s.RetailerPriceB,RetailerPriceN= s.RetailerPriceN }).ToList();
                productSalesRate = productSalesRate.Concat(productSalesRate1).ToList();
                //==========================================================TOTAL PRODUCT IN TAX=====================================================================

                var taxType = db.ProductPurchaseDetails.Where(row =>
                                                           row.ProductPurchase.AreaId == areaId
                                                               //  && row.ProductPurchase.FyId == fYear
                                                        && row.ProductPurchase.Party_MSTR.Id == PartyId
                                                        && (row.ProductPurchase.DateTime >= DateFrom)
                                                        && (row.ProductPurchase.DateTime <= DateTo)).GroupBy(g => g.VatPercentage).Select(s => s.FirstOrDefault().VatPercentage).ToList(); 


                var taxType1 = db.IceCreamPurchaseDetails.Where(row =>
                                           row.IceCreamPurchase.AreaId == areaId
                                               //  && row.ProductPurchase.FyId == fYear
                                        && row.IceCreamPurchase.Party_MSTR.Id == PartyId
                                        && (row.IceCreamPurchase.DateTime >= DateFrom)
                                        && (row.IceCreamPurchase.DateTime <= DateTo)).GroupBy(g => g.GstPercentage).Select(s => s.FirstOrDefault().GstPercentage).ToList();
                taxType = taxType.Concat(taxType1).ToList();

                foreach (var item in taxType)
                {

                    var tax = item;
                    var vatRt = Convert.ToDecimal(tax);

                    var productDetailsexempted = db.ProductPurchaseDetails.Include("ProductPurchase").Where(m => m.ProductPurchase.PartyId == PartyId && m.ProductPurchase.AreaId == areaId
             && m.ProductPurchase.DateTime >= DateFrom
             && m.ProductPurchase.DateTime <= DateTo
             && m.VatPercentage == tax)
             .GroupBy(g => new { g.ProductPurchase.PartyId, g.ProductId })
             .Select(m => new
             {
                 partyId = m.Key.PartyId,
                 ProductId = m.Key.ProductId,
                 Quantity = m.Sum(n => n.Demand)
             }).ToList();

                    var productDetailsexempted1 = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(m => m.IceCreamPurchase.PartyId == PartyId && m.IceCreamPurchase.AreaId == areaId
&& m.IceCreamPurchase.DateTime >= DateFrom
&& m.IceCreamPurchase.DateTime <= DateTo
&& m.GstPercentage == tax)
.GroupBy(g => new { g.IceCreamPurchase.PartyId, g.IceProductId })
.Select(m => new
{
    partyId = m.Key.PartyId,
    ProductId = m.Key.IceProductId,
    Quantity = m.Sum(n => n.Demand)
}).ToList();

                    productDetailsexempted = productDetailsexempted.Concat(productDetailsexempted1).ToList();
                    var productsaleratesexempted = from m in productDetailsexempted
                                                   from s in productSalesRate
                                                   where m.ProductId == s.Id
                                                   select new SalesDetails
                                                   {
                                                       PartyId = m.partyId,
                                                       Quantity = m.Quantity,
                                                       Section = tax + "% GST",
                                                       NetPurchaseValue = m.Quantity * s.RetailerPriceB,
                                                       VatAmount = (((m.Quantity * s.RetailerPriceN) * vatRt) / 100)
                                                   };

                    var finalexemProduct = productsaleratesexempted.GroupBy(g => g.PartyId).Select(s => new SalesDetails
                    {
                        Quantity = s.Sum(q => q.Quantity),
                        Section = s.FirstOrDefault().Section,
                        NetPurchaseValue = s.Sum(q => q.NetPurchaseValue),
                        VatAmount = s.Sum(q => q.VatAmount),
                        VatPercentage = tax,
                    }).ToList();

                    listSales1 = finalexemProduct.Concat(listSales1).ToList();
                }


                //======================================================MILK SALES RATE============================================================================

                var salerates = db.MilkSalesRate_MSTR.Where(p => p.ZoneCode == partyzone && p.AreaId == areaId).ToList();

                var milkdetails = db.MilkPurchaseDetails.Include("MilkPurchase").Where(m => m.MilkPurchase.PartyId == PartyId
                    && m.MilkPurchase.DateTime >= DateFrom
                    && m.MilkPurchase.DateTime <= DateTo)
                    .GroupBy(g => new { g.MilkPurchase.PartyId, g.MilkTypeId })
                    .Select(m => new
                    {
                        partyId = m.Key.PartyId,
                        MilkTypeId = m.Key.MilkTypeId,
                        Quantity = m.Sum(n => n.Quantity)
                    }).ToList();

                var milksalerates = from m in milkdetails
                                    from s in salerates
                                    where m.MilkTypeId == s.MilkCode
                                    select new SalesDetails { PartyId = m.partyId, Quantity = m.Quantity, VatAmount = 0, NetPurchaseValue = m.Quantity * s.RetailerPrice };

                var totalmilksaleamount = milksalerates.GroupBy(g => g.PartyId).Select(s => new SalesDetails
                {
                    Quantity = s.Sum(q => q.Quantity),
                    Section = "0% GST Sales",
                    NetPurchaseValue = s.Sum(q => q.NetPurchaseValue),
                    VatAmount = s.Sum(q => q.VatAmount),
                    VatPercentage = 0
                }).ToList();

                if (totalmilksaleamount == null)
                    return null;

                //var finalexem = totalmilksaleamount.Concat(finalexemProduct).ToList();
                var finalexem = totalmilksaleamount.Concat(listSales1.Where(r => r.VatPercentage == 0)).ToList();

                var ExemVatFinal = finalexem.GroupBy(g => g.PartyId).Select(s => new SalesDetails
                {
                    Quantity = s.Sum(q => q.Quantity),
                    Section = "Exempted GST Sales",
                    NetPurchaseValue = s.Sum(q => q.NetPurchaseValue),
                    VatAmount = s.Sum(q => q.VatAmount)
                }).ToList();

                //var SalesFinal = ExemVatFinal.Concat(final5Product).Concat(final13Product).Concat(final14Product).ToList();
                var SalesFinal = ExemVatFinal.Concat(listSales1.Where(r => r.VatPercentage != 0)).ToList();

                foreach (var item in SalesFinal)
                {
                    listSales.Add(new SalesDetails
                    {
                        Section = item.Section,
                        NetPurchaseValue = item.NetPurchaseValue == null ? 0 : item.NetPurchaseValue,
                        VatAmount = item.VatAmount == null ? 0 : item.VatAmount,
                        GrossValue = item.GrossValue == null ? 0 : item.GrossValue,
                        Quantity = item.Quantity
                    });
                }

                model.listSalesDetails = listSales;
                model.GrossValue = listSales.Sum(s => s.NetPurchaseValue) + listSales.Sum(s => s.VatAmount) + listPurchase.Sum(s => s.GrossValue);
                model.NetPurchaseValue = listSales.Sum(s => s.NetPurchaseValue) + listPurchase.Sum(s => s.NetPurchaseValue);
                model.VatAmount = listSales.Sum(s => s.VatAmount) + listPurchase.Sum(s => s.VatAmount);
                return PartialView(model);
            }
        }

        private List<Purchase> GetVat5ProductDetail1(int PartyId, string dateFrom, string dateTo, int areaId)
        {
            //int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                List<Purchase> prod = new List<Purchase>();
                List<Purchase> prod1 = new List<Purchase>();
                var taxType = db.ProductPurchaseDetails.Where(row =>
                                                  row.ProductPurchase.AreaId == areaId
                                                      //  && row.ProductPurchase.FyId == fYear
                                               && row.ProductPurchase.Party_MSTR.Id == PartyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)).GroupBy(g => g.VatPercentage).Select(s => s.FirstOrDefault().VatPercentage).ToList();

                var taxType1 = db.IceCreamPurchaseDetails.Where(row =>
                                                 row.IceCreamPurchase.AreaId == areaId
                                                     //  && row.ProductPurchase.FyId == fYear
                                              && row.IceCreamPurchase.Party_MSTR.Id == PartyId
                                              && (row.IceCreamPurchase.DateTime >= DateFrom)
                                              && (row.IceCreamPurchase.DateTime <= DateTo)).GroupBy(g => g.GstPercentage).Select(s => s.FirstOrDefault().GstPercentage).ToList();

                taxType = taxType.Concat(taxType1).ToList();
                foreach (var item in taxType)
                {
                    var tax = item;
                    if (tax == 0)
                    {
                        var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Where(row =>
                                            row.MilkPurchase.AreaId == areaId
                                                // && row.MilkPurchase.FyId == fYear
                                         && row.MilkPurchase.Party_MSTR.Id == PartyId
                                         && (row.MilkPurchase.DateTime >= DateFrom)
                                         && (row.MilkPurchase.DateTime <= DateTo)
                                         ).GroupBy(g => g.MilkPurchase.Party_MSTR.Id)
                          .Select(q =>
                              new Purchase
                              {
                                  Section = "% GST Purchase",
                                  // PartyId = q.Key,
                                  SaleValue = q.Sum(s => s.Amount),
                                  VatValue = 0,
                                  GrossValue = q.Sum(s => s.Amount),
                                  Quantity = q.Sum(s => s.Quantity),
                                  VatPercentage = 0
                              }).ToList();

                        var getProductVat5 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                       row.ProductPurchase.AreaId == areaId
                                           // && row.ProductPurchase.FyId == fYear
                                    && row.ProductPurchase.Party_MSTR.Id == PartyId
                                    && (row.ProductPurchase.DateTime >= DateFrom)
                                    && (row.ProductPurchase.DateTime <= DateTo)
                                    && (row.VatPercentage == tax)
                                    ).GroupBy(g => g.ProductPurchase.Party_MSTR.Id)
                     .Select(q =>
                         new Purchase
                         {
                             Section = "% GST Purchase",
                             SaleValue = q.Sum(s => s.Amount),
                             VatValue = q.Sum(s => s.Vat),
                             GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                             Quantity = q.Sum(s => s.Demand),
                             VatPercentage = tax
                         }).ToList();

                        var nontax = getProductVat5.Concat(getNonTaxMilk).ToList();

                        var final = nontax.GroupBy(g => g.PartyId).Select(q => new Purchase
                        {
                            Section = "% GST Purchase",
                            PartyId = q.Key,
                            SaleValue = q.Sum(s => s.SaleValue),
                            VatValue = 0,
                            GrossValue = q.Sum(s => s.GrossValue),
                            Quantity = q.Sum(s => s.Quantity),
                            VatPercentage = 0
                        }).ToList();

                        prod1 = final.Concat(prod1).ToList();

                    }

                    else
                    {
                        var getProductVat5 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                          row.ProductPurchase.AreaId == areaId
                                                              // && row.ProductPurchase.FyId == fYear
                                                       && row.ProductPurchase.Party_MSTR.Id == PartyId
                                                       && (row.ProductPurchase.DateTime >= DateFrom)
                                                       && (row.ProductPurchase.DateTime <= DateTo)
                                                       && (row.VatPercentage == tax)
                                                       ).GroupBy(g => g.ProductPurchase.Party_MSTR.Id)
                                        .Select(q =>
                                            new Purchase
                                            {
                                                Section = "% GST Purchase",
                                                SaleValue = q.Sum(s => s.Amount),
                                                VatValue = q.Sum(s => s.Vat),
                                                GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                                Quantity = q.Sum(s => s.Demand),
                                                VatPercentage = tax
                                            }).ToList();

                        var getIcePur = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(row =>
                                                         row.IceCreamPurchase.AreaId == areaId
                                                             // && row.ProductPurchase.FyId == fYear
                                                      && row.IceCreamPurchase.Party_MSTR.Id == PartyId
                                                      && (row.IceCreamPurchase.DateTime >= DateFrom)
                                                      && (row.IceCreamPurchase.DateTime <= DateTo)
                                                      && (row.GstPercentage == tax)
                                                      ).GroupBy(g => g.IceCreamPurchase.Party_MSTR.Id)
                                       .Select(q =>
                                           new Purchase
                                           {
                                               Section = "% GST Purchase",
                                               SaleValue = q.Sum(s => s.Amount),
                                               VatValue = q.Sum(s => s.Gst),
                                               GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Gst),
                                               Quantity = q.Sum(s => s.Demand),
                                               VatPercentage = tax
                                           }).ToList();
                        prod1 = getProductVat5.Concat(getIcePur).Concat(prod1).ToList();
                    }


                }


                // prod.Concat(getNonTaxMilk).ToList();
                return prod1;
            }

        }
        private List<Purchase> GetVat5ProductDetail(int PartyId, string dateFrom, string dateTo, int areaId, int fYear)
        {
            //int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProductVat5 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                  row.ProductPurchase.AreaId == areaId
                                                  && row.ProductPurchase.FyId == fYear
                                               && row.ProductPurchase.Party_MSTR.Id == PartyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == 5)
                                               ).GroupBy(g => g.ProductPurchase.Party_MSTR.Id)
                                .Select(q =>
                                    new Purchase
                                    {
                                        Section = "5% GST Purchase",
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getProductVat5;
            }

        }

        private List<Purchase> GetVat13ProductDetail(int PartyId, string dateFrom, string dateTo, int areaId, int fYear)
        {
            //int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? vat = Convert.ToDecimal(13.50);
                var getProductVat13 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                  row.ProductPurchase.AreaId == areaId
                                                  && row.ProductPurchase.FyId == fYear
                                               && row.ProductPurchase.Party_MSTR.Id == PartyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == vat)
                                               ).GroupBy(g => g.ProductPurchase.Party_MSTR.Id)
                                .Select(q =>
                                    new Purchase
                                    {
                                        Section = "13.5% GST Purchase",
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getProductVat13;
            }

        }

        private List<Purchase> GetVat14ProductDetail(int PartyId, string dateFrom, string dateTo, int areaId, int fYear)
        {
            //int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? vat = Convert.ToDecimal(14.5);
                var getProductVat14 = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                  row.ProductPurchase.AreaId == areaId
                                                  && row.ProductPurchase.FyId == fYear
                                               && row.ProductPurchase.Party_MSTR.Id == PartyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == vat)
                                               ).GroupBy(g => g.ProductPurchase.Party_MSTR.Id)
                                .Select(q =>
                                    new Purchase
                                    {
                                        Section = "14.5% GST Purchase",
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();
                return getProductVat14;
            }

        }

        private List<Purchase> GetNonTaxProduct(int PartyId, string dateFrom, string dateTo, int areaId, int fYear)
        {
            //int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            //  int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getNonTaxProduct = db.ProductPurchaseDetails.Include("ProductPurchase").Where(row =>
                                                  row.ProductPurchase.AreaId == areaId
                                                  && row.ProductPurchase.FyId == fYear
                                               && row.ProductPurchase.Party_MSTR.Id == PartyId
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               && (row.VatPercentage == 0)
                                               ).GroupBy(g => g.ProductPurchase.Party_MSTR.Id)
                                .Select(q =>
                                    new Purchase
                                    {

                                        PartyId = q.Key,
                                        SaleValue = q.Sum(s => s.Amount),
                                        VatValue = q.Sum(s => s.Vat),
                                        GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                        Quantity = q.Sum(s => s.Demand)
                                    }).ToList();

                var getNonTaxMilk = db.MilkPurchaseDetails.Include("MilkPurchase").Where(row =>
                                                 row.MilkPurchase.AreaId == areaId
                                                 && row.MilkPurchase.FyId == fYear
                                              && row.MilkPurchase.Party_MSTR.Id == PartyId
                                              && (row.MilkPurchase.DateTime >= DateFrom)
                                              && (row.MilkPurchase.DateTime <= DateTo)
                                              ).GroupBy(g => g.MilkPurchase.Party_MSTR.Id)
                               .Select(q =>
                                   new Purchase
                                   {
                                       PartyId = q.Key,
                                       SaleValue = q.Sum(s => s.Amount),
                                       VatValue = 0,
                                       GrossValue = q.Sum(s => s.Amount),
                                       Quantity = q.Sum(s => s.Quantity)
                                   }).ToList();

                var nontax = getNonTaxProduct.Concat(getNonTaxMilk).ToList();

                var final = nontax.GroupBy(g => g.PartyId).Select(q => new Purchase
                {
                    Section = "Exempted GST Purchase",
                    PartyId = q.Key,
                    SaleValue = q.Sum(s => s.SaleValue),
                    VatValue = 0,
                    GrossValue = q.Sum(s => s.GrossValue),
                    Quantity = q.Sum(s => s.Quantity)
                }).ToList();

                return final;
            }

        }

        private List<NonTaxMilk> GetNonTaxMilk(int zoneId, string dateFrom, string dateTo)
        {
            int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getNonTaxMilk = db.MilkDemandDetails.Include("MilkDemand").Include("MilkType_MSTR").Where(row =>
                                                  row.MilkDemand.AreaId == areaId
                                                  && row.MilkDemand.FyId == fYear
                                               && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.MilkDemand.DateTime >= DateFrom)
                                               && (row.MilkDemand.DateTime <= DateTo)
                                               ).GroupBy(g => g.MilkTypeId)
                                .Select(q =>
                                    new NonTaxMilk
                                    {
                                        MilkType = q.Select(s => s.MilkType_MSTR.MilkType).FirstOrDefault(),
                                        SaleValue = (q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand)) * q.Select(s => s.Rate).FirstOrDefault(),
                                        VatValue = 0,
                                        GrossValue = (q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand)) * q.Select(s => s.Rate).FirstOrDefault(),
                                        Quantity = (q.Sum(s => s.MorningDemand) + q.Sum(s => s.EveningDemand))
                                    }).ToList();
                return getNonTaxMilk;
            }

        }


        public ActionResult SaleTax_PDFLink(int PartyId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("SaleTax_PDF", new { PartyId = PartyId, area = areaId, fromDate = DateFrom, toDate = DateTo, finYr = fYear }) { FileName = "SaleTax.pdf" };
            }
            catch
            {
                return RedirectToAction("SaleTax");
            }
        }




        [HttpGet]
        public ActionResult SaleTax_PDF(int PartyId, int area, DateTime fromDate, DateTime toDate, int finYr)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.FromDate = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.ToDate = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Party = db.Party_MSTR.Where(r => r.Id == PartyId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                SaleTaxModelView model = new SaleTaxModelView();
                var dateFrom = fromDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = toDate.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));


                var vatPercentage = db.ProductPurchaseDetails.Include("ProductPurchase").Where(r => r.ProductPurchase.DateTime >= fromDate && r.ProductPurchase.DateTime <= toDate).GroupBy(g => g.VatPercentage).ToList();

                List<Purchase> getvat5Product1 = GetVat5ProductDetail1(PartyId, dateFrom, dateTo, area);

                List<PurchaseDetails> listPurchase = new List<PurchaseDetails>();
                List<SalesDetails> listSales = new List<SalesDetails>();
                List<SalesDetails> listSales1 = new List<SalesDetails>();


                var vat = Convert.ToDecimal(13.5);
                var vat14 = Convert.ToDecimal(14.5);
                foreach (var item in getvat5Product1)
                {
                    listPurchase.Add(new PurchaseDetails
                    {
                        Section = item.Section,
                        NetPurchaseValue = item.SaleValue,
                        VatAmount = item.VatValue,
                        GrossValue = item.GrossValue,
                        Quantity = item.Quantity,
                        VatPercentage = item.VatPercentage
                    });
                }
                model.listPurchaseDetails = listPurchase;


                var partyzone = db.Party_MSTR.FirstOrDefault(p => p.Id == PartyId && p.AreaId == area).ZoneId;

                var productSalesRate = db.Product_MSTR.Where(r => r.AreaId == area).ToList();

                //==========================================================TOTAL PRODUCT IN TAX=====================================================================

                var taxType = db.ProductPurchaseDetails.Where(m => m.ProductPurchase.PartyId == PartyId && m.ProductPurchase.AreaId == area
         && m.ProductPurchase.DateTime >= fromDate
         && m.ProductPurchase.DateTime <= toDate).GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in taxType)
                {

                    var tax = item.FirstOrDefault().VatPercentage;
                    var vatRt = Convert.ToDecimal(tax);

                    var productDetailsexempted = db.ProductPurchaseDetails.Include("ProductPurchase").Where(m => m.ProductPurchase.PartyId == PartyId && m.ProductPurchase.AreaId == area
             && m.ProductPurchase.DateTime >= fromDate
             && m.ProductPurchase.DateTime <= toDate
             && m.VatPercentage == tax)
             .GroupBy(g => new { g.ProductPurchase.PartyId, g.ProductId })
             .Select(m => new
             {
                 partyId = m.Key.PartyId,
                 ProductId = m.Key.ProductId,
                 Quantity = m.Sum(n => n.Demand)
             }).ToList();

                    var productsaleratesexempted = from m in productDetailsexempted
                                                   from s in productSalesRate
                                                   where m.ProductId == s.Id
                                                   select new SalesDetails { PartyId = m.partyId, Quantity = m.Quantity, Section = tax + "% GST", NetPurchaseValue = m.Quantity * s.RetailerPriceB, VatAmount = (((m.Quantity * s.RetailerPriceN) * vatRt) / 100) };

                    var finalexemProduct = productsaleratesexempted.GroupBy(g => g.PartyId).Select(s => new SalesDetails
                    {
                        Quantity = s.Sum(q => q.Quantity),
                        Section = s.FirstOrDefault().Section,
                        NetPurchaseValue = s.Sum(q => q.NetPurchaseValue),
                        VatAmount = s.Sum(q => q.VatAmount),
                        VatPercentage = tax,
                    }).ToList();

                    listSales1 = finalexemProduct.Concat(listSales1).ToList();
                }

                //======================================================MILK SALES RATE============================================================================

                var salerates = db.MilkSalesRate_MSTR.Where(p => p.ZoneCode == partyzone && p.AreaId == area).ToList();

                var milkdetails = db.MilkPurchaseDetails.Include("MilkPurchase").Where(m => m.MilkPurchase.PartyId == PartyId
                    && m.MilkPurchase.DateTime >= fromDate
                    && m.MilkPurchase.DateTime <= toDate)
                    .GroupBy(g => new { g.MilkPurchase.PartyId, g.MilkTypeId })
                    .Select(m => new
                    {
                        partyId = m.Key.PartyId,
                        MilkTypeId = m.Key.MilkTypeId,
                        Quantity = m.Sum(n => n.Quantity)
                    }).ToList();

                var milksalerates = from m in milkdetails
                                    from s in salerates
                                    where m.MilkTypeId == s.MilkCode
                                    select new SalesDetails { PartyId = m.partyId, Quantity = m.Quantity, VatAmount = 0, NetPurchaseValue = m.Quantity * s.RetailerPrice };

                var totalmilksaleamount = milksalerates.GroupBy(g => g.PartyId).Select(s => new SalesDetails
                {
                    Quantity = s.Sum(q => q.Quantity),
                    Section = "0% GST Sales",
                    NetPurchaseValue = s.Sum(q => q.NetPurchaseValue),
                    VatAmount = s.Sum(q => q.VatAmount),
                    VatPercentage = 0
                }).ToList();

                if (totalmilksaleamount == null)
                    return null;


                var finalexem = totalmilksaleamount.Concat(listSales1.Where(r => r.VatPercentage == 0)).ToList();

                var ExemVatFinal = finalexem.GroupBy(g => g.PartyId).Select(s => new SalesDetails
                {
                    Quantity = s.Sum(q => q.Quantity),
                    Section = "Exempted GST Sales",
                    NetPurchaseValue = s.Sum(q => q.NetPurchaseValue),
                    VatAmount = s.Sum(q => q.VatAmount)
                }).ToList();


                var SalesFinal = ExemVatFinal.Concat(listSales1.Where(r => r.VatPercentage != 0)).ToList();

                foreach (var item in SalesFinal)
                {
                    listSales.Add(new SalesDetails
                    {
                        Section = item.Section,
                        NetPurchaseValue = item.NetPurchaseValue == null ? 0 : item.NetPurchaseValue,
                        VatAmount = item.VatAmount == null ? 0 : item.VatAmount,
                        GrossValue = item.GrossValue == null ? 0 : item.GrossValue,
                        Quantity = item.Quantity
                    });
                }

                model.listSalesDetails = listSales;
                model.GrossValue = listSales.Sum(s => s.NetPurchaseValue) + listSales.Sum(s => s.VatAmount) + listPurchase.Sum(s => s.GrossValue);
                model.NetPurchaseValue = listSales.Sum(s => s.NetPurchaseValue) + listPurchase.Sum(s => s.NetPurchaseValue);
                model.VatAmount = listSales.Sum(s => s.VatAmount) + listPurchase.Sum(s => s.VatAmount);
                return PartialView(model);

            }
        }
    }
}
