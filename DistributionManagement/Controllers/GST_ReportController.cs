using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ClosedXML;
//using ClosedXML.Excel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

//using Microsoft.Office.Tools;
using Microsoft.Office.Interop.Excel;

namespace DistributionManagement.Controllers
{
    public class GST_ReportController : Controller
    {

        #region B 2 B
        public ActionResult Gst_B2B()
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

        private List<B2B_List> GetB2B_Result(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var culture1 = "en-gb";
                string dateFormat1 = "dd-MMM-yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                var retail = db.Retailer_MSTR.Where(r => r.AreaId == area && r.TinNo != null).ToList();
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var invStr = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.ProductInvoice).FirstOrDefault();

                var demandDetails = db.ProductDemandDetails.Where(row =>
                                                  row.ProductDemand.Retailer_MSTR.TinNo != null
                                                 && row.ProductDemand.AreaId == area
                                             // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                             && row.ProductDemand.DateTime >= DateFrom
                                             && row.ProductDemand.DateTime <= DateTo
                                             && row.VatPercentage != 0
                                            ).ToList();



                //.GroupBy(g => new { g.VatPercentage, g.ProductDemand.InvoiceNo })
                var reportList = demandDetails.GroupBy(g => new { g.ProductDemand.Id, g.VatPercentage }).Select(s => new B2B_List
                {
                    GSTIN_UIN_Of_Recipient = retail.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().TinNo,
                    Invoice_Number = s.FirstOrDefault().ProductDemand.InvoicePrefix,
                    Invoice = s.FirstOrDefault().ProductDemand.InvoiceNo,
                    Invoice_Date = Convert.ToDateTime(s.FirstOrDefault().ProductDemand.DateTime).ToString(dateFormat1, CultureInfo.CreateSpecificCulture(culture1)),
                    Invoice_Value = demandDetails.Where(r => r.ProductDemandId == s.Key.Id).Sum(q => q.Amount) + demandDetails.Where(r => r.ProductDemandId == s.Key.Id).Sum(q => q.Vat),
                    RetailerName = retail.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().RetailerName,
                    Place_Of_Supply = "10-Bihar",
                    Reverse_Charge = "N",
                    Invoice_Type = "Regular",
                    E_Commerce_GSTIN = "",
                    InvoiceFor = "P",
                    Rate = s.Key.VatPercentage,
                    Taxable_Value = s.Where(r => r.VatPercentage == s.Key.VatPercentage).Sum(o => o.Amount),
                    Cess_Amount = 0,
                    DemandDate = s.FirstOrDefault().ProductDemand.DateTime

                }).ToList();

                //var demandDetails_Milk = db.MilkDemandDetails.Where(row =>
                //      row.MilkDemand.Retailer_MSTR.TinNo != null
                //                             && row.MilkDemand.AreaId == area
                //                           // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                //                           && row.MilkDemand.DateTime >= DateFrom
                //                           && row.MilkDemand.DateTime <= DateTo

                //                           );

                //var mainDemand = db.MilkDemands.Where(row =>
                //       row.Retailer_MSTR.TinNo != null
                //                            && row.AreaId == area
                //                           // && row.Retailer_MSTR.ZoneCode == zoneId
                //                           && row.DateTime >= DateFrom
                //                           && row.DateTime <= DateTo

                //                           );

                //List<B2B_List> list_Milk = new List<B2B_List>();
                //foreach (var s in mainDemand)
                //{
                //    B2B_List lst = new B2B_List();
                //    lst.GSTIN_UIN_Of_Recipient = s.Retailer_MSTR.TinNo;
                //    lst.Invoice_Number = "M/";
                //    lst.Invoice = s.InvoiceNo;
                //    lst.Invoice_Date = s.DateTime == null ? "" : Convert.ToDateTime(s.DateTime).ToString(dateFormat1, CultureInfo.CreateSpecificCulture(culture1));
                //    lst.RetailerName = s.Retailer_MSTR.RetailerName;
                //    lst.Invoice_Value = s.TotalDemand;
                //    lst.Place_Of_Supply = "10-Bihar";
                //    lst.Reverse_Charge = "N";
                //    lst.Invoice_Type = "Regular";
                //    lst.E_Commerce_GSTIN = "";
                //    lst.Rate = 0;
                //    lst.Taxable_Value = s.TotalDemand;

                //    lst.Cess_Amount = 0;
                //    lst.DemandDate = s.DateTime;
                //    list_Milk.Add(lst);
                //}


