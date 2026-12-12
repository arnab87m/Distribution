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
using Rotativa.Options;
using System.Data.Entity.Infrastructure;

namespace DistributionManagement.Controllers
{
    public class CompleteSalesReportController : Controller
    {
        //
        // GET: /CompleteSalesReport/

        public ActionResult ConjugateSalesReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);

                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Area
                }).ToList();
                ViewBag.zone = Zone;
                return View();
            }
        }

        public ActionResult ConjugateSalesReportDetails(int zoneId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ViewBag.FromDate = dateFrom;
                ViewBag.ToDate = dateTo;
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int area = Convert.ToInt32(Session["areaid"]);
                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetVatALLProductDetail1(zoneId, dateFrom, dateTo, area, fYear);
                List<NonTaxMilk> getNonTaxMilk = GetNonTaxMilk(zoneId, dateFrom, dateTo, area, fYear);
                List<IceCreamWithGST> getIceDetail = GetVatALLIceCreamDetail(zoneId, dateFrom, dateTo, area, fYear);

                model.listIceCreamWithGST = getIceDetail;

                model.listProductWithVat5 = getvat5Product1;

                model.listNonTaxMilk = getNonTaxMilk;

                model.SaleValue = getvat5Product1.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                model.VatValue = getvat5Product1.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                model.GrossValue = getvat5Product1.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                model.Quantity = getvat5Product1.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);

                return View(model);
            }
        }

        private List<IceCreamWithGST> GetVatALLIceCreamDetail(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<IceCreamWithGST> getvat5Product = new List<IceCreamWithGST>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(row =>
                                                  row.IceCreamDemand.AreaId == area
                                                      // && row.ProductDemand.FyId == fYear
                                               && row.IceCreamDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.IceCreamDemand.DateTime >= DateFrom)
                                               && (row.IceCreamDemand.DateTime <= DateTo)).ToList();

                var vatType = p_Details.GroupBy(g => g.GstPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().GstPercentage;
                    var getProductVat5 = p_Details.Where(row => row.GstPercentage == tax).GroupBy(g => g.IceProductId)
                                    .Select(q =>
                                        new IceCreamWithGST
                                        {
                                            Hsn_Code = q.Select(s => s.IceCreamProduct.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                            PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = q.Sum(s => s.Amount),
                                            VatValue = q.Sum(s => s.Gst),
                                            GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Gst),
                                            Quantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    // getvat5Product = getProductVat5;

                    getvat5Product = getProductVat5.Concat(getvat5Product).ToList();

                }
                return getvat5Product;
            }

        }

        private List<ProductWithVat5> GetVatALLProductDetail1(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<ProductWithVat5> getvat5Product = new List<ProductWithVat5>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details=db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                 // && row.ProductDemand.FyId == fYear
                                               && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)).ToList();

                var vatType = p_Details.GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().VatPercentage;
                    var getProductVat5 = p_Details.Where(row =>row.VatPercentage == tax).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ProductWithVat5
                                        {
                                            Hsn_Code = q.Select(s => s.Product_MSTR.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = q.Sum(s => s.Amount),
                                            VatValue = q.Sum(s => s.Vat),
                                            GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                            Quantity = q.Sum(s => s.Demand),
                                            UnitConver= q.Select(s => s.Product_MSTR.PackUnit_MSTR.Code).FirstOrDefault(),
                                        }).ToList();

                    // getvat5Product = getProductVat5;

                    getvat5Product = getProductVat5.Concat(getvat5Product).ToList();

                }
                return getvat5Product;
            }

        }

        private List<ProductWithVat5> GetVat5ProductDetail(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProductVat5 = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                //  && row.ProductDemand.FyId == fYear
                                               && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)
                                               && (row.VatPercentage == 5)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new ProductWithVat5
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

        private List<ProductWithVat13> GetVat13ProductDetail(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? vat = Convert.ToDecimal(13.50);
                var getProductVat13 = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                 // && row.ProductDemand.FyId == fYear
                                               && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)
                                               && (row.VatPercentage == vat)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new ProductWithVat13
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

        private List<ProductWithVat14> GetVat14ProductDetail(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? vat = Convert.ToDecimal(14.50);
                var getProductVat14 = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                 // && row.ProductDemand.FyId == fYear
                                               && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)
                                               && (row.VatPercentage == vat)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new ProductWithVat14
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

        private List<NonTaxProduct> GetNonTaxProduct(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getNonTaxProduct = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                  //&& row.ProductDemand.FyId == fYear
                                               && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)
                                               && (row.VatPercentage == 0)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new NonTaxProduct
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

        private List<NonTaxMilk> GetNonTaxMilk(int zoneId, string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            List<NonTaxMilk> list = new List<NonTaxMilk>();
            var scope = TransactionUtils.CreateTransactionScope();
            using (scope)
            {
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {


                    var milkMaster = db.MilkType_MSTR.Where(r => r.AreaId == area);

                    var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(row =>
                                        row.MilkDemand.AreaId == area
                                            //&& row.MilkDemand.FyId == fYear
                                     && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                     && (row.MilkDemand.DateTime >= DateFrom)
                                     && (row.MilkDemand.DateTime <= DateTo)).ToList();


                    var getNonTaxMilk1 = details.GroupBy(g => g.MilkTypeId)
                      .Select(q =>
                          new
                          {
                              Id = q.Key,
                              //MilkType = milkMaster.Where(r => r.Id == q.Key).Select(s => s.MilkType).FirstOrDefault(),
                              Rate = q.Select(s => s.Rate).FirstOrDefault(),
                              VatValue = 0,
                              evening = q.Sum(s => s.EveningDemand),
                              morning = q.Sum(s => s.MorningDemand),
                          }).ToList();



                    var getNonTaxMilk = getNonTaxMilk1
                                    .Select(q =>
                                        new NonTaxMilk
                                        {
                                            Hsn_Code = milkMaster.Where(r => r.Id == q.Id).Select(s => s.Hsn_Code).FirstOrDefault(),
                                            MilkType = milkMaster.Where(r => r.Id == q.Id).Select(s => s.MilkType).FirstOrDefault(),
                                            SaleValue = (q.morning + q.evening) * q.Rate,
                                            VatValue = 0,
                                            GrossValue = (q.morning + q.evening) * q.Rate,
                                            Quantity = (q.morning + q.evening)
                                        }).ToList();

                    scope.Complete();
                    return getNonTaxMilk;
                }
            }

        }

        public ActionResult completeSales_PDFLink(int zoneId, string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {


                return new ActionAsPdf("CompleteSales_PDF", new { area = areaId, fromDate = dateFrom, toDate = dateTo, zoneId = zoneId, finYr = fYear })
                {
                    FileName = "CompleteSalesReport.pdf",

                };
            }
            catch
            {
                return RedirectToAction("ConjugateSalesReport");
            }
        }

        [HttpGet]
        public ActionResult CompleteSales_PDF(int area, string fromDate, string toDate, int zoneId, int finYr)
        {

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;


            var dateFrom = fromDate;
            var dateTo = toDate;
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetVatALLProductDetail1(zoneId, dateFrom, dateTo, area, finYr);

                //List<ProductWithVat5> getvat5Product = GetVat5ProductDetail(zoneId, dateFrom, dateTo, area, finYr);
                //List<ProductWithVat13> getvat13Product = GetVat13ProductDetail(zoneId, dateFrom, dateTo, area, finYr);
                //List<ProductWithVat14> getvat14Product = GetVat14ProductDetail(zoneId, dateFrom, dateTo, area, finYr);
                //List<NonTaxProduct> getNonTaxProduct = GetNonTaxProduct(zoneId, dateFrom, dateTo, area, finYr);
                List<NonTaxMilk> getNonTaxMilk = GetNonTaxMilk(zoneId, dateFrom, dateTo, area, finYr);

                //model.listProductWithVat5 = getvat5Product;
                //model.listProductWithVat13 = getvat13Product;
                //model.listProductWithVat14 = getvat14Product;
                //model.listNonTaxProduct = getNonTaxProduct;
                model.listProductWithVat5 = getvat5Product1;
                model.listNonTaxMilk = getNonTaxMilk;
                //model.SaleValue = getvat5Product.Sum(s => s.SaleValue) + getvat13Product.Sum(s => s.SaleValue) + getvat14Product.Sum(s => s.SaleValue) + getNonTaxProduct.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                //model.VatValue = getvat5Product.Sum(s => s.VatValue) + getvat13Product.Sum(s => s.VatValue) + getvat14Product.Sum(s => s.VatValue) + getNonTaxProduct.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                //model.GrossValue = getvat5Product.Sum(s => s.GrossValue) + getvat13Product.Sum(s => s.GrossValue) + getvat14Product.Sum(s => s.GrossValue) + getNonTaxProduct.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                //model.Quantity = getvat5Product.Sum(s => s.Quantity) + getvat13Product.Sum(s => s.Quantity) + getvat14Product.Sum(s => s.Quantity) + getNonTaxProduct.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);

                model.SaleValue = getvat5Product1.Sum(s => s.SaleValue) + getNonTaxMilk.Sum(s => s.SaleValue);
                model.VatValue = getvat5Product1.Sum(s => s.VatValue) + getNonTaxMilk.Sum(s => s.VatValue);
                model.GrossValue = getvat5Product1.Sum(s => s.GrossValue) + getNonTaxMilk.Sum(s => s.GrossValue);
                model.Quantity = getvat5Product1.Sum(s => s.Quantity) + getNonTaxMilk.Sum(s => s.Quantity);

                ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                return View(model);
            }


        }



    }
}
