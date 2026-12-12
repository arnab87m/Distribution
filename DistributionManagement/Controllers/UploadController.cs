using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Data.Entity.Validation;
using LinqToExcel.Domain;
using Remotion.Data.Linq;
using System.Globalization;
using System.Transactions;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System.IO;

namespace DistributionManagement.Controllers
{
    [SessionExpire]
    public class UploadController : Controller
    {
        //
        // GET: /Upload/

        #region MILK DEMAND UPLOAD
        public ActionResult UploadMilkDemand(string Msg, string Err)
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
        public ActionResult ReadMilkExcel()
        {
            try
            {
                HttpPostedFileBase hpf = this.Request.Files[0];
                ImportExcelXLSMilk(hpf);
                return RedirectToAction("UploadMilkDemand", "Upload", new { Msg = "Milk Demand Excel Upload Successfully...." });
            }
            catch { return RedirectToAction("UploadMilkDemand", "Upload", new { Err = "Milk Demand Excel Upload Failed...." }); }
            //catch (DbEntityValidationException e)
            //{
            //    foreach (var eve in e.EntityValidationErrors)
            //    {
            //        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
            //        eve.Entry.Entity.GetType().Name, eve.Entry.State);
            //        foreach (var ve in eve.ValidationErrors)
            //        {
            //            Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

            //        }
            //    }
            //    throw;
            //    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
            //    return RedirectToAction("ShowAllUser", new { Err = "User details  not  saved successfully.." });

            //}
        }
        public void ImportExcelXLSMilk(HttpPostedFileBase file)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                int AreaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                string sheetname = string.Empty;

                var fileName = System.IO.Path.GetFileName(file.FileName);

                var path = System.IO.Path.Combine(Server.MapPath("~/App_Data/"), fileName);

                file.SaveAs(path);
                var excel = new LinqToExcel.ExcelQueryFactory(path);
                excel.DatabaseEngine = DatabaseEngine.Ace;
                var worksheetNames = excel.GetWorksheetNames();
                foreach (var worksheetName in worksheetNames)
                {
                    sheetname = worksheetName;
                    break;
                }

                var datalist = (from c in excel.Worksheet<MilkDemandExcelModelView>(sheetname) select c).ToList();
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        long retailerCode = 0;
                        var trip = db.Trip_MSTR.Where(r => r.AreaId == AreaId).ToList();
                        var bank = db.Bank_MSTR.Where(r => r.AreaId == AreaId).ToList();
                        var milkType = db.MilkType_MSTR.Where(r => r.AreaId == AreaId).ToList();
                        var MilkRate = db.MilkSalesRate_MSTR.Where(r => r.AreaId == AreaId).ToList();
                        long milkDemandId = 0;
                        decimal? totalDemand = 0;
                        decimal? deposite = 0;
                        long TripID = 0;
                        // decimal? opening = 0;

