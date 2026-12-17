using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Globalization;
using System.Transactions;

using System.Net.Mail;
using DistributionManagement.Models.Repository;

namespace DistributionManagement.Controllers
{
    [SessionExpire]
    public class ProductDemandController : Controller
    {
        public ActionResult ProductDemandListShow(string Msg, string Err, string date)
        {
            ViewBag.date = date;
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
        public ActionResult ProductDemandList(int retailerId, string dateFrom, string DateTo, string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            int fYear = Convert.ToInt32(Session["fid"]);
            long? AreaId = Convert.ToInt32(Session["areaid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                List<ProductDemandModelView> model = new List<ProductDemandModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tripMstr = db.Trip_MSTR
                    .Where(r => r.AreaId == AreaId)
                    .ToDictionary(r => r.Id, r => r.TripDescription);
                var users = db.Users_MSTR
                    .ToDictionary(r => r.Id, r => r.Name);
                if (retailerId == 10000000)
                {
                    var productDemand = db.ProductDemands
                        .Include("Retailer_MSTR")
                        .Include("ProductDemandDetails")
                        .Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo)
                        .OrderByDescending(o => o.DateTime)
                        .ThenBy(t => t.RetailerId)
                        .ToList();
                    foreach (var item in productDemand)
                    {

                        ProductDemandModelView proDemand = new ProductDemandModelView();
                        List<ProductList> prolist = new List<ProductList>();
                        proDemand.Id = item.Id;
                        proDemand.RetailerName = item.Retailer_MSTR.RetailerName;
                        proDemand.RetailerCode = item.Retailer_MSTR.RetailerCode;
                        proDemand.TripName = item.Trip.HasValue && tripMstr.ContainsKey(item.Trip.Value)
                            ? tripMstr[item.Trip.Value]
                            : "NA";
                        proDemand.Deposite = item.Deposite;
                        proDemand.TotalDemand = item.ProductDemandDetails.Sum(s => s.Amount);
                        proDemand.VatTotal = item.ProductDemandDetails.Sum(s => s.Vat);
                        proDemand.CreationBy = item.CreatedBy.HasValue && users.ContainsKey(item.CreatedBy.Value)
                            ? users[item.CreatedBy.Value]
                            : "NA";
                        proDemand.Creation = item.CreatedOn == null ? "NA" : Convert.ToDateTime(item.CreatedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        proDemand.ModificationBy = item.ModifiedBy.HasValue && users.ContainsKey(item.ModifiedBy.Value)
                            ? users[item.ModifiedBy.Value]
                            : "NA";
                        proDemand.Modification = item.ModifiedOn == null ? "NA" : Convert.ToDateTime(item.ModifiedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        proDemand.Date = item.Date;
                        foreach (var item1 in item.ProductDemandDetails)
                        {
                            ProductList list = new ProductList();
                            list.Product = item1.Product_MSTR.BasicProduct_MSTR.ProductName + " " + item1.Product_MSTR.PackSize + " " + item1.Product_MSTR.PackUnit_MSTR.Description;
                            list.Demand = item1.Demand;
                            list.Amount = item1.Amount;
                            list.ProductVat = item1.Vat;
                            prolist.Add(list);
                        }
                        proDemand.productListDetails = prolist;
                        model.Add(proDemand);

                    }
                }

                else
                {
                    var productDemand = db.ProductDemands
                        .Include("Retailer_MSTR")
                        .Include("ProductDemandDetails")
                        .Where(r => r.AreaId == AreaId
                            && r.RetailerId == retailerId
                            && r.DateTime >= DateFrom
                            && r.DateTime <= dateTo)
                        .OrderByDescending(o => o.DateTime)
                        .ToList();
                    foreach (var item in productDemand)
                    {
                        //GetRetailerClosing clo = new GetRetailerClosing();
                        //var closing = clo.GetRetailerClosingDetails(retailerId, AreaId);
                        //closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retailerId).FirstOrDefault().OpeningBalance ?? 0;

                        ProductDemandModelView proDemand = new ProductDemandModelView();
                        List<ProductList> prolist = new List<ProductList>();
                        proDemand.Id = item.Id;
                        proDemand.RetailerName = item.Retailer_MSTR.RetailerName;
                        proDemand.RetailerCode = item.Retailer_MSTR.RetailerCode;
                        proDemand.TripName = item.Trip.HasValue && tripMstr.ContainsKey(item.Trip.Value)
                            ? tripMstr[item.Trip.Value]
                            : "NA";
                        proDemand.Deposite = item.Deposite;
                        proDemand.TotalDemand = item.ProductDemandDetails.Sum(s => s.Amount);
                        proDemand.VatTotal = item.ProductDemandDetails.Sum(s => s.Vat);
                        proDemand.CreationBy = item.CreatedBy.HasValue && users.ContainsKey(item.CreatedBy.Value)
                            ? users[item.CreatedBy.Value]
                            : "NA";
                        proDemand.Creation = item.CreatedOn == null ? "NA" : Convert.ToDateTime(item.CreatedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        proDemand.ModificationBy = item.ModifiedBy.HasValue && users.ContainsKey(item.ModifiedBy.Value)
                            ? users[item.ModifiedBy.Value]
                            : "NA";
                        proDemand.Modification = item.ModifiedOn == null ? "NA" : Convert.ToDateTime(item.ModifiedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        proDemand.Date = item.Date;

                        var demandDetails = item.ProductDemandDetails.ToList();
                        foreach (var item1 in demandDetails)
                        {
                            ProductList list = new ProductList();
                            list.Product = item1.Product_MSTR.BasicProduct_MSTR.ProductName + " " + item1.Product_MSTR.PackSize + " " + item1.Product_MSTR.PackUnit_MSTR.Description;
                            list.Demand = item1.Demand;
                            list.Amount = item1.Amount;
                            list.ProductVat = item1.Vat;
                            prolist.Add(list);
                        }
                        proDemand.productListDetails = prolist;
                        model.Add(proDemand);
                    }
                }
                return View(model);
            }
        }

        public ActionResult EditedProductDemand(int ProductDemandId, string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            int fYear = Convert.ToInt32(Session["fid"]);
            long? AreaId = Convert.ToInt32(Session["areaid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                List<ProductDemandModelView> model = new List<ProductDemandModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
       
                var tripMstr = db.Trip_MSTR.Where(r => r.AreaId == AreaId).ToList();
                var users = db.Users_MSTR.ToList();
              
                    var productDemand = db.ProductDemand_Tracker.Where(r => r.ProductDemand_Id == ProductDemandId).OrderByDescending(o => o.DateTime).ToList();
                    foreach (var item in productDemand)
                    {

                        ProductDemandModelView proDemand = new ProductDemandModelView();
                        List<ProductList> prolist = new List<ProductList>();
                        proDemand.Id = item.Id;
                        proDemand.RetailerName = item.Retailer_MSTR.RetailerName;
                        proDemand.RetailerCode = item.Retailer_MSTR.RetailerCode;
                        proDemand.TripName = tripMstr.Where(q => q.Id == item.Trip).FirstOrDefault().TripDescription;
                        proDemand.Deposite = item.Deposite;
                        proDemand.TotalDemand = item.ProductDemandDetails_Tracker.Sum(s => s.Amount);
                        proDemand.VatTotal = item.ProductDemandDetails_Tracker.Sum(s => s.Vat);
                        proDemand.CreationBy = item.CreatedBy == null ? "NA" : users.Where(r => r.Id == item.CreatedBy).Select(s => s.Name).FirstOrDefault();
                        proDemand.Creation = item.CreatedOn == null ? "NA" : Convert.ToDateTime(item.CreatedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        proDemand.ModificationBy = item.ModifiedBy == null ? "NA" : users.Where(r => r.Id == item.ModifiedBy).Select(s => s.Name).FirstOrDefault();
                        proDemand.Modification = item.ModifiedOn == null ? "NA" : Convert.ToDateTime(item.ModifiedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        proDemand.Date = item.Date;
                        foreach (var item1 in item.ProductDemandDetails_Tracker)
                        {
                            ProductList list = new ProductList();
                            list.Product = item1.Product_MSTR.BasicProduct_MSTR.ProductName + " " + item1.Product_MSTR.PackSize + " " + item1.Product_MSTR.PackUnit_MSTR.Description;
                            list.Demand = item1.Demand;
                            list.Amount = item1.Amount;
                            list.ProductVat = item1.Vat;
                            prolist.Add(list);
                        }
                        proDemand.productListDetails = prolist;
                        model.Add(proDemand);

                    }
                

                return View(model);
            }
        }


        public ActionResult CreateProductDemand(ProductDemandModelView model, string Msg, string Err)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (Msg != null)
                {
                    ViewBag.Message = Msg;
                }
                else
                {
                    ViewBag.Error = Err;
                }
                List<ProductList> productList = new List<ProductList>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                var lastTransaction = db.ProductDemands.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();
                var retailerCode = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RetailerCode + "-" + s.RetailerName
                }).ToList();
                ViewBag.retailer = retailerCode;

                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();

                ViewBag.bank = Bank;

                if (lastTransaction == null)
                { model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                else
                {
                    model.Date = lastTransaction.Date;
                    model.BankId = lastTransaction.BankId;
                }

                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();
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
                model.productListDetails = productList.OrderBy(o => o.DSR).ToList();
                return View(model);
            }

        }

        [HttpPost]
        public ActionResult CreateProductDemand(ProductDemandModelView model)
        {
            General tc = new General();
            int userId = Convert.ToInt32(Session["userid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";

                var roleId = Convert.ToInt32(Session["RoleId"]);

                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);
                if (demDate > tomorrow)
                {
                    return RedirectToAction("CreateProductDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateProductDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }

                

                var scope = new System.Transactions.TransactionScope(
            // a new transaction will always be created
            TransactionScopeOption.RequiresNew,
            // we will allow volatile data to be read during transaction
            new TransactionOptions()
            {
                IsolationLevel = System.Transactions.IsolationLevel.Serializable
            }
            );
                using (scope)
                {
                    try
                    {
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var checkcodeDuplicate = db.ProductDemands.Any(c =>
                            c.AreaId == areaId
                            && c.RetailerId == model.RetailerId
                            && c.Trip == model.Trip
                            && c.Date == model.Date);

                        //comment this code at the toime of cheking

                        if (checkcodeDuplicate)
                        {
                            return RedirectToAction("CreateProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        }

                        var entryDt = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var yr = entryDt.Year;
                        var mnth = entryDt.Month;
                        //if (mnth < 4)
                        //{
                        //    yr = entryDt.Year - 1;
                        //}
                        //var startDt = "01/04/" + yr;
                        //var dateTime = DateTime.ParseExact(startDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var monthStart = new DateTime(yr, mnth, 1);
                        var nextMonthStart = monthStart.AddMonths(1);
                        var monthlyInvoiceNumbers = db.ProductDemands
                            .Where(r => r.AreaId == areaId
                                && r.DateTime >= monthStart
                                && r.DateTime < nextMonthStart
                                && r.InvoiceNo != null)
                            .Select(r => r.InvoiceNo.Value)
                            .ToList();
                        int invoiceNo = monthlyInvoiceNumbers.Count == 0
                            ? 1
                            : (int)monthlyInvoiceNumbers.Max() + 1;

                        ProductDemand productDemand = new ProductDemand();
                        productDemand.AreaId = areaId;
                        productDemand.FyId = fYear;
                        productDemand.BankId = model.BankId;
                        productDemand.ClosingBalance = model.ClosingBalance == null ? 0 : model.ClosingBalance;
                        productDemand.CreatedBy = userId;
                        productDemand.CreatedOn = DateTime.Now;
                        productDemand.Date = model.Date;
                        productDemand.Deposite = model.Deposite == null ? 0 : model.Deposite;
                        productDemand.MrNo = model.MrNo;
                        productDemand.RetailerId = model.RetailerId;
                        productDemand.Trip = model.Trip;
                        productDemand.Vat = model.VatTotal;
                        productDemand.TotalDemand = model.OnlyProductDemand;
                        productDemand.InvoiceNo = invoiceNo;
                        productDemand.InvoicePrefix = "PD" + "/" + yr + "/" + mnth + "-";
                        productDemand.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.ProductDemands.Add(productDemand);
                        db.SaveChanges();


                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        if (RoleName.Trim() != "Super Admin")
                        {

                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("CreateProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1) - (chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("CreateProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }
                        }

                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();
                        var productDetailsById = productDetails.ToDictionary(r => r.Id);
                        decimal? amount = 0;
                        decimal? vat = 0;
                        var prodem = "";
                        foreach (var item in model.productListDetails)
                        {
                            if (item.Demand != 0 && item.Demand.HasValue)
                            {
                                ProductDemandDetail productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = productDemand.Id;
                                productDemandDetail.ProductId = item.ProductId;
                                productDemandDetail.Rate = item.Rate;
                                //productDemandDetail.Vat = item.ProductVat;
                                productDemandDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                //productDemandDetail.Amount = item.Amount;
                                productDemandDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productDemandDetail.TripId = model.Trip;
                                db.ProductDemandDetails.Add(productDemandDetail);
                                Product_MSTR product = null;
                                if (productDetailsById.TryGetValue(item.ProductId, out product))
                                {
                                    product.OpeningStock = (product.OpeningStock ?? 0) - (item.Demand ?? 0);
                                }
                                amount = amount + productDemandDetail.Amount;
                                vat = vat + productDemandDetail.Vat;
                                prodem = prodem + item.Product + "-" + item.Demand + ",";
                            }
                        }

                        productDemand.TotalDemand = amount;
                        productDemand.Vat = vat;



                        db.SaveChanges();
                        //=================================================SEND MAIL =============================================
                        //if (RoleName.Trim() == "Retailer")
                        //{

                        //    var mailRec = db.Users_MSTR.Where(r => r.AreaId == areaId && r.Role_MSTR.RoleName == "Super Admin" || r.Role_MSTR.RoleName == "Sub Admin").ToList();
                        //    foreach (var item in mailRec)
                        //    {
                        //        MailMessage mail = new MailMessage();
                        //        mail.To.Add(item.EmailId);
                        //        mail.From = new MailAddress("sinhamarketingmadhu@gmail.com", "Sinha Marketing");
                        //        mail.Subject = "Product Demand";
                        //        string body = "";
                        //        body = "Retailer Code-" + ret.RetailerCode + "submitted product demand with deposite of"
                        //            + productDemand.Deposite + "in bank" + productDemand.Bank_MSTR.Name;

                        //        mail.Body = body;
                        //        mail.BodyEncoding = System.Text.Encoding.UTF8;
                        //        mail.IsBodyHtml = true;
                        //        SmtpClient client = new SmtpClient();
                        //        client.Credentials = new System.Net.NetworkCredential("sinhamarketingmadhu@gmail.com", "Sinha@1234");
                        //        client.Port = 587;
                        //        client.Host = "smtp.gmail.com";
                        //        client.EnableSsl = true;
                        //        try
                        //        {
                        //            //client.Send(mail);
                        //            string mobileNo = Convert.ToString(item.MobileNo);
                        //            //tc.sendSMS(mobileNo, body);
                        //        }
                        //        catch (Exception ex)
                        //        {

                        //        }
                        //    }
                        //}

                        var depositeMilkDemand = productDemand.Deposite;
                        var totalDemandSMS = model.productListDetails.Where(r => !(r.Amount == 0 || r.Amount == null)).Count();
                        var RetMobNo = ret.MobileNo;
                        int retId = Convert.ToInt32(ret.Id);
                        GetRetailerClosing clo = new GetRetailerClosing();
                        var closing = clo.GetRetailerClosingDetails(ret.Id, areaId);
                        closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == ret.Id).FirstOrDefault().OpeningBalance ?? 0;

                        closing = Math.Round(Convert.ToDecimal(closing), 2);



                        // =====================================================================================================


                        //====================================SEND SMS TO RETAILER======================================================

                        //string body1 = "";
                        //body1 = "Dear " + ret.RetailerName + ",your demand on " + model.Date + " is Rs. " + amount + " with deposit of Rs. " + depositeMilkDemand + " is placed and your current balance is Rs.  " + Convert.ToString(closing) + "-SINHA MARKETING";

                        //string mobileNo1 = Convert.ToString(ret.MobileNo);
                        //tc.sendSMSDemand(mobileNo1, body1);
                        //=======================================================================================================

                        scope.Complete();

                        return RedirectToAction("CreateProductDemand", new { Msg = "Product Order Saved Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateProductDemand", new { Err = "Product Order Creation Failed...." });
                    }

                }
            }

        }
        public JsonResult getRetail(int code)
        {

            int fYear = Convert.ToInt32(Session["fid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == code && r.AreaId == areaId && r.IsActive == true).FirstOrDefault();
                int retid = Convert.ToInt32(retailerDetails.Id);
                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(retid, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retid).FirstOrDefault().OpeningBalance ?? 0;
                var trip = db.Trip_MSTR.Where(r => r.AreaId == areaId && r.Id == retailerDetails.ProductTripId).FirstOrDefault();
                decimal? getCloDtls = closing;
                var detailRetail = db.Retailer_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => new
                {
                    name = s.RetailerName,
                    zone = s.Zone_MSTR.Zone,
                    //openingBal = s.OpeningBalance,
                    TripName = trip.TripDescription,
                    TripId = s.ProductTripId,
                    //closingBal = s.ClosingBalance,
                    closingBal = getCloDtls,
                    retId = s.Id,
                    retCode = s.RetailerCode
                }).FirstOrDefault();

                return Json(detailRetail, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getRetailDetails(int code)
        {

            int fYear = Convert.ToInt32(Session["fid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == code && r.AreaId == areaId && r.IsActive == true).FirstOrDefault();
                int retid = Convert.ToInt32(retailerDetails.Id);
                //  decimal? getCloDtls = GetRetailerClosingDetails(retid, areaId, fYear);
                var detailRetail = db.Retailer_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => new
                {
                    name = s.RetailerName,
                    //  zone = s.Zone_MSTR.Zone,
                    //openingBal = s.OpeningBalance,
                    //  TripName = db.Trip_MSTR.Where(r => r.Id == s.TripId).Select(q => q.TripId).FirstOrDefault(),
                    //  TripId = s.TripId,
                    //closingBal = s.ClosingBalance,
                    // closingBal = getCloDtls,
                    retId = s.Id,
                    retCode = s.RetailerCode
                }).FirstOrDefault();

                return Json(detailRetail, JsonRequestBehavior.AllowGet);
            }
        }

        //private decimal? GetRetailerClosingDetails(int retailerId, int areaId, int fYear)
        //{

        //    var culture = "es-AR";
        //    string dateFormat = "dd/MM/yyyy";
        //    var DateFrom = DateTime.Now.AddDays(10);
        //    // var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
        //    using (sinhamarketingEntities db = new sinhamarketingEntities())
        //    {
        //        var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
        //        var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
        //        // var productDemand = db.ProductDemandDetails.Where(row => row.ProductDemand.AreaId == areaId && row.ProductDemand.RetailerId == retailerId && (row.ProductDemand.DateTime < DateFrom)).ToList();
        //        var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));


        //        var details = db.MilkDemandDetails.Where(row =>
        //                                    row.MilkDemand.AreaId == areaId
        //                                    //&& row.MilkDemand.FyId == fYear
        //                                 && row.MilkDemand.RetailerId == retailerId
        //                                 && (row.MilkDemand.DateTime < DateFrom)
        //                                 ).Select(q =>
        //                      new RetailerLedgerList
        //                      {
        //                          MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
        //                      });

        //        var getProPurAmo = db.ProductDemands.Where(row =>
        //                             row.AreaId == areaId

        //                          && row.RetailerId == retailerId
        //                          && (row.DateTime < DateFrom)

        //                          )
        //           .Select(q =>
        //               new RetailerLedgerList
        //               {
        //                   DateTime = q.DateTime,
        //                   Date = q.Date,
        //                   ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
        //                   // DepositeAmount = q.Deposite
        //               });



        //        var getMilkPurAmo = details.Sum(s => s.MilkAmount) ?? 0;

        //        // var prodAmoOnly = productDemand.Sum(s => s.Amount) ?? 0;
        //        var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

        //        var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

        //        //var prodAmo = prodAmoOnly + prodAmoVat;
        //        var prodAmo = getProPurAmo.Sum(s => s.ProductAmount) ?? 0;

        //        var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;

        //        // var proDepo = productDemand.Sum(s => s.ProductDemand.Deposite) ?? 0;
        //        var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;

        //        var totDepo = milkDepo + proDepo;

        //        var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

        //        var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

        //        var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + (penalAmo));

        //        return OpeningBalanceFinal;
        //    }

        //}

        public ActionResult EditProductDemand(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                int areaId = Convert.ToInt32(Session["areaid"]);
                ProductDemandModelView model = new ProductDemandModelView();
                List<ProductList> productList = new List<ProductList>();
                var demand = db.ProductDemands.Where(r => r.Id == id).FirstOrDefault();
                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;

                var roleId = Convert.ToInt32(Session["RoleId"]);
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                // var chkEdit = db.Settings.Where(c => c.AreaId == areaId && c.Name == "Days Allows To Edit").FirstOrDefault();
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("ProductDemandListShow", new { Err = "This Transaction is not editable" });
                }

                model.InvoiceNo = demand.InvoiceNo;
                model.CreatedOn = demand.CreatedOn;
                model.Id = demand.Id;
                model.BankId = demand.BankId;
                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(demand.RetailerId, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == demand.RetailerId).FirstOrDefault().OpeningBalance ?? 0;

                model.ClosingBalance = closing;
                model.Deposite = demand.Deposite == null ? 0 : demand.Deposite;
                model.MrNo = demand.MrNo;
                // model.OpeningBalance = demand.Retailer_MSTR.ClosingBalance + demand.TotalDemand + demand.Vat;
                // model.OpeningBalance = model.ClosingBalance + demand.TotalDemand + demand.Vat;
                model.Date = demand.Date;
                model.Trip = demand.Trip;
                model.TripName = db.Trip_MSTR.Where(r => r.Id == demand.Trip).Select(r => r.TripDescription).FirstOrDefault();
                model.RetailerName = demand.Retailer_MSTR.RetailerName;
                model.RetailerCode = demand.Retailer_MSTR.RetailerCode;
                model.RetailerId = demand.RetailerId;


                var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == demand.Id).ToList();
                model.OnlyProductDemand = demandDetails.Sum(r => r.Amount);
                model.VatTotal = demandDetails.Sum(r => r.Vat);
                model.GrandDemand = demandDetails.Sum(s => s.Amount) + demandDetails.Sum(r => r.Vat);
                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();

                foreach (var item1 in productDatails)
                {
                    var final = demandDetails.Where(r => r.ProductId == item1.Id).FirstOrDefault();
                    if (final != null)
                    {
                        productList.Add(new ProductList
                        {
                            DSR = final.Product_MSTR.DsrPosition,
                            Product = item1.BasicProduct_MSTR.ProductName + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            ProductDemandId = final.ProductDemandId,
                            ProductId = final.ProductId,
                            Rate = final.Rate,
                            ProductVat = final.Vat,
                            VatUnit = final.VatPercentage,
                            Demand = final.Demand,
                            Amount = final.Amount,
                            TripId = final.TripId
                        });
                    }

                    else
                    {
                        productList.Add(new ProductList
                        {
                            DSR = item1.DsrPosition,
                            Product = item1.BasicProduct_MSTR.ProductName + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            Rate = item1.RetailerPriceB,
                            VatUnit = item1.Vat,
                            ProductId = item1.Id
                        });
                    }
                }
                model.OpeningBalance = model.ClosingBalance + demandDetails.Sum(s => s.Amount) + demandDetails.Sum(s => s.Vat);
                model.productListDetails = productList.OrderBy(o => o.DSR).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditProductDemand(ProductDemandModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var roleId = Convert.ToInt32(Session["RoleId"]);
                var scope = new System.Transactions.TransactionScope(
            // a new transaction will always be created
            TransactionScopeOption.RequiresNew,
            // we will allow volatile data to be read during transaction
            new TransactionOptions()
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted
            }
            );
                using (scope)
                {
                    try
                    {
                        int userId = Convert.ToInt32(Session["userid"]);
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var demand = db.ProductDemands.Where(r => r.Id == model.Id).FirstOrDefault();



                        ProductDemand_Tracker tracker = new ProductDemand_Tracker();
                        tracker.ProductDemand_Id = demand.Id;
                        tracker.RetailerId = demand.RetailerId;
                        tracker.ClosingBalance = demand.ClosingBalance;
                        tracker.Deposite = demand.Deposite;
                        tracker.Trip = demand.Trip;
                        tracker.MrNo = demand.MrNo;
                        tracker.TotalDemand = demand.TotalDemand;
                        tracker.Vat = demand.Vat;
                        tracker.CreatedBy = userId;
                        tracker.CreatedOn = DateTime.Now;
                        tracker.Date = demand.Date;
                        tracker.BankId = demand.BankId;
                        tracker.AreaId = areaId;
                        tracker.DateTime = demand.DateTime;
                        tracker.InvoiceNo = demand.InvoiceNo;
                        tracker.InvoicePrefix = demand.InvoicePrefix;
                        tracker.Status = "Edited";
                        db.ProductDemand_Tracker.Add(tracker);




                        var depositeRs = demand.Deposite;
                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.OnlyProductDemand;
                        demand.Vat = model.VatTotal;
                        demand.InvoiceNo = model.InvoiceNo;



                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit * -1) - chkCreditLimit.Amount);
                                if (DateTime.Today.AddDays(1) == demand.DateTime)
                                {
                                    if (cLimit >= model.ClosingBalance)
                                    {
                                        return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                    }
                                }

                                //else if (cLimit >= model.ClosingBalance)
                                //{
                                //    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                //}
                            }

                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= model.ClosingBalance)
                            //    {
                            //        return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                            //    }
                            //}
                        }

                        var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            ProductDemandDetails_Tracker details_Tracker = new ProductDemandDetails_Tracker();
                            details_Tracker.ProductDemandId_Tracker = tracker.Id;
                            details_Tracker.ProductId = item.ProductId;
                            details_Tracker.VatPercentage = item.VatPercentage;
                            details_Tracker.Demand = item.Demand;
                            details_Tracker.Vat = item.Vat;
                            details_Tracker.Amount = item.Amount;
                            details_Tracker.Rate=item.Rate;
                            details_Tracker.TripId = item.TripId;
                            db.ProductDemandDetails_Tracker.Add(details_Tracker);
                            db.ProductDemandDetails.Remove(item);
                        }

                        // var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();
                        var productDetailsById = productDetails.ToDictionary(r => r.Id);
                        decimal? amount = 0;
                        decimal? vat = 0;
                        foreach (var item in model.productListDetails)
                        {
                            if (item.Demand != 0 && item.Demand != null)
                            {
                                ProductDemandDetail productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = model.Id;
                                productDemandDetail.ProductId = item.ProductId;
                                //   productDemandDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productDemandDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                //   productDemandDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productDemandDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.TripId = model.Trip;
                                db.ProductDemandDetails.Add(productDemandDetail);
                                Product_MSTR product = null;
                                if (productDetailsById.TryGetValue(item.ProductId, out product))
                                {
                                    product.OpeningStock = (product.OpeningStock ?? 0) - (item.Demand ?? 0);
                                }
                                amount = amount + productDemandDetail.Amount;
                                vat = vat + productDemandDetail.Vat;
                            }
                        }
                        demand.TotalDemand = amount;
                        demand.Vat = vat;
                        db.SaveChanges();


                        if (depositeRs != model.Deposite)
                        {
                            var retMobileNo = ret.MobileNo;
                            var depositModel = model.Deposite;
                            var depositeDate = demand.Date;
                            //====================================SEND SMS TO RETAILER======================================================
                            General tc = new General();
                            string body1 = "";

                            //body1 = "DEAR RETAILER CODE " + ret.RetailerCode + " YOUR PAYMENT OF DATED " + depositeDate + " WAS EDITED FROM RS " + depositeRs + " TO RS " + depositModel;
                            // body1 = "Your payment of dated " + depositeDate + " was edited from Rs. " + depositeRs + " to Rs. " + depositModel + " now your balance is Rs." + Convert.ToString(closing);
                            body1 = "Dear " + ret.RetailerName + ",your payment on " + depositeDate + " is edited from Rs. " + depositeRs + " to Rs. " + depositModel + ".Thanking You-SINHA MARKETING";
                            string mobileNo1 = Convert.ToString(retMobileNo);

                            tc.sendSMSEdit(mobileNo1, body1);
                            //=======================================================================================================

                        }

                        scope.Complete();
                        return RedirectToAction("ProductDemandListShow", new { Msg = "Product Order Edited Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });
                        // return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Product Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("ProductDemandListShow", new { id = model.Id, Err = "Product Order Edit is Failed...." });
                    }
                }

            }
        }

        public ActionResult EditProductDemandNew(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                ProductDemandModelView model = new ProductDemandModelView();
                List<ProductList> productList = new List<ProductList>();
                var demand = db.ProductDemands.Where(r => r.Id == id).FirstOrDefault();
                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;

                var roleId = Convert.ToInt32(Session["RoleId"]);
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                //var chkEdit = db.Settings.Where(c => c.AreaId == areaId && c.Name == "Days Allows To Edit").FirstOrDefault();
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("ProductDemandListShow", new { Err = "This Transaction is not editable" });
                }

                model.CreatedOn = demand.CreatedOn;
                model.Id = demand.Id;
                model.BankId = demand.BankId;
                model.ClosingBalance = demand.Retailer_MSTR.ClosingBalance;
                model.Deposite = demand.Deposite == null ? 0 : demand.Deposite;
                model.MrNo = demand.MrNo;
                model.OpeningBalance = demand.Retailer_MSTR.ClosingBalance + demand.TotalDemand + demand.Vat;
                model.Date = demand.Date;
                model.Trip = demand.Trip;
                model.TripName = db.Trip_MSTR.Where(r => r.Id == demand.Trip).Select(r => r.TripDescription).FirstOrDefault();
                model.RetailerName = demand.Retailer_MSTR.RetailerName;
                model.RetailerCode = demand.Retailer_MSTR.RetailerCode;
                model.RetailerId = demand.RetailerId;
                // model.GrandDemand = demand.TotalDemand + demand.Vat;

                var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == demand.Id).ToList();
                model.OnlyProductDemand = demandDetails.Sum(r => r.Amount);
                model.VatTotal = demandDetails.Sum(r => r.Vat);
                model.GrandDemand = demandDetails.Sum(s => s.Amount) + demandDetails.Sum(r => r.Vat);
                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();

                foreach (var item1 in productDatails)
                {
                    var final = demandDetails.Where(r => r.ProductId == item1.Id).FirstOrDefault();
                    if (final != null)
                    {
                        productList.Add(new ProductList
                        {
                            DSR = final.Product_MSTR.DsrPosition,
                            Product = item1.BasicProduct_MSTR.ProductName + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            ProductDemandId = final.ProductDemandId,
                            ProductId = final.ProductId,
                            Rate = item1.RetailerPriceB,
                            ProductVat = final.Vat,
                            VatUnit = item1.Vat,
                            Demand = final.Demand,
                            Amount = final.Amount,
                            TripId = final.TripId
                        });
                    }

                    else
                    {
                        productList.Add(new ProductList
                        {
                            DSR = item1.DsrPosition,
                            Product = item1.BasicProduct_MSTR.ProductName + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            Rate = item1.RetailerPriceB,
                            VatUnit = item1.Vat,
                            ProductId = item1.Id
                        });
                    }
                }

                model.productListDetails = productList.OrderBy(o => o.DSR).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditProductDemandNew(ProductDemandModelView model)
        {
            var roleId = Convert.ToInt32(Session["RoleId"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var scope = new System.Transactions.TransactionScope(
            // a new transaction will always be created
            TransactionScopeOption.RequiresNew,
            // we will allow volatile data to be read during transaction
            new TransactionOptions()
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted
            }
            );
                using (scope)
                {
                    try
                    {
                        int userId = Convert.ToInt32(Session["userid"]);
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var demand = db.ProductDemands.Where(r => r.Id == model.Id).FirstOrDefault();

                        ProductDemand_Tracker tracker = new ProductDemand_Tracker();
                        tracker.ProductDemand_Id = demand.Id;
                        tracker.RetailerId = demand.RetailerId;
                        tracker.ClosingBalance = demand.ClosingBalance;
                        tracker.Deposite = demand.Deposite;
                        tracker.Trip = demand.Trip;
                        tracker.MrNo = demand.MrNo;
                        tracker.TotalDemand = demand.TotalDemand;
                        tracker.Vat = demand.Vat;
                        tracker.CreatedBy = userId;
                        tracker.CreatedOn = DateTime.Now;
                        tracker.Date = demand.Date;
                        tracker.BankId = demand.BankId;
                        tracker.AreaId = areaId;
                        tracker.DateTime = demand.DateTime;
                        tracker.InvoiceNo = demand.InvoiceNo;
                        tracker.InvoicePrefix = demand.InvoicePrefix;
                        tracker.Status = "Edited";
                        db.ProductDemand_Tracker.Add(tracker);


                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.OnlyProductDemand;
                        demand.Vat = model.VatTotal;

                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit * -1) - chkCreditLimit.Amount);
                                if (DateTime.Today.AddDays(1) == demand.DateTime)
                                {
                                    if (cLimit >= model.ClosingBalance)
                                    {
                                        return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                    }
                                }

                                //else if (cLimit >= model.ClosingBalance)
                                //{
                                //    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                //}
                            }

                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= model.ClosingBalance)
                            //    {
                            //        return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                            //    }
                            //}
                        }

                        var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            ProductDemandDetails_Tracker details_Tracker = new ProductDemandDetails_Tracker();
                            details_Tracker.ProductDemandId_Tracker = tracker.Id;
                            details_Tracker.ProductId = item.ProductId;
                            details_Tracker.VatPercentage = item.VatPercentage;
                            details_Tracker.Demand = item.Demand;
                            details_Tracker.Vat = item.Vat;
                            details_Tracker.Amount = item.Amount;
                            details_Tracker.Rate = item.Rate;
                            details_Tracker.TripId = item.TripId;
                            db.ProductDemandDetails_Tracker.Add(details_Tracker);
                            db.ProductDemandDetails.Remove(item);
                        }

                        // var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        foreach (var item in model.productListDetails)
                        {
                            if (item.Demand.HasValue && item.Demand.Value != 0)
                            {
                                ProductDemandDetail productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = model.Id;
                                productDemandDetail.ProductId = item.ProductId;
                                // productDemandDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productDemandDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                // productDemandDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productDemandDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.TripId = model.Trip;
                                db.ProductDemandDetails.Add(productDemandDetail);
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("ProductDemandListShow", new { Msg = "Product Order Edited Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });
                        //return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Product Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("ProductDemandListShow", new { id = model.Id, Err = "Product Order Edit is Failed...." });
                    }
                }

            }
        }

        #region OLD RATE DEMAND

        public ActionResult DemandOnOldDate()
        {
            return View();
        }
        public ActionResult CreateProductDemandOld(ProductDemandModelView model, string Date, string Msg, string Err)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (Msg != null)
                {
                    ViewBag.Message = Msg;
                }
                else
                {
                    ViewBag.Error = Err;
                }
                List<ProductList> productList = new List<ProductList>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                var lastTransaction = db.ProductDemands.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();
                var retailerCode = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RetailerCode + "-" + s.RetailerName
                }).ToList();
                ViewBag.retailer = retailerCode;

                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();

