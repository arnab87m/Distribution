using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rotativa;
using System.Globalization;
using DistributionManagement.Models;

namespace DistributionManagement.Controllers
{
    public class InvoiceController : Controller
    {
        //
        // GET: /Invoice/

        public ActionResult InvoiceSearch()
        {
            List<SelectListItem> li = new List<SelectListItem>();
            li.Add(new SelectListItem { Text = "Milk", Value = "1" });
            li.Add(new SelectListItem { Text = "Product", Value = "2" });
            li.Add(new SelectListItem { Text = "Ice-Cream", Value = "3" });
            ViewBag.shift = li;
            return View();
        }

        public ActionResult RetailerInvoice(int retailerId, string dateFrom, int invoiceOn)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);


            DailyMilkDemandReportModelView model = new DailyMilkDemandReportModelView();
            List<MilkDemandList> milkDemandList = new List<MilkDemandList>();
            List<MilkList> milkList = new List<MilkList>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == retailerId).FirstOrDefault();
                var milkDemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                    .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime == DateFrom)
                    .Select(s => new MilkDemandList
                    {
                        Hsn_Code = s.MilkType_MSTR.Hsn_Code,
                        dateTime = s.MilkDemand.DateTime,
                        MilkType = s.MilkType_MSTR.MilkType,
                        MorningDemand = s.MorningDemand + s.EveningDemand,
                        UnitPrice = s.Rate,
                        DemandAmount = s.Rate * (s.MorningDemand + s.EveningDemand),
                        Date = s.MilkDemand.Date,
                        ChallanNo = s.MilkDemand.MrNo,
                        InvoiceNo = s.MilkDemand.InvoiceNo

                    }).OrderBy(o => o.dateTime).ToList();
              
                    model.InvoiceNo = milkDemandDetails.FirstOrDefault().InvoiceNo;
                
                model.TotalMildAmount = milkDemandDetails.Sum(s => s.DemandAmount);
                model.MrNo = milkDemandDetails.Select(s => s.ChallanNo).FirstOrDefault();
                model.MilkDemandDate = milkDemandDetails.Select(s => s.Date).FirstOrDefault();
                var demandDetails = milkDemandDetails.OrderBy(d => d.dateTime).ToList();
                model.milkDemandList = demandDetails;
                ViewBag.AreaName = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.Description).FirstOrDefault();
                ViewBag.zoneName = retailerDetails.Zone_MSTR.Zone;
                ViewBag.ZoneAddress = retailerDetails.Zone_MSTR.Address;
                ViewBag.ZoneTin = retailerDetails.Zone_MSTR.TinNo;
                ViewBag.customerName = retailerDetails.RetailerName;
                ViewBag.custCode = retailerDetails.RetailerCode;
                ViewBag.address = retailerDetails.Address;
                ViewBag.mobileNo = retailerDetails.MobileNo;
                ViewBag.TinNo = retailerDetails.TinNo;

                var numtowords = new NumberToEnglish();
                ViewBag.BCTotalAmount = numtowords.changeNumericToWords(Math.Ceiling(Convert.ToDecimal(model.TotalMildAmount)));
                return PartialView(model);

            }
        }

        public ActionResult RetailerInvoiceProduct(int retailerId, string dateFrom, int invoiceOn)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);


            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == retailerId).FirstOrDefault();


                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();


                var demandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                        .Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime == DateFrom && r.ProductDemand.RetailerId == retailerId)

                        .Select(s => new ProductDistributionList
                        {
                            Date = s.ProductDemand.Date,
                            DsrPossition = s.Product_MSTR.DsrPosition,
                            ProductId = s.ProductId,
                            ProductName = s.Product_MSTR.BasicProduct_MSTR.ProductName,
                            PackSize = s.Product_MSTR.PackSize,
                            PackUnit = s.Product_MSTR.PackUnit_MSTR.Description,
                            Quantity = s.Demand,
                            Amount = s.Amount,
                            VatAmount = s.Vat,
                            VatPercentage = s.VatPercentage,
                            TotalVatAmount = s.ProductDemand.Vat,
                            TotalAmount = s.ProductDemand.TotalDemand,
                            UnitPrice = s.Rate,
                            TotalAmountRow = s.Vat + s.Amount,
                            ChallanNo = s.ProductDemand.MrNo,
                        }).OrderBy(o => o.DsrPossition).ToList();

                model.MrNo = demandDetails.Select(s => s.ChallanNo).FirstOrDefault();
                model.DemandDate = demandDetails.Select(s => s.Date).FirstOrDefault();

                ViewBag.AreaName = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.Description).FirstOrDefault();
                ViewBag.zoneName = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.Zone_MSTR.Zone).FirstOrDefault();
                ViewBag.customerName = retailerDetails.RetailerName;
                ViewBag.address = retailerDetails.Address;
                ViewBag.mobileNo = retailerDetails.MobileNo;
                ViewBag.TinNo = retailerDetails.TinNo;

                var numtowords = new NumberToEnglish();
                ViewBag.BCTotalAmount = numtowords.changeNumericToWords(Math.Ceiling(Convert.ToDecimal(demandDetails.Sum(s => s.TotalAmountRow))));

                model.productDistributionList = demandDetails;


                return PartialView(model);

            }
        }


        public ActionResult RetailerInvoiceProduct_GST(int retailerId, string dateFrom, int invoiceOn)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var gstDate = DateTime.ParseExact("30/06/2017", dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);

            if (DateFrom <= gstDate)
            {
                return RedirectToAction("RetailerInvoiceProduct", new { retailerId = retailerId, dateFrom = dateFrom, invoiceOn = invoiceOn });
            }


            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == retailerId).FirstOrDefault();


                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();

                var demandDetails_GST = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                        .Where(r => r.ProductDemand.AreaId == areaId  && r.ProductDemand.DateTime == DateFrom && r.ProductDemand.RetailerId == retailerId && (r.Demand!=null||r.Demand==0) )

                        .Select(s => new ProductDistributionList_GST
                        {
                            Date = s.ProductDemand.Date,
                            DsrPossition = s.Product_MSTR.DsrPosition,
                            ProductId = s.ProductId,
                            ProductName = s.Product_MSTR.BasicProduct_MSTR.ProductName,
                            PackSize = s.Product_MSTR.PackSize,
                            PackUnit = s.Product_MSTR.PackUnit_MSTR.Description,
                            Quantity = s.Demand,
                            Amount = s.Amount,
                            VatAmount = s.Vat,
                            VatPercentage = s.VatPercentage,
                            TotalVatAmount = s.ProductDemand.Vat,
                            TotalAmount = s.ProductDemand.TotalDemand,
                            UnitPrice = s.Rate,
                            TotalAmountRow = s.Vat + s.Amount,
                            ChallanNo = s.ProductDemand.MrNo,
                            Hsn_Code = s.Product_MSTR.Hsn_Code == null ? "" : s.Product_MSTR.Hsn_Code,
                            InvoiceNo = s.ProductDemand.InvoiceNo,
                            InvoPrefix=s.ProductDemand.InvoicePrefix
                        }).OrderBy(o => o.DsrPossition).ToList();


                //var demandDetails = db.ProductDemandDetails.Include("ProductDemand").Include("ProductDemand.Retailer_Mstr").Include("Product_MSTR")
                //        .Where(r => r.ProductDemand.AreaId == areaId && r.Vat == 0 && r.ProductDemand.DateTime == DateFrom && r.ProductDemand.RetailerId == retailerId)

                //        .Select(s => new ProductDistributionList
                //        {
                //            Date = s.ProductDemand.Date,
                //            DsrPossition = s.Product_MSTR.DsrPosition,
                //            ProductId = s.ProductId,
                //            ProductName = s.Product_MSTR.BasicProduct_MSTR.ProductName,
                //            PackSize = s.Product_MSTR.PackSize,
                //            PackUnit = s.Product_MSTR.PackUnit_MSTR.Description,
                //            Quantity = s.Demand,
                //            Amount = s.Amount,
                //            VatAmount = s.Vat,
                //            VatPercentage = s.VatPercentage,
                //            TotalVatAmount = s.ProductDemand.Vat,
                //            TotalAmount = s.ProductDemand.TotalDemand,
                //            UnitPrice = s.Rate,
                //            TotalAmountRow = s.Vat + s.Amount,
                //            ChallanNo = s.ProductDemand.MrNo,
                //            Hsn_Code = s.Product_MSTR.Hsn_Code == null ? "" : s.Product_MSTR.Hsn_Code,
                //            InvoiceNo = s.ProductDemand.InvoiceNo
                //        }).OrderBy(o => o.DsrPossition).ToList();

                model.MrNo = demandDetails_GST.Select(s => s.ChallanNo).FirstOrDefault();
                model.DemandDate = demandDetails_GST.Select(s => s.Date).FirstOrDefault();

                ViewBag.AreaName = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.Description).FirstOrDefault();
                ViewBag.zoneName = retailerDetails.Zone_MSTR.Zone;
                ViewBag.ZoneAddress = retailerDetails.Zone_MSTR.Address;
                ViewBag.ZoneTin = retailerDetails.Zone_MSTR.TinNo;
                ViewBag.customerName = retailerDetails.RetailerName;
                ViewBag.address = retailerDetails.Address;
                ViewBag.mobileNo = retailerDetails.MobileNo;
                ViewBag.TinNo = retailerDetails.TinNo;
                // Fix for CS8957 and CS0173: Ensure both branches of the conditional expression return the same type (string).
                ViewBag.invoice = demandDetails_GST.Count() == 0
                    ? "0"
                    : (demandDetails_GST.FirstOrDefault().InvoPrefix + Convert.ToString(demandDetails_GST.FirstOrDefault().InvoiceNo));
               // ViewBag.invoice = demandDetails_GST.Count() == 0 ? 0 : (demandDetails_GST.FirstOrDefault().InvoPrefix+"/"+Convert.ToString( demandDetails_GST.FirstOrDefault().InvoiceNo));
                ViewBag.code = retailerDetails.RetailerCode;

                var numtowords = new NumberToEnglish();
                //ViewBag.BCTotalAmount = numtowords.changeNumericToWords(Math.Ceiling(Convert.ToDecimal(demandDetails.Sum(s => s.TotalAmountRow))));

                //model.productDistributionList = demandDetails;


                ViewBag.BCTotalAmount_GST = numtowords.changeNumericToWords(demandDetails_GST.Sum(s => s.TotalAmountRow));

                model.productDistributionList_GST = demandDetails_GST;


                return PartialView(model);

            }
        }


        public ActionResult RetailerInvoiceIceCream_GST(int retailerId, string dateFrom, int invoiceOn)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var gstDate = DateTime.ParseExact("30/06/2017", dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);

            if (DateFrom <= gstDate)
            {
                return RedirectToAction("RetailerInvoiceProduct", new { retailerId = retailerId, dateFrom = dateFrom, invoiceOn = invoiceOn });
            }


            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == retailerId).FirstOrDefault();


                ProductDistributionModelView model = new ProductDistributionModelView();
                List<ProductDistributionList> productDistributionList = new List<ProductDistributionList>();

                var demandDetails_GST = db.IceCreamDemandDetails.Include("IceCreamDemand").Include("IceCreamDemand.Retailer_Mstr").Include("IceCreamProduct")
                        .Where(r => r.IceCreamDemand.AreaId == areaId && r.Gst != 0 && r.IceCreamDemand.DateTime == DateFrom && r.IceCreamDemand.RetailerId == retailerId)

                        .Select(s => new ProductDistributionList_GST
                        {
                            Date = s.IceCreamDemand.Date,
                            DsrPossition = s.IceCreamProduct.DsrPosition,
                            ProductId = s.IceProductId,
                            ProductName = s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type,
                            PackSize = s.IceCreamProduct.PackSize,
                            PackUnit = s.IceCreamProduct.PackUnit_MSTR.Description,
                            Quantity = s.Demand,
                            Amount = s.Amount,
                            VatAmount = s.Gst,
                            VatPercentage = s.GstPercentage,
                            TotalVatAmount = s.IceCreamDemand.TotalGST,
                            TotalAmount = s.IceCreamDemand.TotalDemand,
                            UnitPrice = s.Rate,
                            TotalAmountRow = s.Gst + s.Amount,
                            ChallanNo = s.IceCreamDemand.MrNo,
                            Hsn_Code = s.IceCreamProduct.Hsn_Code == null ? "" : s.IceCreamProduct.Hsn_Code,
                            InvoiceNo = s.IceCreamDemand.InvoiceNo
                        }).OrderBy(o => o.DsrPossition).ToList();


                //var demandDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Include("IceCreamDemand.Retailer_Mstr").Include("IceCreamProduct")
                //        .Where(r => r.IceCreamDemand.AreaId == areaId && r.Gst == 0 && r.IceCreamDemand.DateTime == DateFrom && r.IceCreamDemand.RetailerId == retailerId)

                //        .Select(s => new ProductDistributionList
                //        {
                //            Date = s.IceCreamDemand.Date,
                //            DsrPossition = s.IceCreamProduct.DsrPosition,
                //            ProductId = s.IceProductId,
                //            ProductName = s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type,
                //            PackSize = s.IceCreamProduct.PackSize,
                //            PackUnit = s.IceCreamProduct.PackUnit_MSTR.Description,
                //            Quantity = s.Demand,
                //            Amount = s.Amount,
                //            VatAmount = s.Gst,
                //            VatPercentage = s.GstPercentage,
                //            TotalVatAmount = s.IceCreamDemand.TotalGST,
                //            TotalAmount = s.IceCreamDemand.TotalDemand,
                //            UnitPrice = s.Rate,
                //            TotalAmountRow = s.Gst + s.Amount,
                //            ChallanNo = s.IceCreamDemand.MrNo,
                //            Hsn_Code = s.IceCreamProduct.Hsn_Code == null ? "" : s.IceCreamProduct.Hsn_Code,
                //            InvoiceNo = s.IceCreamDemand.InvoiceNo
                //        }).OrderBy(o => o.DsrPossition).ToList();

                model.MrNo = demandDetails_GST.Select(s => s.ChallanNo).FirstOrDefault();
                model.DemandDate = demandDetails_GST.Select(s => s.Date).FirstOrDefault();

                ViewBag.AreaName = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.Description).FirstOrDefault();
                ViewBag.zoneName = retailerDetails.Zone_MSTR.Zone;
                ViewBag.ZoneAddress = retailerDetails.Zone_MSTR.Address;
                ViewBag.ZoneTin = retailerDetails.Zone_MSTR.TinNo;
                ViewBag.customerName = retailerDetails.RetailerName;
                ViewBag.address = retailerDetails.Address;
                ViewBag.mobileNo = retailerDetails.MobileNo;
                ViewBag.TinNo = retailerDetails.TinNo;
                ViewBag.invoice = demandDetails_GST.Count() == 0 ? 0 : demandDetails_GST.FirstOrDefault().InvoiceNo;
                ViewBag.code = retailerDetails.RetailerCode;

                var numtowords = new NumberToEnglish();
                ViewBag.BCTotalAmount = numtowords.changeNumericToWords(Math.Ceiling(Convert.ToDecimal(demandDetails_GST.Sum(s => s.TotalAmountRow))));

                //model.productDistributionList = demandDetails;


                ViewBag.BCTotalAmount_GST = numtowords.changeNumericToWords(demandDetails_GST.Sum(s => s.TotalAmountRow));

                model.productDistributionList_GST = demandDetails_GST;


                return PartialView(model);

            }
        }

    }
}