                //var list_Milk = mainDemand.Select(s => new B2B_List
                //{
                //    //GSTIN_UIN_Of_Recipient = retail.Where(r => r.Id == s.RetailerId).FirstOrDefault().TinNo,
                //    GSTIN_UIN_Of_Recipient = s.Retailer_MSTR.TinNo,
                //    Invoice_Number = "M/",
                //    Invoice = s.InvoiceNo,
                //    Invoice_Date = s.DateTime==null?"": Convert.ToDateTime(s.DateTime).ToString(dateFormat1,CultureInfo.CreateSpecificCulture(culture1)),
                //    RetailerName = s.Retailer_MSTR.RetailerName,
                //    Invoice_Value = s.TotalDemand,
                //    // Invoice_Value = demandDetails_Milk.Where(r => r.MilkDemandId == s.Id).Sum(q => q.MorningDemand) + demandDetails_Milk.Where(r => r.MilkDemandId == s.Id).Sum(q => q.EveningDemand),
                //    Place_Of_Supply = "10-Bihar",
                //    Reverse_Charge = "N",
                //    Invoice_Type = "Regular",
                //    E_Commerce_GSTIN = "",
                //    Rate = 0,
                //    //  Taxable_Value = demandDetails_Milk.Where(r => r.MilkDemandId == s.Id).Sum(q => q.MorningDemand) + demandDetails_Milk.Where(r => r.MilkDemandId == s.Id).Sum(q => q.EveningDemand),
                //    Taxable_Value = s.TotalDemand,

                //    Cess_Amount = 0,
                //    DemandDate = s.DateTime
                //}).ToList();



                reportList = reportList.OrderBy(o => o.DemandDate).ToList();