                ViewBag.bank = Bank;

                if (lastTransaction == null)
                { model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                else
                {
                    model.Date = lastTransaction.Date;
                    model.BankId = lastTransaction.BankId;
                }

                var oldDate = DateTime.ParseExact(Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var OldProduct = db.ProductDemandDetails.Where(r => r.ProductDemand.AreaId == areaId && r.ProductDemand.DateTime == oldDate).Select(s => new { ProId = s.ProductId, Rate = s.Rate, vat = s.VatPercentage }).ToList().Distinct();

                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();
                foreach (var item in OldProduct)
                {
                    var product = productDatails.Where(r => r.Id == item.ProId).FirstOrDefault();
                    productList.Add(new ProductList
                    {
                        Product = product.BasicProduct_MSTR.ProductName + " " + product.PackSize + " " + product.PackUnit_MSTR.Description,
                        Rate = item.Rate,
                        VatUnit = item.vat,
                        ProductId = item.ProId,
                        DSR = product.DsrPosition == null ? 10000 : product.DsrPosition
                    });
                    //productList.Add(new ProductList
                    //{
                    //    Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                    //    Rate = item.RetailerPriceB,
                    //    VatUnit = item.Vat,
                    //    ProductId = item.Id,
                    //    DSR = item.DsrPosition == null ? 10000 : item.DsrPosition
                    //});
                }
                model.productListDetails = productList.OrderBy(o => o.DSR).ToList();
                return View(model);
            }

        }