                        foreach (var data in datalist)
                        {
                            var TripTrim = data.Trip.Trim();
                            var tripId = trip.Where(r => r.TripId == TripTrim).Select(s => s.Id).FirstOrDefault();



                            var retailerDetails = db.Retailer_MSTR.Where(r => r.RetailerCode == data.RetailerCode).FirstOrDefault();
                            if (retailerDetails == null) { break; }
                            var retailerId = retailerDetails.Id;

                            var datetime = DateTime.ParseExact(data.DemandDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                            var chkDuplicate = db.MilkDemands.Where(r => r.RetailerId == retailerId && r.Trip == tripId && r.DateTime == datetime).Count();
                            if (chkDuplicate > 0)
                            {
                                ViewBag.focus = 1;
                                ViewBag.Error = "The Retailer" + " " + "Has Already Issues Demand In This Trip ";
                                ModelState.AddModelError("", "Unable to save changes.Trere are lots of duplicate entry in the Sheet. Try again, and if the problem persists see your system administrator.");
                            }
                            var zoneId = retailerDetails.ZoneCode;
                            var openingBalance = retailerDetails.ClosingBalance == null ? 0 : retailerDetails.ClosingBalance;
                            var transactionBy = bank.Where(r => r.Name.ToLower().Trim() == data.BankName.ToLower().Trim()).Select(s => s.Id).FirstOrDefault() == 0 ? bank.Where(r => r.Name.ToLower().Trim() == "CASH").Select(s => s.Id).FirstOrDefault() : bank.Where(r => r.Name.ToLower().Trim() == data.BankName.ToLower().Trim()).Select(s => s.Id).FirstOrDefault();

                            var milkTypeId = milkType.Where(r => r.MilkType == data.MilkType).Select(s => s.Id).FirstOrDefault();
                            var milkRate = MilkRate.Where(r => r.ZoneCode == zoneId && r.MilkCode == milkTypeId).Select(s => s.RetailerPrice).FirstOrDefault();
                            if (retailerCode != retailerId)
                            {
                                if (tripId == 0)
                                {
                                    retailerCode = retailerId;
                                    TripID = tripId;
                                    continue;
                                }


                                totalDemand = 0;
                                var milkDemand = new MilkDemand();
                                milkDemand.RetailerId = retailerId;
                                milkDemand.OpeningBalance = openingBalance;
                                milkDemand.ClosingBalance = 0;
                                milkDemand.Trip = tripId;
                                milkDemand.MrNo = data.MrNo;
                                milkDemand.Deposite = data.Deposite;
                                milkDemand.TotalDemand = 0;
                                milkDemand.CreatedBy = userId;
                                milkDemand.CreatedOn = DateTime.Now;
                                milkDemand.Date = data.DemandDt;
                                milkDemand.DateTime = datetime;
                                milkDemand.BankId = transactionBy;
                                milkDemand.AreaId = AreaId;
                                milkDemand.FyId = fYear;
                                db.MilkDemands.Add(milkDemand);
                                retailerCode = retailerId;
                                TripID = tripId;
                                db.SaveChanges();
                                milkDemandId = milkDemand.Id;
                                deposite = data.Deposite;
                                if (data.MorningDemand != 0 || data.EveningDemand != 0)
                                {

                                    var milkDemandDetails = new MilkDemandDetail();
                                    milkDemandDetails.MilkDemandId = milkDemand.Id;
                                    milkDemandDetails.MilkTypeId = milkTypeId;
                                    milkDemandDetails.MorningDemand = data.MorningDemand;
                                    milkDemandDetails.EveningDemand = data.EveningDemand;
                                    milkDemandDetails.Rate = milkRate;
                                    milkDemandDetails.TripId = tripId;
                                    db.MilkDemandDetails.Add(milkDemandDetails);
                                    db.SaveChanges();
                                    totalDemand = (data.MorningDemand + data.EveningDemand) * milkRate;

                                }

                            }
                            else //if (TripID == tripId)
                            {
                                if ((data.MorningDemand != 0 || data.EveningDemand != 0) && TripID != 0)
                                {
                                    var milkDemandDetails = new MilkDemandDetail();
                                    milkDemandDetails.MilkDemandId = milkDemandId;
                                    milkDemandDetails.MilkTypeId = milkTypeId;
                                    milkDemandDetails.MorningDemand = data.MorningDemand;
                                    milkDemandDetails.EveningDemand = data.EveningDemand;
                                    milkDemandDetails.Rate = milkRate;
                                    milkDemandDetails.TripId = TripID;
                                    db.MilkDemandDetails.Add(milkDemandDetails);
                                    db.SaveChanges();
                                    totalDemand = totalDemand + (data.MorningDemand + data.EveningDemand) * milkRate;
                                    // TripID = TripID;
                                }

                            }
                            //else
                            //{
                            //    if (data.MorningDemand != 0 && data.EveningDemand != 0)
                            //    {
                            //        totalDemand = 0;
                            //        var milkDemand = new MilkDemand();
                            //        milkDemand.RetailerId = retailerId;
                            //        milkDemand.OpeningBalance = openingBalance;
                            //        milkDemand.ClosingBalance = 0;
                            //        milkDemand.Trip = tripId;
                            //        milkDemand.MrNo = data.MrNo;
                            //        milkDemand.Deposite = data.Deposite;
                            //        milkDemand.TotalDemand = 0;
                            //        milkDemand.CreatedBy = userId;
                            //        milkDemand.CreatedOn = DateTime.Now;
                            //        milkDemand.Date = data.DemandDt;
                            //        milkDemand.DateTime = datetime;
                            //        milkDemand.BankId = transactionBy;
                            //        milkDemand.AreaId = AreaId;
                            //        milkDemand.FyId = fYear;
                            //        db.MilkDemands.Add(milkDemand);
                            //        retailerCode = retailerId;
                            //        TripID = tripId;
                            //        db.SaveChanges();
                            //        milkDemandId = milkDemand.Id;
                            //        deposite = data.Deposite;

                            //        var milkDemandDetails = new MilkDemandDetail();
                            //        milkDemandDetails.MilkDemandId = milkDemand.Id;
                            //        milkDemandDetails.MilkTypeId = milkTypeId;
                            //        milkDemandDetails.MorningDemand = data.MorningDemand;
                            //        milkDemandDetails.EveningDemand = data.EveningDemand;
                            //        milkDemandDetails.Rate = milkRate;
                            //        milkDemandDetails.TripId = tripId;
                            //        db.MilkDemandDetails.Add(milkDemandDetails);
                            //        db.SaveChanges();
                            //        totalDemand = (data.MorningDemand + data.EveningDemand) * milkRate;
                            //    }

                            //}
                            if (data.MorningDemand != 0 && data.EveningDemand != 0)
                            {
                                var mainData = db.MilkDemands.Where(r => r.Id == milkDemandId).FirstOrDefault();
                                if (mainData != null)
                                {
                                    mainData.TotalDemand = mainData.TotalDemand + totalDemand;
                                    mainData.ClosingBalance = (deposite + openingBalance) - totalDemand;
                                    retailerDetails.ClosingBalance = mainData.ClosingBalance;
                                    retailerDetails.ModifiedOn = DateTime.Now;
                                    //  db.Entry(mainData).State = EntityState.Modified;
                                    db.SaveChanges();
                                    totalDemand = 0;
                                }

                            }

                        }


                        scope.Complete();
                    }