                return reportList;
                //  return null;
            }
        }


        public ActionResult Gst_B2B_Details(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GST_ModelView model = new GST_ModelView();
                List<B2B_List> result = GetB2B_Result(dateFrom, dateTo);
                model.List_B2B = result;
                return PartialView(model);
            }
        }




        #region Exempted
        //public ActionResult ExportToExcel(int zoneId, string dateFrom, string dateTo)
        //{
        //    var gv = new GridView();
        //    gv.DataSource = GetB2B_Result(zoneId, dateFrom, dateTo);
        //    gv.DataBind();
        //    Response.ClearContent();
        //    Response.Buffer = true;
        //    Response.AddHeader("content-disposition", "attachment; filename=DemoExcel.xls");
        //    Response.ContentType = "application/ms-excel";

        //    //Response.AddHeader("content-disposition", "attachment;filename= EmployeeReport.xlsx");
        //    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        //    //Response.AddHeader("Content-Disposition", "attachment; filename=test.csv");
        //    //Response.ContentType = "text/csv";
        //    //Response.ContentEncoding = System.Text.Encoding.GetEncoding("utf-8");

        //    Response.Charset = "";
        //    StringWriter objStringWriter = new StringWriter();
        //    HtmlTextWriter objHtmlTextWriter = new HtmlTextWriter(objStringWriter);
        //    gv.RenderControl(objHtmlTextWriter);
        //    Response.Output.Write(objStringWriter.ToString());
        //    Response.Flush();
        //    Response.End();
        //    return View("Gst_B2B_Details");
        //}

        //public ActionResult ExportToExcel(int zoneId, string dateFrom, string dateTo)
        //{
        //    String constring = ConfigurationManager.ConnectionStrings["sinhamarketingEntities"].ConnectionString;
        //    SqlConnection con = new SqlConnection(constring);
        //    string query = GetB2B_Result(zoneId, dateFrom, dateTo).ToString();
        //    DataTable dt = new DataTable();
        //    dt.TableName = "Users_MSTR";
        //    con.Open();
        //    SqlDataAdapter da = new SqlDataAdapter(query, con);
        //    da.Fill(dt);
        //    con.Close();
        //    // var dt = GetB2B_Result(zoneId, dateFrom, dateTo);



        //    using (XLWorkbook wb = new XLWorkbook())
        //    {
        //        //var gv = new GridView();
        //        //gv.DataSource = GetB2B_Result(zoneId, dateFrom, dateTo);
        //        //gv.DataBind();
        //        wb.Worksheets.Add(dt);
        //       // wb.Worksheets.Add(gv);
        //        wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //        wb.Style.Font.Bold = true;

        //        Response.Clear();
        //        Response.Buffer = true;
        //        Response.Charset = "";
        //        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //        Response.AddHeader("content-disposition", "attachment;filename= EmployeeReport.xlsx");

        //        using (MemoryStream MyMemoryStream = new MemoryStream())
        //        {
        //            wb.SaveAs(MyMemoryStream);
        //            MyMemoryStream.WriteTo(Response.OutputStream);
        //            Response.Flush();
        //            Response.End();
        //        }
        //    }

        //    return RedirectToAction("Index", "ExportData");
        //}

        #endregion
        #endregion


        #region NEW REPORT FOR GST 2025-26
        public ActionResult Gstr_1()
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

        public ActionResult Gstr_1_Details(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GST_ModelView model = new GST_ModelView();
                List<B2B_List> result = Get_Gstr1_Result(dateFrom, dateTo);
                model.List_B2B = result;
                return PartialView(model);
            }
        }


        private List<B2B_List> Get_Gstr1_Result(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var culture1 = "en-gb";
                string dateFormat1 = "dd-MMM-yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                var retail = db.Retailer_MSTR.Where(r => r.AreaId == area && r.TinNo != null).ToList();
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var invStr = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.ProductInvoice).FirstOrDefault();

                var demandDetails = db.ProductDemandDetails.Where(row =>
                                                  row.ProductDemand.Retailer_MSTR.TinNo != null
                                                 && row.ProductDemand.AreaId == area
                                             // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                             && row.ProductDemand.DateTime >= DateFrom
                                             && row.ProductDemand.DateTime <= DateTo
                                             && (row.Demand!=null||row.Demand!=0)
                                            ).ToList();



                //.GroupBy(g => new { g.VatPercentage, g.ProductDemand.InvoiceNo })
                var reportList = demandDetails.GroupBy(g => new { g.ProductDemandId, g.ProductId }).Select(s => new B2B_List
                {
                    GSTIN_UIN_Of_Recipient = retail.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().TinNo,
                    Invoice_Number = s.FirstOrDefault().ProductDemand.InvoicePrefix,
                    Invoice = s.FirstOrDefault().ProductDemand.InvoiceNo,
                    Invoice_Date = Convert.ToDateTime(s.FirstOrDefault().ProductDemand.DateTime).ToString(dateFormat1, CultureInfo.CreateSpecificCulture(culture1)),
                    Invoice_Value = demandDetails.Where(r => r.ProductDemandId == s.Key.ProductDemandId).Sum(q => q.Amount) + demandDetails.Where(r => r.ProductDemandId == s.Key.ProductDemandId).Sum(q => q.Vat),
                    RetailerName = retail.Where(r => r.Id == s.FirstOrDefault().ProductDemand.RetailerId).FirstOrDefault().RetailerName,
                    HSN_Code = s.FirstOrDefault().Product_MSTR.Hsn_Code,
                    Quantity = s.Sum(q => q.Demand),
                    Rate = s.FirstOrDefault().VatPercentage,
                    Taxable_Value = s.Where(r => r.VatPercentage == s.FirstOrDefault().VatPercentage).Sum(o => o.Amount),
                    CGST = s.Sum(o => o.Vat) / 2,
                    SGST = s.Sum(o => o.Vat) / 2,
                    IGST = 0,
                    TotalTax = s.Sum(o => o.Vat),
                    DemandDate = s.FirstOrDefault().ProductDemand.DateTime

                }).ToList();

                var demandDetails_Milk = db.MilkDemandDetails.Where(row =>
                      row.MilkDemand.Retailer_MSTR.TinNo != null
                                             && row.MilkDemand.AreaId == area
                                             && row.MorningDemand + row.EveningDemand > 0
                                           // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                           && row.MilkDemand.DateTime >= DateFrom
                                           && row.MilkDemand.DateTime <= DateTo
                                           );

                //var mainDemand = db.MilkDemands.Where(row =>
                //       row.Retailer_MSTR.TinNo != null
                //                            && row.AreaId == area
                //                           // && row.Retailer_MSTR.ZoneCode == zoneId
                //                           && row.DateTime >= DateFrom
                //                           && row.DateTime <= DateTo

                //                           );

                //List<B2B_List> list_Milk = new List<B2B_List>();
                //foreach (var s in mainDemand)
                //{
                //    B2B_List lst = new B2B_List();
                //    lst.GSTIN_UIN_Of_Recipient = s.Retailer_MSTR.TinNo;
                //    lst.Invoice_Number = "M/";
                //    lst.Invoice = s.InvoiceNo;
                //    lst.Invoice_Date = s.DateTime == null ? "" : Convert.ToDateTime(s.DateTime).ToString(dateFormat1, CultureInfo.CreateSpecificCulture(culture1));
                //    lst.RetailerName = s.Retailer_MSTR.RetailerName;
                //    lst.Invoice_Value = s.TotalDemand;
                //    lst.Place_Of_Supply = "10-Bihar";
                //    lst.Reverse_Charge = "N";
                //    lst.Invoice_Type = "Regular";
                //    lst.E_Commerce_GSTIN = "";
                //    lst.Rate = 0;
                //    lst.Taxable_Value = s.TotalDemand;

                //    lst.Cess_Amount = 0;
                //    lst.DemandDate = s.DateTime;
                //    list_Milk.Add(lst);
                //}


                var list_Milk = demandDetails_Milk.GroupBy(g => new { g.MilkDemandId, g.MilkTypeId }).AsEnumerable().Select(s => new B2B_List
                {
                    //GSTIN_UIN_Of_Recipient = retail.Where(r => r.Id == s.RetailerId).FirstOrDefault().TinNo,
                    GSTIN_UIN_Of_Recipient = s.FirstOrDefault().MilkDemand.Retailer_MSTR.TinNo,
                    Invoice_Number = "M/",
                    Invoice = s.FirstOrDefault().MilkDemand.InvoiceNo,
                    Invoice_Date = s.FirstOrDefault().MilkDemand.DateTime == null ? "" : Convert.ToDateTime(s.FirstOrDefault().MilkDemand.DateTime).ToString(dateFormat1, CultureInfo.CreateSpecificCulture(culture1)),
                    RetailerName = s.FirstOrDefault().MilkDemand.Retailer_MSTR.RetailerName,
                    Invoice_Value = s.FirstOrDefault().MilkDemand.TotalDemand,
                    HSN_Code = s.FirstOrDefault().MilkType_MSTR.Hsn_Code,
                    Rate = 0,

                    Quantity = s.Sum(q => q.MorningDemand) + s.Sum(q => q.EveningDemand),
                    Taxable_Value = (s.Sum(q => q.MorningDemand) + s.Sum(q => q.EveningDemand)) * s.FirstOrDefault().Rate,
                    CGST = 0,
                    SGST = 0,
                    IGST = 0,
                    TotalTax = 0,
                    DemandDate = s.FirstOrDefault().MilkDemand.DateTime
                }).ToList();

                reportList = reportList.Concat(list_Milk).ToList();

                reportList = reportList.OrderBy(o => o.DemandDate).ToList();

                return reportList;
                //  return null;
            }
        }

        #endregion

        #region B2C Small
        public ActionResult Gst_B2C()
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

        private List<B2C_List> GetB2C_Result(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                // var retail = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zoneId && r.IsActive == true).Take(2).ToList();
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));



                var demandDetails = db.ProductDemandDetails.Where(

                    r =>
                        r.ProductDemand.Retailer_MSTR.TinNo == null
                           && r.ProductDemand.AreaId == area
                        && r.ProductDemand.DateTime >= DateFrom
                        && r.ProductDemand.DateTime <= DateTo
                    );

                var reportList = demandDetails.GroupBy(g => new { g.VatPercentage }).Select(s => new B2C_List
                {
                    Type = "OE",
                    Place_Of_Supply = "10-Bihar",
                    Rate = s.Key.VatPercentage,
                    Taxable_Value = s.Where(r => r.VatPercentage == s.Key.VatPercentage).Sum(o => o.Amount),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = ""
                }).ToList();

                var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(row =>
                                                     row.MilkDemand.AreaId == area
                                                     && row.MilkDemand.Retailer_MSTR.TinNo == null
                                                  //&& row.MilkDemand.FyId == fYear
                                                  // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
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
                                        GrossValue = (q.morning + q.evening) * q.Rate,

                                    }).ToList();



                List<B2C_List> B2C_List_list1 = new List<B2C_List>();
                B2C_List_list1.Add(new B2C_List
                {
                    Type = "OE",
                    Place_Of_Supply = "10-Bihar",
                    Rate = 0,
                    Taxable_Value = getNonTaxMilk.Sum(s => s.GrossValue),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = ""
                });

                reportList = reportList.Concat(B2C_List_list1).ToList();

                var finalReport = reportList.GroupBy(g => g.Rate).Select(s => new B2C_List
                {
                    Type = "OE",
                    Place_Of_Supply = "10-Bihar",
                    Rate = s.Key,
                    Taxable_Value = s.Sum(q => q.Taxable_Value),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = ""
                }).ToList();

                return finalReport;
            }
        }


        public ActionResult Gst_B2C_Details(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GST_ModelView model = new GST_ModelView();
                List<B2C_List> result = GetB2C_Result(dateFrom, dateTo);
                model.List_B2C = result;
                return PartialView(model);
            }
        }
        #endregion

        #region HSN
        public ActionResult ConjugateHSNReport()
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

        public ActionResult ConjugateHSNReportDetails(string dateFrom, string dateTo)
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
                //  ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                //ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetVatALLProductDetail1(dateFrom, dateTo, area, fYear);

                List<ProductWithVat5> getvat5Product2 = GetVatALLProductDetail2(dateFrom, dateTo, area, fYear);

                List<NonTaxMilk> getNonTaxMilk = GetNonTaxMilk(dateFrom, dateTo, area, fYear);


                model.listProductWithVat5 = getvat5Product1.Concat(getvat5Product2).ToList();

                model.listNonTaxMilk = getNonTaxMilk;


                return View(model);
            }
        }

        private List<ProductWithVat5> GetVatALLProductDetail1(string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<ProductWithVat5> getvat5Product = new List<ProductWithVat5>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                               // && row.ProductDemand.FyId == fYear
                                               // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)).ToList();

                var vatType = p_Details.GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().VatPercentage;
                    var getProductVat5 = p_Details.Where(row => row.VatPercentage == tax).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ProductWithVat5
                                        {
                                            Hsn_Code = q.Select(s => s.Product_MSTR.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = tax == 0 ? 0 : q.Sum(s => s.Amount),
                                            VatValue = q.Sum(s => s.Vat),
                                            GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                            Quantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    // getvat5Product = getProductVat5;

                    getvat5Product = getProductVat5.Concat(getvat5Product).ToList();

                }
                return getvat5Product;
            }

        }

        private List<ProductWithVat5> GetVatALLProductDetail2(string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<ProductWithVat5> getvat5Product = new List<ProductWithVat5>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(row =>
                                                  row.IceCreamDemand.AreaId == area
                                               // && row.ProductDemand.FyId == fYear
                                               // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.IceCreamDemand.DateTime >= DateFrom)
                                               && (row.IceCreamDemand.DateTime <= DateTo)).ToList();

                var vatType = p_Details.GroupBy(g => g.GstPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().GstPercentage;
                    var getProductVat5 = p_Details.Where(row => row.GstPercentage == tax).GroupBy(g => g.IceProductId)
                                    .Select(q =>
                                        new ProductWithVat5
                                        {
                                            Hsn_Code = q.Select(s => s.IceCreamProduct.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                            PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = tax == 0 ? 0 : q.Sum(s => s.Amount),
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

        private List<NonTaxMilk> GetNonTaxMilk(string dateFrom, string dateTo, int area, int fYear)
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
                                     // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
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
                                            // SaleValue = 0,
                                            VatValue = 0,
                                            GrossValue = (q.morning + q.evening) * q.Rate,
                                            Quantity = (q.morning + q.evening)
                                        }).ToList();

                    scope.Complete();
                    return getNonTaxMilk;
                }
            }

        }
        #endregion

        #region B2B Product HSN
        public ActionResult B2BproductHSNReport()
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

        public ActionResult B2BproductHSNReportDetails(string dateFrom, string dateTo)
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
                //  ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                //ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetB2BProductDetail1(dateFrom, dateTo, area, fYear);

                model.listProductWithVat5 = getvat5Product1.ToList();


                return View(model);
            }
        }

        private List<ProductWithVat5> GetB2BProductDetail1(string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<ProductWithVat5> getvat5Product = new List<ProductWithVat5>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                  && row.ProductDemand.Retailer_MSTR.TinNo != null && row.ProductDemand.Retailer_MSTR.TinNo.Length == 15
                                               // && row.ProductDemand.FyId == fYear
                                               // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)).ToList();

                var vatType = p_Details.GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().VatPercentage;
                    var getProductVat5 = p_Details.Where(row => row.VatPercentage == tax).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ProductWithVat5
                                        {
                                            Hsn_Code = q.Select(s => s.Product_MSTR.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = tax == 0 ? 0 : q.Sum(s => s.Amount),
                                            VatValue = q.Sum(s => s.Vat),
                                            GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                            Quantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    // getvat5Product = getProductVat5;

                    getvat5Product = getProductVat5.Concat(getvat5Product).ToList();

                }
                return getvat5Product;
            }

        }
        #endregion

        #region B2C Product HSN
        public ActionResult B2CproductHSNReport()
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

        public ActionResult B2CproductHSNReportDetails(string dateFrom, string dateTo)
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
                //  ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                //ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<ProductWithVat5> getvat5Product1 = GetB2CProductDetail1(dateFrom, dateTo, area, fYear);

                model.listProductWithVat5 = getvat5Product1.ToList();


                return View(model);
            }
        }

        private List<ProductWithVat5> GetB2CProductDetail1(string dateFrom, string dateTo, int area, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            List<ProductWithVat5> getvat5Product = new List<ProductWithVat5>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var p_Details = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                  row.ProductDemand.AreaId == area
                                                  && row.ProductDemand.Retailer_MSTR.TinNo == null
                                               // && row.ProductDemand.FyId == fYear
                                               // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)).ToList();

                var p_Details1 = db.ProductDemandDetails.Include("ProductDemand").Include("Product_MSTR").Where(row =>
                                                 row.ProductDemand.AreaId == area
                                                 && row.ProductDemand.Retailer_MSTR.TinNo.Length != 15
                                              // && row.ProductDemand.FyId == fYear
                                              // && row.ProductDemand.Retailer_MSTR.ZoneCode == zoneId
                                              && (row.ProductDemand.DateTime >= DateFrom)
                                              && (row.ProductDemand.DateTime <= DateTo)).ToList();

                p_Details = p_Details.Concat(p_Details1).ToList();

                var vatType = p_Details.GroupBy(g => g.VatPercentage).ToList();

                foreach (var item in vatType)
                {

                    var tax = item.FirstOrDefault().VatPercentage;
                    var getProductVat5 = p_Details.Where(row => row.VatPercentage == tax).GroupBy(g => g.ProductId)
                                    .Select(q =>
                                        new ProductWithVat5
                                        {
                                            Hsn_Code = q.Select(s => s.Product_MSTR.Hsn_Code).FirstOrDefault(),
                                            VatPercentage = tax,
                                            ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                            PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                            UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                            SaleValue = tax == 0 ? 0 : q.Sum(s => s.Amount),
                                            VatValue = q.Sum(s => s.Vat),
                                            GrossValue = q.Sum(s => s.Amount) + q.Sum(s => s.Vat),
                                            Quantity = q.Sum(s => s.Demand)
                                        }).ToList();

                    // getvat5Product = getProductVat5;

                    getvat5Product = getProductVat5.Concat(getvat5Product).ToList();

                }
                return getvat5Product;
            }

        }
        #endregion

        #region B2B Product HSN
        public ActionResult B2BmilkHSNReport()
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

        public ActionResult B2BmilkHSNReportDetails(string dateFrom, string dateTo)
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
                //  ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                //ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<NonTaxMilk> getNonTaxMilk = GetB2BMilk(dateFrom, dateTo, area, fYear);

                model.listNonTaxMilk = getNonTaxMilk.ToList();


                return View(model);
            }
        }

        private List<NonTaxMilk> GetB2BMilk(string dateFrom, string dateTo, int area, int fYear)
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
                                        row.MilkDemand.AreaId == area && row.MilkDemand.Retailer_MSTR.TinNo != null && row.MilkDemand.Retailer_MSTR.TinNo.Length == 15
                                     //&& row.MilkDemand.FyId == fYear
                                     // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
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
                                            // SaleValue = 0,
                                            VatValue = 0,
                                            GrossValue = (q.morning + q.evening) * q.Rate,
                                            Quantity = (q.morning + q.evening)
                                        }).ToList();

                    scope.Complete();
                    return getNonTaxMilk;
                }
            }

        }
        #endregion

        #region B2B Product HSN
        public ActionResult B2CmilkHSNReport()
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

        public ActionResult B2CmilkHSNReportDetails(string dateFrom, string dateTo)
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
                //  ViewBag.Zone = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Zone).FirstOrDefault();
                //ViewBag.Area = db.Zone_MSTR.Where(r => r.Id == zoneId).Select(s => s.Area).FirstOrDefault();
                ConjugateSalesModelView model = new ConjugateSalesModelView();

                List<NonTaxMilk> getNonTaxMilk = GetB2CMilk(dateFrom, dateTo, area, fYear);

                model.listNonTaxMilk = getNonTaxMilk.ToList();


                return View(model);
            }
        }

        private List<NonTaxMilk> GetB2CMilk(string dateFrom, string dateTo, int area, int fYear)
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
                                        row.MilkDemand.AreaId == area && row.MilkDemand.Retailer_MSTR.TinNo == null
                                     //&& row.MilkDemand.FyId == fYear
                                     // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                     && (row.MilkDemand.DateTime >= DateFrom)
                                     && (row.MilkDemand.DateTime <= DateTo)).ToList();

                    var details1 = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(row =>
                                        row.MilkDemand.AreaId == area && row.MilkDemand.Retailer_MSTR.TinNo.Length != 15
                                     //&& row.MilkDemand.FyId == fYear
                                     // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                     && (row.MilkDemand.DateTime >= DateFrom)
                                     && (row.MilkDemand.DateTime <= DateTo)).ToList();
                    details = details.Concat(details1).ToList();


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
                                            // SaleValue = 0,
                                            VatValue = 0,
                                            GrossValue = (q.morning + q.evening) * q.Rate,
                                            Quantity = (q.morning + q.evening)
                                        }).ToList();

                    scope.Complete();
                    return getNonTaxMilk;
                }
            }

        }
        #endregion



        #region FIRST BILL LAST BILL

        public ActionResult Get_BillNo()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                return View();
            }
        }
        public ActionResult BillNo(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GST_ModelView model = new GST_ModelView();
                List<BillNumber> list = new List<BillNumber>();

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var zone = db.Zone_MSTR.Where(r => r.AreaId == area).ToList();

                var frstPro = db.ProductDemands.Where(r => r.DateTime == DateFrom && r.AreaId == area).GroupBy(g => g.Retailer_MSTR.ZoneCode).ToList();
                var lstPro = db.ProductDemands.Where(r => r.DateTime == DateTo && r.AreaId == area).GroupBy(g => g.Retailer_MSTR.ZoneCode).ToList();
                var frstMlk = db.MilkDemands.Where(r => r.DateTime == DateFrom && r.AreaId == area).GroupBy(g => g.Retailer_MSTR.ZoneCode).ToList();
                var lstMlk = db.MilkDemands.Where(r => r.DateTime == DateTo && r.AreaId == area).GroupBy(g => g.Retailer_MSTR.ZoneCode).ToList();

                foreach (var item in zone)
                {
                    BillNumber num = new BillNumber();
                    num.ZoneName = item.Zone;
                    num.FirstDate = dateFrom;
                    num.LastDate = dateTo;
                    if (frstPro.Where(r => r.Key == item.Id).Count() > 0)
                    {
                        num.FirstBillNo_Pro = "PG/" + Convert.ToString(frstPro.Where(r => r.Key == item.Id).FirstOrDefault().Select(s => s.InvoiceNo).FirstOrDefault());
                    }
                    if (lstPro.Where(r => r.Key == item.Id).Count() > 0)
                    {
                        num.LastBillNo_Pro = "PG/" + Convert.ToString(lstPro.Where(r => r.Key == item.Id).FirstOrDefault().OrderByDescending(o => o.Id).Select(s => s.InvoiceNo).FirstOrDefault());
                    }
                    if (frstMlk.Where(r => r.Key == item.Id).Count() > 0)
                    {
                        num.FirstBillNo_Mlk = "M/" + Convert.ToString(frstMlk.Where(r => r.Key == item.Id).FirstOrDefault().Select(s => s.InvoiceNo).FirstOrDefault());
                    }
                    if (lstMlk.Where(r => r.Key == item.Id).Count() > 0)
                    {
                        num.LastBillNo_Mlk = "M/" + Convert.ToString(lstMlk.Where(r => r.Key == item.Id).FirstOrDefault().OrderByDescending(o => o.Id).Select(s => s.InvoiceNo).FirstOrDefault());
                    }
                    list.Add(num);
                }

                model.billNumber = list;
                return View(model);
            }
        }
        #endregion

        #region Register NonRegister
        public ActionResult Gst_B2C_Register()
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

        private List<B2C_List> GetB2C_Result_Register(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int area = Convert.ToInt32(Session["areaid"]);
                // var retail = db.Retailer_MSTR.Where(r => r.AreaId == area && r.ZoneCode == zoneId && r.IsActive == true).Take(2).ToList();
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                #region NON REGISTER

                var demandDetails = db.ProductDemandDetails.Where(

                    r =>
                        r.ProductDemand.Retailer_MSTR.TinNo == null
                           && r.ProductDemand.AreaId == area
                           && r.VatPercentage == 0
                        && r.ProductDemand.DateTime >= DateFrom
                        && r.ProductDemand.DateTime <= DateTo
                    );

                var reportList = demandDetails.GroupBy(g => new { g.VatPercentage }).Select(s => new B2C_List
                {
                    Type = "Non Register",
                    Place_Of_Supply = "10-Bihar",
                    Rate = s.Key.VatPercentage,
                    Taxable_Value = s.Sum(o => o.Amount),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = "Non"
                }).ToList();

                //var demandDetails_Milk = db.MilkDemandDetails.Where(
                //    r =>
                //         r.MilkDemand.Retailer_MSTR.TinNo == null
                //           && r.MilkDemand.AreaId == area
                //        && r.MilkDemand.DateTime >= DateFrom
                //        && r.MilkDemand.DateTime <= DateTo
                //    );
                var details = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(row =>
                                                row.MilkDemand.AreaId == area
                                                && row.MilkDemand.Retailer_MSTR.TinNo == null
                                             //&& row.MilkDemand.FyId == fYear
                                             // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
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
                                        GrossValue = (q.morning + q.evening) * q.Rate,

                                    }).ToList();



                List<B2C_List> B2C_List_list1 = new List<B2C_List>();
                B2C_List_list1.Add(new B2C_List
                {
                    Type = "Non Register",
                    Place_Of_Supply = "10-Bihar",
                    Rate = 0,
                    Taxable_Value = getNonTaxMilk.Sum(s => s.GrossValue),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = "Non"
                });



                #endregion

                #region REGISTER
                var demandDetails1 = db.ProductDemandDetails.Where(

         r =>
             r.ProductDemand.Retailer_MSTR.TinNo != null
                && r.ProductDemand.AreaId == area
                  && r.VatPercentage == 0
             && r.ProductDemand.DateTime >= DateFrom
             && r.ProductDemand.DateTime <= DateTo
         );

                var reportList1 = demandDetails1.GroupBy(g => new { g.VatPercentage }).Select(s => new B2C_List
                {
                    Type = "Register",
                    Place_Of_Supply = "10-Bihar",
                    Rate = s.Key.VatPercentage,
                    Taxable_Value = s.Sum(o => o.Amount),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = "Register"
                }).ToList();

                var details1 = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_MSTR").Where(row =>
                                              row.MilkDemand.AreaId == area
                                              && row.MilkDemand.Retailer_MSTR.TinNo != null
                                           //&& row.MilkDemand.FyId == fYear
                                           // && row.MilkDemand.Retailer_MSTR.ZoneCode == zoneId
                                           && (row.MilkDemand.DateTime >= DateFrom)
                                           && (row.MilkDemand.DateTime <= DateTo)).ToList();


                var getNonTaxMilk2 = details1.GroupBy(g => g.MilkTypeId)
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



                var getNonTaxMilk3 = getNonTaxMilk2
                                .Select(q =>
                                    new NonTaxMilk
                                    {
                                        GrossValue = (q.morning + q.evening) * q.Rate,

                                    }).ToList();


                List<B2C_List> B2C_List_list2 = new List<B2C_List>();
                B2C_List_list2.Add(new B2C_List
                {
                    Type = "Register",
                    Place_Of_Supply = "10-Bihar",
                    Rate = 0,
                    Taxable_Value = getNonTaxMilk3.Sum(s => s.GrossValue),
                    Cess_Amount = 0,
                    E_Commerce_GSTIN = "Register"
                });
                #endregion

                reportList = reportList.Concat(B2C_List_list1).Concat(reportList1).Concat(B2C_List_list2).ToList();

                var finalReport = reportList.GroupBy(g => g.E_Commerce_GSTIN).Select(s => new B2C_List
                {
                    Type = s.FirstOrDefault().Type,
                    //Place_Of_Supply = "10-Bihar",
                    Rate = s.FirstOrDefault().Rate,
                    Taxable_Value = s.Sum(q => q.Taxable_Value),
                    //Cess_Amount = 0,
                    //E_Commerce_GSTIN = ""
                }).ToList();

                return finalReport;
            }
        }


        public ActionResult Gst_B2C_Details_Register(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                GST_ModelView model = new GST_ModelView();
                List<B2C_List> result = GetB2C_Result_Register(dateFrom, dateTo);
                model.List_B2C = result;
                return PartialView(model);
            }
        }
        #endregion


        #region E INVOICING SYSTEM
        public ActionResult E_Invoice()
        {
            return View();
        }

        public ActionResult E_InvoiceDetails(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                var dtfrm = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dtto = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var preSetInvo = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.ProductInvoice).FirstOrDefault();

                List<E_Invoicing> listInvoice = new List<E_Invoicing>();
                var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.AreaId == areaId && r.VatPercentage != 0 && r.ProductDemand.Retailer_MSTR.TinNo != null && r.ProductDemand.DateTime >= dtfrm && r.ProductDemand.DateTime <= dtto).ToList();

                var slno = 0;
                long retId = 0;

                foreach (var item in demandDetails)
                {
                    if (retId != item.ProductDemand.RetailerId)
                    {
                        retId = item.ProductDemand.RetailerId;
                        slno = 0;
                    }
                    E_Invoicing lst = new E_Invoicing();
                    lst.SupplyTypeCode = "B2B";
                    lst.IgstOnIntra = "No";
                    //==================Document Details==============
                    lst.DocumentType = "Tax Invoice";
                    lst.DocumentNumber = preSetInvo + item.ProductDemand.InvoiceNo;
                    lst.DocumentDate = item.ProductDemand.Date;

                    //======================Buyer DETAILS===================
                    lst.BuyerGstin = item.ProductDemand.Retailer_MSTR.TinNo;
                    lst.BuyerLegalName = item.ProductDemand.Retailer_MSTR.RetailerName;
                    //lst.BuyerTradeName=item.
                    lst.BuyerPosName = "BIHAR";
                    lst.BuyerAdd = item.ProductDemand.Retailer_MSTR.Address;
                    lst.BuyerLocation = "Bihar";
                    //lst.BuyerPincode=
                    lst.BuyerState = "BIHAR";
                    lst.BuyerPhNo = item.ProductDemand.Retailer_MSTR.MobileNo;
                    lst.BuyerEmailId = "";

                    //==================Product Details=============
                    lst.SerialNo = slno + 1;
                    slno++;
                    lst.ProductDescription = item.Product_MSTR.BasicProduct_MSTR.ProductName + " " + item.Product_MSTR.PackSize;
                    lst.HsnCode = item.Product_MSTR.Hsn_Code;
                    lst.Quantity = item.Demand;
                    lst.Unit = item.Product_MSTR.PackUnit_MSTR.Description;
                    lst.UnitPrice = item.Rate;
                    lst.GrossAmount = item.Amount;
                    lst.TaxableValue = item.Amount;
                    lst.GST_Rate = item.VatPercentage;
                    lst.Sgst_Amt = item.Vat / 2;
                    lst.Cgst_Amt = item.Vat / 2;
                    lst.ItemTotal = item.Amount + item.Vat;

                    //===============VALUE DETAILS==========================
                    var totDemand = demandDetails.Where(r => r.ProductDemandId == item.ProductDemandId).ToList();
                    lst.Total_Taxable_Value = totDemand.Where(r => r.VatPercentage != 0).Sum(s => s.Amount);
                    lst.Sgst_Amt_val = totDemand.Where(r => r.VatPercentage != 0).Sum(s => s.Vat) / 2;
                    lst.Cgst_Amt_val = totDemand.Where(r => r.VatPercentage != 0).Sum(s => s.Vat) / 2;
                    lst.Total_Invoice_val = lst.Total_Taxable_Value + lst.Sgst_Amt_val + lst.Cgst_Amt_val;

                    listInvoice.Add(lst);

                }
                return View(listInvoice);
            }
        }
        #endregion

    }
}