        [HttpPost]
        public ActionResult CreateProductDemandOld(ProductDemandModelView model)
        {
            int userId = Convert.ToInt32(Session["userid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";

                var roleId = Convert.ToInt32(Session["RoleId"]);

                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);
                if (demDate > tomorrow)
                {
                    return RedirectToAction("CreateProductDemandOld", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateProductDemandOld", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }

                var scope = new System.Transactions.TransactionScope(
             // a new transaction will always be created
             TransactionScopeOption.RequiresNew,
             // we will allow volatile data to be read during transaction
             new TransactionOptions()
             {
                 IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted
             }
             );
                using (scope)
                {
                    try
                    {
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var checkcodeDuplicate = db.ProductDemands.Any(c =>
                            c.AreaId == areaId
                            && c.RetailerId == model.RetailerId
                            && c.Trip == model.Trip
                            && c.Date == model.Date);
                        if (checkcodeDuplicate)
                        {
                            return RedirectToAction("CreateProductDemandOld", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        }
                        ProductDemand productDemand = new ProductDemand();
                        productDemand.AreaId = areaId;
                        productDemand.FyId = fYear;
                        productDemand.BankId = model.BankId;
                        productDemand.ClosingBalance = model.ClosingBalance == null ? 0 : model.ClosingBalance;
                        productDemand.CreatedBy = userId;
                        productDemand.CreatedOn = DateTime.Now;
                        productDemand.Date = model.Date;
                        productDemand.Deposite = model.Deposite == null ? 0 : model.Deposite;
                        productDemand.MrNo = model.MrNo;
                        productDemand.RetailerId = model.RetailerId;
                        productDemand.Trip = model.Trip;
                        productDemand.Vat = model.VatTotal;
                        productDemand.TotalDemand = model.OnlyProductDemand;
                        productDemand.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.ProductDemands.Add(productDemand);
                        db.SaveChanges();


                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        if (RoleName.Trim() != "Super Admin")
                        {

                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= ret.ClosingBalance)
                                {
                                    return RedirectToAction("CreateProductDemandOld", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= ret.ClosingBalance)
                            //    {
                            //        return RedirectToAction("CreateProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                            //    }
                            //}
                        }

                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();
                        var productDetailsById = productDetails.ToDictionary(r => r.Id);
                        decimal? amount = 0;
                        decimal? vat = 0;
                        foreach (var item in model.productListDetails)
                        {
                            if (!(item.Amount == 0 || item.Amount == null))
                            {
                                ProductDemandDetail productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = productDemand.Id;
                                productDemandDetail.ProductId = item.ProductId;
                                productDemandDetail.Rate = item.Rate;
                                //productDemandDetail.Vat = item.ProductVat;
                                productDemandDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                //productDemandDetail.Amount = item.Amount;
                                productDemandDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productDemandDetail.TripId = model.Trip;
                                db.ProductDemandDetails.Add(productDemandDetail);
                                Product_MSTR product = null;
                                if (productDetailsById.TryGetValue(item.ProductId, out product))
                                {
                                    product.OpeningStock = (product.OpeningStock ?? 0) - (item.Demand ?? 0);
                                }
                                amount = amount + productDemandDetail.Amount;
                                vat = vat + productDemandDetail.Vat;
                            }
                        }
                        productDemand.TotalDemand = amount;
                        productDemand.Vat = vat;
                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("CreateProductDemandOld", new { Msg = "Product Order Saved Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateProductDemandOld", new { Err = "Product Order Creation Failed...." });
                    }
                }
            }

        }
        public JsonResult getRetailOld(int code)
        {

            int fYear = Convert.ToInt32(Session["fid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerDetails = db.Retailer_MSTR.Where(r => r.Id == code && r.AreaId == areaId && r.IsActive == true).FirstOrDefault();
                int retid = Convert.ToInt32(retailerDetails.Id);
                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(retid, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retid).FirstOrDefault().OpeningBalance ?? 0;

                decimal? getCloDtls = closing;
                var detailRetail = db.Retailer_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => new
                {
                    name = s.RetailerName,
                    zone = s.Zone_MSTR.Zone,
                    //openingBal = s.OpeningBalance,
                    TripName = db.Trip_MSTR.Where(r => r.Id == s.TripId).Select(q => q.TripId).FirstOrDefault(),
                    TripId = s.TripId,
                    //closingBal = s.ClosingBalance,
                    closingBal = getCloDtls,
                    retId = s.Id,
                    retCode = s.RetailerCode
                }).FirstOrDefault();

                return Json(detailRetail, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

    }
}