                    catch (DbEntityValidationException e)
                    {
                        foreach (var eve in e.EntityValidationErrors)
                        {
                            scope.Dispose();
                            Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                            foreach (var ve in eve.ValidationErrors)
                            {
                                Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                            }
                        }
                        throw;
                        ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    }
                }
            }

        }


        public FileResult MilkDemandExport()
        {
            int AreaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";


            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                //Get the data representing the current grid state - page, sort and filter

                var retailerList = db.Retailer_MSTR.Where(r => r.AreaId == AreaId && r.IsActive == true).OrderBy(o => o.ZoneCode).ToList();
                var milkType = db.MilkType_MSTR.Where(r => r.AreaId == AreaId && r.IsActive == true).ToList();


                //Create new Excel workbook
                var workbook = new HSSFWorkbook();

                //Create new Excel sheet
                var sheet = workbook.CreateSheet();

                //(Optional) set the width of the columns
                sheet.SetColumnWidth(0, 50 * 106);
                sheet.SetColumnWidth(1, 50 * 106);
                sheet.SetColumnWidth(2, 50 * 106);
                sheet.SetColumnWidth(3, 50 * 86);
                sheet.SetColumnWidth(4, 50 * 106);
                sheet.SetColumnWidth(5, 50 * 86);
                sheet.SetColumnWidth(6, 50 * 86);
                sheet.SetColumnWidth(7, 50 * 86);
                sheet.SetColumnWidth(8, 50 * 86);
                sheet.SetColumnWidth(9, 50 * 86);
                sheet.SetColumnWidth(10, 50 * 86);
                sheet.SetColumnWidth(11, 50 * 86);

                //Create a header row



                // Create a font object and make it bold
                var HeaderCellStyle = workbook.CreateCellStyle();
                // HeaderCellStyle.BorderBottom = BorderStyle.THIN;
                HeaderCellStyle.Alignment = HorizontalAlignment.CENTER;
                var HeaderFont = workbook.CreateFont();
                HeaderFont.Boldweight = (short)FontBoldWeight.BOLD;
                HeaderCellStyle.SetFont(HeaderFont);



                //Create a header row
                var headerRow = sheet.CreateRow(0);
                // getting company details
                //  var companyDetail = db.Companies.Where(c => c.Id == companyid).FirstOrDefault();
                //Set the column names in the header row          
                int rowNumber = 0;


                //Set the column names in the header row

                var row11 = sheet.CreateRow(rowNumber++);
                var cell = row11.CreateCell(5);


                // Create a font object and make it bold
                var detailCellStyle = workbook.CreateCellStyle();
                //detailCellStyle.BorderBottom = BorderStyle.DOUBLE;
                //detailCellStyle.BorderTop = BorderStyle.THIN;
                var detailFont = workbook.CreateFont();
                detailFont.Boldweight = (short)FontBoldWeight.BOLD;
                // detailFont.FontHeight = 20;
                detailCellStyle.SetFont(detailFont);



                cell = headerRow.CreateCell(0);
                cell.SetCellValue("DemandDt");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(1);
                cell.SetCellValue("ZoneArea");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(2);
                cell.SetCellValue("RetailerCode");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(3);
                cell.SetCellValue("OpeningBalance");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(4);
                cell.SetCellValue("Deposite");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(5);
                cell.SetCellValue("Trip");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(6);
                cell.SetCellValue("BankName");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(7);
                cell.SetCellValue("MilkType");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(8);
                cell.SetCellValue("MorningDemand");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(9);
                cell.SetCellValue("EveningDemand");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(10);
                cell.SetCellValue("TotalAmount");
                cell.CellStyle = detailCellStyle;

                cell = headerRow.CreateCell(11);
                cell.SetCellValue("ClosingBalance");
                cell.CellStyle = detailCellStyle;

                sheet.CreateFreezePane(0, 1, 0, 1);



                //Populate the sheet with values from the grid data


                foreach (var product in retailerList)
                {
                    var Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    var retailerCode = product.RetailerCode;
                    var zoneName = product.Zone_MSTR.Area;
                    var openingBalance = product.ClosingBalance == null ? 0 : product.ClosingBalance;
                    int x = 0;
                    foreach (var item in milkType)
                    {
                        var milkName = item.MilkType;

                        //Set values for the cells
                        var row = sheet.CreateRow(rowNumber++);
                        row.CreateCell(0).SetCellValue(Date.ToString());
                        row.CreateCell(1).SetCellValue(zoneName.ToString());
                        row.CreateCell(2).SetCellValue(retailerCode.ToString());
                        row.CreateCell(3).SetCellValue(Math.Round((double)openingBalance, 2));
                        row.CreateCell(4).SetCellValue(0);
                        row.CreateCell(5).SetCellValue("");
                        row.CreateCell(6).SetCellValue("");
                        row.CreateCell(7).SetCellValue(milkName.ToString());
                        row.CreateCell(8).SetCellValue(0);
                        row.CreateCell(9).SetCellValue(0);
                        row.CreateCell(10).SetCellValue(0);
                        row.CreateCell(11).SetCellValue(0);


                    }
                    //Create a new row
                }
                var rowTotal = sheet.CreateRow(rowNumber++);



                var currencyCellStyle = workbook.CreateCellStyle();
                // Right-align currency values
                currencyCellStyle.Alignment = HorizontalAlignment.RIGHT;

                var detailFonts = workbook.CreateFont();
                detailFonts.Boldweight = (short)FontBoldWeight.BOLD;
                currencyCellStyle.SetFont(detailFonts);



                // Get / create the data format string
                var formatId = HSSFDataFormat.GetBuiltinFormat("#,##0.00");
                if (formatId == -1)
                {
                    var newDataFormat = workbook.CreateDataFormat();
                    currencyCellStyle.DataFormat = newDataFormat.GetFormat("#,##0.00");
                }
                else
                    currencyCellStyle.DataFormat = formatId;



                //Write the workbook to a memory stream
                MemoryStream output = new MemoryStream();
                workbook.Write(output);

                //Return the result to the end user

                return File(output.ToArray(),   //The binary data of the XLS file
                    "application/vnd.ms-excel", //MIME type of Excel files
                    "MilkDemand.xls");     //Suggested file name in the "Save as" dialog which will be displayed to the end user

            }
        }
        #endregion

        #region PRODUCT DEMAND UPLOAD
        public ActionResult UploadProductDemand(string Msg, string Err)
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
        public ActionResult ReadExcelProduct()
        {
            try
            {
                HttpPostedFileBase hpf = this.Request.Files[0];
                ImportExcelXLSProduct(hpf);
                return RedirectToAction("UploadProductDemand", "Upload", new { Msg = "Milk Demand Excel Upload Successfully...." });
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                return RedirectToAction("UploadProductDemand", "Upload", new { Err = msg + " " + "Milk Demand Excel Upload Failed...." });
            }
        }
        public void ImportExcelXLSProduct(HttpPostedFileBase file)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {


                List<ProductList> productList = new List<ProductList>();
                int AreaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                string sheetname = string.Empty;

                var fileName = System.IO.Path.GetFileName(file.FileName);

                var path = System.IO.Path.Combine(Server.MapPath("~/App_Data/"), fileName);

                file.SaveAs(path);
                var excel = new LinqToExcel.ExcelQueryFactory(path);
                excel.DatabaseEngine = DatabaseEngine.Ace;
                var worksheetNames = excel.GetWorksheetNames();
                foreach (var worksheetName in worksheetNames)
                {
                    sheetname = worksheetName;
                    break;
                }

                var datalist = (from c in excel.Worksheet<ProductDemandExcelModelView>(sheetname) select c).ToList();
                using (TransactionScope scope = new TransactionScope())
                {
                    long retailerCode = 0;
                    var trip = db.Trip_MSTR.Where(r => r.AreaId == AreaId).ToList();
                    var bank = db.Bank_MSTR.Where(r => r.AreaId == AreaId).ToList();
                    var productDatails = db.Product_MSTR.Where(r => r.AreaId == AreaId).ToList();
                    foreach (var item in productDatails)
                    {
                        productList.Add(new ProductList
                        {
                            Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            Rate = item.RetailerPriceB,
                            VatUnit = item.Vat,
                            ProductId = item.Id,
                            DSR = item.DsrPosition == null ? 10000 : item.DsrPosition
                        });
                    }
                    long productDemandId = 0;
                    decimal? totalProductDemand = 0;
                    decimal? totalVatDemand = 0;
                    decimal? deposite = 0;
                    long TripID = 0;

                    // decimal? opening = 0;
                    try
                    {
                        foreach (var data in datalist)
                        {
                            if (data.RetailerCode == null) { break; }
                            var tripId = trip.Where(r => r.TripId == data.Trip).Select(s => s.Id).FirstOrDefault();
                            var retailerDetails = db.Retailer_MSTR.Where(r => r.RetailerCode == data.RetailerCode).FirstOrDefault();
                            var retailerId = retailerDetails.Id;
                            var datetime = DateTime.ParseExact(data.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                            var chkDuplicate = db.ProductDemands.Where(r => r.RetailerId == retailerId && r.Trip == tripId && r.DateTime == datetime).Count();

                            var zoneId = retailerDetails.ZoneCode;
                            var openingBalance = retailerDetails.ClosingBalance;
                            var transactionBy = bank.Where(r => r.Name.ToLower().Trim() == data.BankName.ToLower().Trim()).Select(s => s.Id).FirstOrDefault();
                            var productDetails = productList.Where(r => r.Product == data.ProductName).FirstOrDefault();
                            var productId = productDetails.ProductId;
                            var vat = productDetails.VatUnit;
                            var productRate = productDetails.Rate;
                            if (retailerCode != retailerId)
                            {
                                if (chkDuplicate > 0)
                                {
                                    ViewBag.focus = 1;
                                    ViewBag.Error = "The Retailer" + " " + "Has Already Issues Demand In This Trip ";
                                    RedirectToAction("UploadProductDemand", "Upload", new { Err = "Milk Demand Excel Upload Failed...." });
                                }
                                totalProductDemand = 0;
                                totalVatDemand = 0;
                                var productDemand = new ProductDemand();
                                productDemand.RetailerId = retailerId;
                                productDemand.ClosingBalance = 0;
                                productDemand.Trip = tripId;
                                productDemand.MrNo = data.MrNo;
                                productDemand.Deposite = data.Deposite;
                                productDemand.TotalDemand = 0;
                                productDemand.Vat = 0;
                                productDemand.CreatedBy = userId;
                                productDemand.CreatedOn = DateTime.Now;
                                productDemand.Date = data.Date;
                                productDemand.DateTime = datetime;
                                productDemand.BankId = transactionBy;
                                productDemand.AreaId = AreaId;
                                productDemand.FyId = fYear;
                                db.ProductDemands.Add(productDemand);
                                retailerCode = retailerId;
                                TripID = tripId;
                                db.SaveChanges();
                                productDemandId = productDemand.Id;
                                deposite = data.Deposite;

                                var productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = productDemand.Id;
                                productDemandDetail.ProductId = productId;
                                productDemandDetail.Demand = data.Demand;
                                productDemandDetail.Vat = Math.Round(Convert.ToDecimal(((data.Demand * productRate) * vat) / 100), 2);
                                productDemandDetail.Rate = productRate;
                                productDemandDetail.Amount = data.Demand * productRate;
                                productDemandDetail.VatPercentage = vat;
                                productDemandDetail.TripId = tripId;


                                db.ProductDemandDetails.Add(productDemandDetail);
                                db.SaveChanges();
                                totalProductDemand = data.Demand * productRate;
                                totalVatDemand = Math.Round(Convert.ToDecimal(((data.Demand * productRate) * vat) / 100), 2);

                            }
                            else if (TripID == tripId)
                            {
                                var productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = productDemandId;
                                productDemandDetail.ProductId = productId;
                                productDemandDetail.Demand = data.Demand;
                                productDemandDetail.Vat = Math.Round(Convert.ToDecimal(((data.Demand * productRate) * vat) / 100), 2);
                                productDemandDetail.Rate = productRate;
                                productDemandDetail.Amount = data.Demand * productRate;
                                productDemandDetail.VatPercentage = vat;
                                productDemandDetail.TripId = tripId;
                                db.ProductDemandDetails.Add(productDemandDetail);
                                db.SaveChanges();
                                totalProductDemand = totalProductDemand + data.Demand * productRate;
                                totalVatDemand = totalVatDemand + Math.Round(Convert.ToDecimal(((data.Demand * productRate) * vat) / 100), 2);

                                TripID = tripId;

                            }
                            else
                            {
                                totalProductDemand = 0;
                                totalVatDemand = 0;
                                var productDemand = new ProductDemand();
                                productDemand.RetailerId = retailerId;
                                productDemand.ClosingBalance = 0;
                                productDemand.Trip = tripId;
                                productDemand.MrNo = data.MrNo;
                                productDemand.Deposite = data.Deposite;
                                productDemand.TotalDemand = 0;
                                productDemand.CreatedBy = userId;
                                productDemand.CreatedOn = DateTime.Now;
                                productDemand.Date = data.Date;
                                productDemand.DateTime = datetime;
                                productDemand.BankId = transactionBy;
                                productDemand.AreaId = AreaId;
                                productDemand.FyId = fYear;
                                db.ProductDemands.Add(productDemand);
                                retailerCode = retailerId;
                                TripID = tripId;
                                db.SaveChanges();
                                productDemandId = productDemand.Id;
                                deposite = data.Deposite;

                                var productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = productDemand.Id;
                                productDemandDetail.ProductId = productId;
                                productDemandDetail.Demand = data.Demand;
                                productDemandDetail.Vat = Math.Round(Convert.ToDecimal(((data.Demand * productRate) * vat) / 100), 2);
                                productDemandDetail.Rate = productRate;
                                productDemandDetail.Amount = data.Demand * productRate;
                                productDemandDetail.VatPercentage = vat;
                                productDemandDetail.TripId = tripId;


                                db.ProductDemandDetails.Add(productDemandDetail);
                                db.SaveChanges();
                                totalProductDemand = data.Demand * productRate;
                                totalVatDemand = Math.Round(Convert.ToDecimal(((data.Demand * productRate) * vat) / 100), 2);

                            }
                            var mainData = db.ProductDemands.Where(r => r.Id == productDemandId).FirstOrDefault();
                            if (mainData != null)
                            {
                                mainData.TotalDemand = mainData.TotalDemand + totalProductDemand;
                                mainData.Vat = mainData.Vat + totalVatDemand;
                                mainData.ClosingBalance = (deposite + openingBalance) - (totalProductDemand + totalVatDemand);


                                retailerDetails.ClosingBalance = mainData.ClosingBalance;
                                retailerDetails.ModifiedOn = DateTime.Now;
                                //  db.Entry(mainData).State = EntityState.Modified;

                                var productUpdate = productDatails.Where(r => r.Id == productId).FirstOrDefault();
                                productUpdate.OpeningStock = productUpdate.OpeningStock == null ? 0 : productUpdate.OpeningStock - data.Demand;
                                db.SaveChanges();
                                totalProductDemand = 0;
                                totalVatDemand = 0;

                            }

                        }

                        scope.Complete();
                    }

                    catch (DbEntityValidationException e)
                    {
                        foreach (var eve in e.EntityValidationErrors)
                        {
                            scope.Dispose();
                            Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                            foreach (var ve in eve.ValidationErrors)
                            {
                                Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                            }
                        }
                        throw;
                        ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    }
                }
            }

        }
        #endregion
    }
}
