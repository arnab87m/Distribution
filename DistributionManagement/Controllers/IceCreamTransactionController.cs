using DistributionManagement.Models;
using DistributionManagement.Models.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Net.Mail;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class IceCreamTransactionController : Controller
    {
        #region ICECREAM DEMAND
        public ActionResult IceCreamDemandListShow(string Msg, string Err, string date)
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
        public ActionResult IceCreamDemandList(int retailerId, string dateFrom, string DateTo, string Msg, string Err)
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

                if (retailerId == 10000000)
                {
                    var productDemand = db.IceCreamDemands.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo).OrderByDescending(o => o.DateTime).ThenBy(t => t.RetailerId).ToList();
                    foreach (var item in productDemand)
                    {
                        GetRetailerClosing clo = new GetRetailerClosing();
                        var retId = Convert.ToInt32(item.RetailerId);
                        var area = Convert.ToInt32(AreaId);
                        var closing = GetRetailerIceCreamClosingDetails(retId, area);
                        //closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == item.RetailerId).FirstOrDefault().OpeningBalance ?? 0;

                        model.Add(new ProductDemandModelView
                        {
                            Id = item.Id,
                            RetailerName = item.Retailer_MSTR.RetailerName,
                            RetailerCode = item.Retailer_MSTR.RetailerCode,
                            ClosingBalance = closing,
                            Trip = item.Trip,
                            MrNo = item.MrNo,
                            Deposite = item.Deposite,
                            TotalDemand = item.IceCreamDemandDetails.Sum(s => s.Amount),
                            VatTotal = item.IceCreamDemandDetails.Sum(s => s.Gst)
                        });
                    }
                }

                else
                {
                    var productDemand = db.IceCreamDemands.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.RetailerId == retailerId && r.DateTime <= dateTo).OrderByDescending(o => o.DateTime).ToList();
                    foreach (var item in productDemand)
                    {
                        GetRetailerClosing clo = new GetRetailerClosing();
                        var retId = Convert.ToInt32(item.RetailerId);
                        var area = Convert.ToInt32(AreaId);
                        var closing = GetRetailerIceCreamClosingDetails(retId, area);

                        model.Add(new ProductDemandModelView
                        {
                            Id = item.Id,
                            RetailerName = item.Retailer_MSTR.RetailerName,
                            RetailerCode = item.Retailer_MSTR.RetailerCode,
                            ClosingBalance = closing,
                            Trip = item.Trip,
                            MrNo = item.MrNo,
                            Deposite = item.Deposite,
                            TotalDemand = item.IceCreamDemandDetails.Sum(s => s.Amount),
                            VatTotal = item.IceCreamDemandDetails.Sum(s => s.Gst)
                        });
                    }
                }
                return View(model);
            }
        }
        public ActionResult CreateIceCreamDemand(ProductDemandModelView model, string Msg, string Err)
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
                var lastTransaction = db.IceCreamDemands.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();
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

                var productDatails = db.IceCreamProducts.Where(r => r.AreaId == areaId).ToList();
                foreach (var item in productDatails)
                {
                    productList.Add(new ProductList
                    {
                        Product = item.IceCreamType_MSTR.Icecream_Type + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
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
        public ActionResult CreateIceCreamDemand(ProductDemandModelView model)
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
                    return RedirectToAction("CreateIceCreamDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateIceCreamDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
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
                        var checkcodeDuplicate = db.IceCreamDemands.Where(c => c.AreaId == areaId && c.RetailerId == model.RetailerId && c.Trip == model.Trip && c.Date == model.Date).ToList();
                        if (checkcodeDuplicate.Count() > 0)
                        {
                            return RedirectToAction("CreateIceCreamDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        }

                        IceCreamDemand productDemand = new IceCreamDemand();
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
                        productDemand.TotalGST = model.VatTotal;
                        productDemand.TotalDemand = model.OnlyProductDemand;

                        productDemand.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.IceCreamDemands.Add(productDemand);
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
                                    return RedirectToAction("CreateIceCreamDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1) - (chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("CreateIceCreamDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }
                        }

                        var productDetails = db.IceCreamProducts.ToList();
                        decimal? amount = 0;
                        decimal? vat = 0;
                        foreach (var item in model.productListDetails)
                        {
                            if (!(item.Amount == 0 || item.Amount == null))
                            {
                                IceCreamDemandDetail productDemandDetail = new IceCreamDemandDetail();
                                productDemandDetail.IceDemandId = productDemand.Id;
                                productDemandDetail.IceProductId = item.ProductId;
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.GstPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productDemandDetail.Gst = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productDemandDetail.TripId = model.Trip;
                                db.IceCreamDemandDetails.Add(productDemandDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                productDemandDetail.IceCreamProduct.OpeningStock = opStock - item.Demand;
                                amount = amount + productDemandDetail.Amount;
                                vat = vat + productDemandDetail.Gst;
                            }
                        }
                        var dateTime = DateTime.Now.AddDays(-2);
                        var invoiceNo = db.IceCreamDemands.Where(r => r.AreaId == areaId && r.DateTime > dateTime).Max(r => r.InvoiceNo) == null ? 1 : (db.ProductDemands.Where(r => r.AreaId == areaId && r.DateTime > dateTime).Max(r => r.InvoiceNo) + 1);
                        productDemand.InvoiceNo = invoiceNo;
                        productDemand.TotalDemand = amount;
                        productDemand.TotalGST = vat;



                        db.SaveChanges();
                        //=================================================SEND MAIL =============================================
                        if (RoleName.Trim() == "Retailer")
                        {

                            var mailRec = db.Users_MSTR.Where(r => r.AreaId == areaId && r.Role_MSTR.RoleName == "Super Admin" || r.Role_MSTR.RoleName == "Sub Admin").ToList();
                            foreach (var item in mailRec)
                            {
                                MailMessage mail = new MailMessage();
                                mail.To.Add(item.EmailId);
                                mail.From = new MailAddress("sinhamarketingmadhu@gmail.com", "Sinha Marketing");
                                mail.Subject = "Ice Cream Demand";
                                string body = "";
                                body = "Retailer Code-" + ret.RetailerCode + "submitted ice cream demand with deposite of"
                                    + productDemand.Deposite + "in bank" + productDemand.Bank_MSTR.Name;

                                mail.Body = body;
                                mail.BodyEncoding = System.Text.Encoding.UTF8;
                                mail.IsBodyHtml = true;
                                SmtpClient client = new SmtpClient();
                                client.Credentials = new System.Net.NetworkCredential("sinhamarketingmadhu@gmail.com", "Sinha@1234");
                                client.Port = 587;
                                client.Host = "smtp.gmail.com";
                                client.EnableSsl = true;
                                try
                                {
                                    client.Send(mail);
                                    string mobileNo = Convert.ToString(item.MobileNo);
                                    //tc.sendSMS(mobileNo, body);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }

                        var depositeMilkDemand = productDemand.Deposite;
                        var totalDemandSMS = model.productListDetails.Where(r => !(r.Amount == 0 || r.Amount == null)).Count();
                        var RetMobNo = ret.MobileNo;
                        int retId = Convert.ToInt32(ret.Id);
                       // GetRetailerClosing clo = new GetRetailerClosing();
                        var closing = GetRetailerIceCreamClosingDetails(retId, areaId);
                        closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == ret.Id).FirstOrDefault().OpeningBalance ?? 0;



                        scope.Complete();

                        // =====================================================================================================


                        //====================================SEND SMS TO RETAILER======================================================

                        string body1 = "";
                        body1 = "YOUR DEMAND WITH DEPOSIT OF RS" + depositeMilkDemand + " " + "AND ICE CREAM " + totalDemandSMS + " ITEM . AND VALUE OF ICE CREAM IS RS " + (amount + vat) + " SUBMITTED SUCCESSFULLYNOW YOUR BALANCE IS Rs." + Convert.ToString(closing);
                        string mobileNo1 = Convert.ToString(ret.MobileNo);
                        //tc.sendSMS(mobileNo1, body1);
                        //=======================================================================================================



                        return RedirectToAction("CreateIceCreamDemand", new { Msg = "Ice Cream Order Saved Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateIceCreamDemand", new { Err = "Ice Cream Order Creation Failed...." });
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
                var closing = GetRetailerIceCreamClosingDetails(retid, areaId);
                //closing = closing ;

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

        private decimal? GetRetailerIceCreamClosingDetails(int retailerId, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            //var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                //  var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                //  var milkDemand = db..Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var IceDemand = db.IceCreamDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId);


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
                                      //  && (row.IceCreamDemand.DateTime < DateFrom)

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

                //var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                //  var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (totDepo - prodAmo);

                return OpeningBalanceFinal;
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



        public ActionResult EditIceCreamDemand(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                int areaId = Convert.ToInt32(Session["areaid"]);
                ProductDemandModelView model = new ProductDemandModelView();
                List<ProductList> productList = new List<ProductList>();
                var demand = db.IceCreamDemands.Where(r => r.Id == id).FirstOrDefault();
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
                    return RedirectToAction("IceCreamDemandListShow", new { Err = "This Transaction is not editable" });
                }

                model.InvoiceNo = demand.InvoiceNo;
                model.CreatedOn = demand.CreatedOn;
                model.Id = demand.Id;
                model.BankId = demand.BankId;
                GetRetailerClosing clo = new GetRetailerClosing();
                var retId = Convert.ToInt32(demand.RetailerId);
                var area = Convert.ToInt32(areaId);
                var closing = GetRetailerIceCreamClosingDetails(retId, area);
                //var closing = clo.GetRetailerClosingDetails(demand.RetailerId, areaId);
                //closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == demand.RetailerId).FirstOrDefault().OpeningBalance ?? 0;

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


                var demandDetails = db.IceCreamDemandDetails.Where(r => r.IceDemandId == demand.Id).ToList();
                model.OnlyProductDemand = demandDetails.Sum(r => r.Amount);
                model.VatTotal = demandDetails.Sum(r => r.Gst);
                model.GrandDemand = demandDetails.Sum(s => s.Amount) + demandDetails.Sum(r => r.Gst);
                var productDatails = db.IceCreamProducts.Where(r => r.AreaId == areaId).ToList();

                foreach (var item1 in productDatails)
                {
                    var final = demandDetails.Where(r => r.IceProductId == item1.Id).FirstOrDefault();
                    if (final != null)
                    {
                        productList.Add(new ProductList
                        {
                            DSR = final.IceCreamProduct.DsrPosition,
                            Product = item1.IceCreamType_MSTR.Icecream_Type + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            ProductDemandId = final.IceDemandId,
                            ProductId = final.IceProductId,
                            Rate = final.Rate,
                            ProductVat = final.Gst,
                            VatUnit = final.GstPercentage,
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
                            Product = item1.IceCreamType_MSTR.Icecream_Type + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            Rate = item1.RetailerPriceB,
                            VatUnit = item1.Vat,
                            ProductId = item1.Id
                        });
                    }
                }
                model.OpeningBalance = model.ClosingBalance + demandDetails.Sum(s => s.Amount) + demandDetails.Sum(s => s.Gst);
                model.productListDetails = productList.OrderBy(o => o.DSR).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditIceCreamDemand(ProductDemandModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var roleId = Convert.ToInt32(Session["RoleId"]);
                var scope = new System.Transactions.TransactionScope(
            TransactionScopeOption.RequiresNew,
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
                        var demand = db.IceCreamDemands.Where(r => r.Id == model.Id).FirstOrDefault();
                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.OnlyProductDemand;
                        demand.TotalGST = model.VatTotal;
                        demand.InvoiceNo = model.InvoiceNo;

                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("IceCreamDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit * -1) - chkCreditLimit.Amount);
                                if (DateTime.Today.AddDays(1) == demand.DateTime)
                                {
                                    if (cLimit >= model.ClosingBalance)
                                    {
                                        return RedirectToAction("CreateIceCreamDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                    }
                                }

                            
                            }

                         
                        }

                        var demandDetails = db.IceCreamDemandDetails.Where(r => r.IceDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            db.IceCreamDemandDetails.Remove(item);
                        }

                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        var productDetails = db.IceCreamProducts.ToList();
                        decimal? amount = 0;
                        decimal? vat = 0;
                        foreach (var item in model.productListDetails)
                        {
                            if (!(item.Amount == 0 || item.Amount == null))
                            {
                                IceCreamDemandDetail productDemandDetail = new IceCreamDemandDetail();
                                productDemandDetail.IceDemandId = model.Id;
                                productDemandDetail.IceProductId = item.ProductId;
                                productDemandDetail.GstPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productDemandDetail.Gst = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.TripId = model.Trip;
                                db.IceCreamDemandDetails.Add(productDemandDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                productDemandDetail.IceCreamProduct.OpeningStock = opStock - item.Demand;
                                amount = amount + productDemandDetail.Amount;
                                vat = vat + productDemandDetail.Gst;
                            }
                        }
                        demand.TotalDemand = amount;
                        demand.TotalGST = vat;
                        db.SaveChanges();

                        scope.Complete();
                        return RedirectToAction("IceCreamDemandListShow", new { Msg = "Ice Cream Order Edited Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("IceCreamDemandListShow", new { id = model.Id, Err = "Ice Cream Order Edit is Failed...." });
                    }
                }

            }
        }

        public ActionResult EditIceCreamDemandNew(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                ProductDemandModelView model = new ProductDemandModelView();
                List<ProductList> productList = new List<ProductList>();
                var demand = db.IceCreamDemands.Where(r => r.Id == id).FirstOrDefault();
                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;

                var roleId = Convert.ToInt32(Session["RoleId"]);
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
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
                model.OpeningBalance = demand.Retailer_MSTR.ClosingBalance + demand.TotalDemand + demand.TotalGST;
                model.Date = demand.Date;
                model.Trip = demand.Trip;
                model.TripName = db.Trip_MSTR.Where(r => r.Id == demand.Trip).Select(r => r.TripDescription).FirstOrDefault();
                model.RetailerName = demand.Retailer_MSTR.RetailerName;
                model.RetailerCode = demand.Retailer_MSTR.RetailerCode;
                model.RetailerId = demand.RetailerId;

                var demandDetails = db.IceCreamDemandDetails.Where(r => r.IceDemandId == demand.Id).ToList();
                model.OnlyProductDemand = demandDetails.Sum(r => r.Amount);
                model.VatTotal = demandDetails.Sum(r => r.Gst);
                model.GrandDemand = demandDetails.Sum(s => s.Amount) + demandDetails.Sum(r => r.Gst);
                var productDatails = db.IceCreamProducts.Where(r => r.AreaId == areaId).ToList();

                foreach (var item1 in productDatails)
                {
                    var final = demandDetails.Where(r => r.IceDemandId == item1.Id).FirstOrDefault();
                    if (final != null)
                    {
                        productList.Add(new ProductList
                        {
                            DSR = final.IceCreamProduct.DsrPosition,
                            Product = item1.IceCreamType_MSTR.Icecream_Type + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            ProductDemandId = final.IceDemandId,
                            ProductId = final.IceProductId,
                            Rate = item1.RetailerPriceB,
                            ProductVat = final.Gst,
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
                            Product = item1.IceCreamType_MSTR.Icecream_Type + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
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
        public ActionResult EditIceCreamDemandNew(ProductDemandModelView model)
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
                        var demand = db.IceCreamDemands.Where(r => r.Id == model.Id).FirstOrDefault();
                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.OnlyProductDemand;
                        demand.TotalGST = model.VatTotal;

                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("IceCreamDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit * -1) - chkCreditLimit.Amount);
                                if (DateTime.Today.AddDays(1) == demand.DateTime)
                                {
                                    if (cLimit >= model.ClosingBalance)
                                    {
                                        return RedirectToAction("CreateIceCreamDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                    }
                                }

                            }

                        }

                        var demandDetails = db.IceCreamDemandDetails.Where(r => r.IceDemandId == model.Id).ToList();

                        foreach (var item in demandDetails)
                        {
                            db.IceCreamDemandDetails.Remove(item);
                        }

                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        foreach (var item in model.productListDetails)
                        {
                            if (!(item.Amount == 0 || item.Amount == null))
                            {
                                IceCreamDemandDetail productDemandDetail = new IceCreamDemandDetail();
                                productDemandDetail.IceDemandId = model.Id;
                                productDemandDetail.IceProductId = item.ProductId;
                                productDemandDetail.GstPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productDemandDetail.Gst = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productDemandDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.TripId = model.Trip;
                                db.IceCreamDemandDetails.Add(productDemandDetail);
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("IceCreamDemandListShow", new { Msg = "Product Order Edited Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });
                        //return RedirectToAction("ProductDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Product Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("IceCreamDemandListShow", new { id = model.Id, Err = "Product Order Edit is Failed...." });
                    }
                }

            }
        }
        #endregion

        #region ICECREAM PURCHASE
        public ActionResult IceCreamPurchaseListShow(string Msg, string Err, string date)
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
        public ActionResult IceCreamPurchaseList(int partyId, string dateFrom, string DateTo, string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }

            int AreaId = Convert.ToInt32(Session["areaid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                List<ProductPurchaseModelView> model = new List<ProductPurchaseModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                if (partyId == 10000000)
                {
                    var productPurchase = db.IceCreamPurchases.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).ToList();
                    foreach (var item in productPurchase)
                    {
                        model.Add(new ProductPurchaseModelView
                        {
                            Id = item.Id,
                            PartyName = item.Party_MSTR.Name,
                            ChallanNo = item.ChallanNo,
                            TotalDemand = item.GrandTotal,
                            Date = item.Date
                        });
                    }
                }

                else
                {
                    var productPurchase = db.IceCreamPurchases.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo && r.PartyId == partyId).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).ToList();
                    foreach (var item in productPurchase)
                    {
                        model.Add(new ProductPurchaseModelView
                        {
                            Id = item.Id,
                            PartyName = item.Party_MSTR.Name,
                            ChallanNo = item.ChallanNo,
                            TotalDemand = item.GrandTotal,
                            Date = item.Date
                        });
                    }
                }
                return View(model);
            }
        }
        public ActionResult CreateIceCreamPurchase(ProductPurchaseModelView model, string Msg, string Err)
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
                List<PurchaseProductList> productList = new List<PurchaseProductList>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                var lastTransaction = db.IceCreamPurchases.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                if (lastTransaction == null)
                { model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                else { model.Date = lastTransaction.Date; }



                var productDatails = db.IceCreamProducts.Where(r => r.AreaId == areaId && r.IsActive==true).OrderBy(o => o.DsrPosition).ToList();
                foreach (var item in productDatails)
                {
                    productList.Add(new PurchaseProductList
                    {
                        Product = item.IceCreamType_MSTR.Icecream_Type + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                        Rate = item.PurchasePriceB,
                        VatUnit = item.Vat,
                        ProductId = item.Id
                    });
                }
                model.purchaseProductListDetails = productList;
                return View(model);
            }

        }

        [HttpPost]
        public ActionResult CreateIceCreamPurchase(ProductPurchaseModelView model)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var chk = db.IceCreamPurchases.Any(s => s.ChallanNo == model.ChallanNo);
                if (chk == true)
                {
                    return RedirectToAction("CreateIceCreamPurchase", new { Msg = "Challan No. Already Exist" });

                }
                var roleId = Convert.ToInt32(Session["RoleId"]);
                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);
                if (demDate > tomorrow)
                {
                    return RedirectToAction("CreateIceCreamPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateIceCreamPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        IceCreamPurchase productPurchase = new IceCreamPurchase();
                        productPurchase.PartyId = model.PartyId;
                        productPurchase.AreaId = areaId;
                        productPurchase.FyId = fYear;
                        productPurchase.ChallanNo = model.ChallanNo;
                        productPurchase.CreatedBy = 1;
                        productPurchase.CreatedOn = DateTime.Now;
                        productPurchase.Date = model.Date;
                        productPurchase.OpeningBalance = party.OpeningBalance - model.GrandTotal;
                        productPurchase.GrandTotal = model.GrandTotal;
                        productPurchase.TotalGst = model.TotalVat;
                        productPurchase.TotalDemand = model.TotalDemand;
                        productPurchase.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.IceCreamPurchases.Add(productPurchase);
                        db.SaveChanges();


                        party.OpeningBalance = party.OpeningBalance - model.GrandTotal;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var productDetails = db.IceCreamProducts.ToList();
                        foreach (var item in model.purchaseProductListDetails)
                        {
                            if (!(item.Demand == 0 || item.Demand == null))
                            {
                                IceCreamPurchaseDetail productPurchaseDetail = new IceCreamPurchaseDetail();
                                productPurchaseDetail.IceCreamPurchaseId = productPurchase.Id;
                                productPurchaseDetail.IceProductId = item.ProductId;
                                productPurchaseDetail.Rate = item.Rate;
                                productPurchaseDetail.Gst = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productPurchaseDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productPurchaseDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productPurchaseDetail.GstPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                db.IceCreamPurchaseDetails.Add(productPurchaseDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                productPurchaseDetail.IceCreamProduct.OpeningStock = opStock + item.Demand;
                            }
                        }
                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("CreateIceCreamPurchase", new { Msg = "Product Purchase Order Saved Successfully...." });

                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateIceCreamPurchase", new { Msg = "Product Purchase Order Failed...." });
                    }
                }
            }
        }

        public ActionResult EditIceCreamPurchase(int id, string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);
                ProductPurchaseModelView model = new ProductPurchaseModelView();
                List<PurchaseProductList> purchaseProductList = new List<PurchaseProductList>();

                var purchase1 = db.IceCreamPurchases.Where(r => r.Id == id).FirstOrDefault();
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = purchase1.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateIceCreamPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("IceCreamPurchaseList", new { partyId = 10000000, dateFrom = purchase1.Date, DateTo = purchase1.Date, Err = "This Transaction is not editable" });
                }


                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;


                var purchase = db.IceCreamPurchases.Where(r => r.Id == id).FirstOrDefault();
                model.Id = purchase.Id;
                model.ChallanNo = purchase.ChallanNo;
                model.Date = purchase.Date;
                model.PartyId = purchase.PartyId;
                model.TotalDemand = purchase.TotalDemand;
                model.TotalVat = purchase.TotalGst;
                model.GrandTotal = purchase.GrandTotal;
                model.PartyName = purchase.Party_MSTR.PartyCode + "-" + purchase.Party_MSTR.Name;

                var purchaseDetails = db.IceCreamPurchaseDetails.Where(r => r.IceCreamPurchaseId == purchase.Id).ToList();
                var productDatails = db.IceCreamProducts.Where(r => r.AreaId == areaId).OrderBy(o => o.DsrPosition).ToList();
                foreach (var item in productDatails)
                {
                    var final = purchaseDetails.Where(r => r.IceProductId == item.Id).FirstOrDefault();
                    if (final != null)
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.IceCreamType_MSTR.Icecream_Type + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            PurchaseProductId = final.IceCreamPurchaseId,
                            ProductId = final.IceProductId,
                            Rate = final.Rate,
                            ProductVat = final.Gst,
                            VatUnit = item.Vat,
                            Demand = final.Demand,
                            Amount = final.Amount,
                        });
                    }

                    else
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.IceCreamType_MSTR.Icecream_Type + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            ProductId = item.Id,
                            Rate = item.PurchasePriceB,
                            VatUnit = item.Vat,
                        });
                    }
                }

                model.purchaseProductListDetails = purchaseProductList;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditIceCreamPurchase(ProductPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        var demand = db.IceCreamPurchases.Where(r => r.Id == model.Id).FirstOrDefault();
                        var op = demand.OpeningBalance;
                        var preDemand = demand.GrandTotal;
                        demand.ChallanNo = model.ChallanNo;
                        demand.OpeningBalance = (op + preDemand) - model.GrandTotal;
                        demand.TotalDemand = model.TotalDemand;
                        demand.TotalGst = model.TotalVat;
                        demand.GrandTotal = model.GrandTotal;
                        demand.ModifiedBy = 1;
                        demand.ModifiedOn = DateTime.Now;

                        var purchaseDetails = db.IceCreamPurchaseDetails.Where(r => r.IceCreamPurchaseId == model.Id).ToList();
                        foreach (var item in purchaseDetails)
                        {
                            db.IceCreamPurchaseDetails.Remove(item);
                        }

                        party.OpeningBalance = (party.OpeningBalance + preDemand) - model.GrandTotal;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var productDetails = db.IceCreamProducts.Where(r => r.AreaId == areaId).ToList();
                        foreach (var item in model.purchaseProductListDetails)
                        {
                            if (!(item.Demand == 0 || item.Demand == null))
                            {
                                IceCreamPurchaseDetail productPurchaseDetail = new IceCreamPurchaseDetail();
                                productPurchaseDetail.IceCreamPurchaseId = model.Id;
                                productPurchaseDetail.IceProductId = item.ProductId;
                                //  productPurchaseDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productPurchaseDetail.GstPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productPurchaseDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productPurchaseDetail.Gst = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productPurchaseDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                //  productPurchaseDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productPurchaseDetail.Rate = item.Rate;
                                db.IceCreamPurchaseDetails.Add(productPurchaseDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                decimal? openingStock = (opStock + productPurchaseDetail.Demand) ?? 0;
                                var proDet = productDetails.Where(r => r.Id == item.ProductId).FirstOrDefault();
                                proDet.OpeningStock = openingStock;
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("IceCreamPurchaseListShow", new { Msg = "Product Purchase Edited Successfully", date = model.Date });
                        // return RedirectToAction("ProductPurchaseList", new { partyId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditIceCreamPurchase", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
                    }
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

            }
        }

        public ActionResult EditIceCreamPurchaseNew(int id, string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                ProductPurchaseModelView model = new ProductPurchaseModelView();
                List<PurchaseProductList> purchaseProductList = new List<PurchaseProductList>();
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;


                var purchase = db.IceCreamPurchases.Where(r => r.Id == id).FirstOrDefault();
                model.Id = purchase.Id;
                model.ChallanNo = purchase.ChallanNo;
                model.Date = purchase.Date;
                model.PartyId = purchase.PartyId;
                model.TotalDemand = purchase.TotalDemand;
                model.TotalVat = purchase.TotalGst;
                model.GrandTotal = purchase.GrandTotal;
                model.PartyName = purchase.Party_MSTR.PartyCode + "-" + purchase.Party_MSTR.Name;

                var purchaseDetails = db.IceCreamPurchaseDetails.Where(r => r.IceCreamPurchaseId == purchase.Id).ToList();
                var productDatails = db.IceCreamProducts.Where(r => r.AreaId == areaId).OrderBy(o => o.DsrPosition).ToList();
                foreach (var item in productDatails)
                {
                    var final = purchaseDetails.Where(r => r.IceProductId == item.Id).FirstOrDefault();
                    if (final != null)
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.IceCreamType_MSTR.Icecream_Type + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            PurchaseProductId = final.IceCreamPurchaseId,
                            ProductId = final.IceProductId,
                            // Rate = final.Rate,
                            Rate = item.PurchasePriceB,
                            ProductVat = final.Gst,
                            VatUnit = item.Vat,
                            Demand = final.Demand,
                            Amount = final.Amount,
                        });
                    }

                    else
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.IceCreamType_MSTR.Icecream_Type + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            ProductId = item.Id,
                            Rate = item.PurchasePriceB,
                            VatUnit = item.Vat,
                        });
                    }
                }

                model.purchaseProductListDetails = purchaseProductList;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditIceCreamPurchaseNew(ProductPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        var demand = db.IceCreamPurchases.Where(r => r.Id == model.Id).FirstOrDefault();
                        var op = demand.OpeningBalance;
                        var preDemand = demand.GrandTotal;
                        demand.ChallanNo = model.ChallanNo;
                        demand.OpeningBalance = (op + preDemand) - model.GrandTotal;
                        demand.TotalDemand = model.TotalDemand;
                        demand.TotalGst = model.TotalVat;
                        demand.GrandTotal = model.GrandTotal;
                        demand.ModifiedBy = 1;
                        demand.ModifiedOn = DateTime.Now;

                        var purchaseDetails = db.IceCreamPurchaseDetails.Where(r => r.IceCreamPurchaseId == model.Id).ToList();
                        foreach (var item in purchaseDetails)
                        {
                            db.IceCreamPurchaseDetails.Remove(item);
                        }

                        party.OpeningBalance = (party.OpeningBalance + preDemand) - model.GrandTotal;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();
                        foreach (var item in model.purchaseProductListDetails)
                        {
                            if (!(item.Demand == 0 || item.Demand == null))
                            {
                                IceCreamPurchaseDetail productPurchaseDetail = new IceCreamPurchaseDetail();
                                productPurchaseDetail.IceCreamPurchaseId = model.Id;
                                productPurchaseDetail.IceProductId = item.ProductId;
                                //  productPurchaseDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productPurchaseDetail.GstPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productPurchaseDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productPurchaseDetail.Gst = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productPurchaseDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                //    productPurchaseDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productPurchaseDetail.Rate = item.Rate;
                                db.IceCreamPurchaseDetails.Add(productPurchaseDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                decimal? openingStock = (opStock + productPurchaseDetail.Demand) ?? 0;
                                var proDet = productDetails.Where(r => r.Id == item.ProductId).FirstOrDefault();
                                proDet.OpeningStock = openingStock;
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("IceCreamPurchaseListShow", new { Msg = "Product Purchase Edited Successfully", date = model.Date });
                        // return RedirectToAction("ProductPurchaseList", new { partyId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditIceCreamPurchaseNew", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
                    }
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

            }
        }

        public JsonResult ChkDupInv(string invoice)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var chk = db.IceCreamPurchases.Any(s => s.ChallanNo == invoice);
                return Json(chk, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion


        #region TRIP ADJUSTMENT
        public ActionResult IceCreamTripAdjustment()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                List<SalesProductList> List = new List<SalesProductList>();
                var Product = db.IceCreamProducts.Where(r => r.IsActive == true && r.AreaId == areaId).ToList();
                foreach (var item in Product)
                {
                    List.Add(new SalesProductList
                    {
                        Value = item.Id,
                        Text = item.IceCreamType_MSTR.Icecream_Type + "-" + item.PackSize + " " + item.PackUnit_MSTR.Description

                    });
                }

                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Zone
                }).ToList();


                ViewBag.zone = Zone;
                ViewBag.product = List;
                return View();
            }
        }


        public ActionResult TripAdjustIceCream(string date, int zoneId, int tripId, int productId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                TripAdjustmentModelView model = new TripAdjustmentModelView();
                List<ProductTripAdjustment> List = new List<ProductTripAdjustment>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var salesDetails = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(r => r.IceProductId == productId && r.TripId == tripId && r.IceCreamDemand.Retailer_MSTR.ZoneCode == zoneId &&
                                                   r.IceCreamDemand.AreaId == areaId &&
                                                   r.IceCreamDemand.FyId == fYear &&
                                                   r.IceCreamDemand.DateTime == Date).Select(s => new ProductTripAdjustment
                                                   {
                                                       RetailerCode = s.IceCreamDemand.Retailer_MSTR.RetailerCode,
                                                       ZoneName = s.IceCreamDemand.Retailer_MSTR.Zone_MSTR.Zone,
                                                       Place = s.IceCreamDemand.Retailer_MSTR.Address,
                                                       TotalDemand = s.Demand,
                                                       TotalSupply = s.Demand,
                                                       DemandId = s.IceProductId
                                                   }).ToList();

                model.adjustProduct = salesDetails;
                model.ProductId = productId;
                model.TimeDate = Date;
                model.ZoneId = zoneId;
                model.TripId = tripId;
                return View(model);

            }
        }


        [HttpPost]
        public ActionResult AdjustTripForIceCream(TripAdjustmentModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                List<SalesProductList> List = new List<SalesProductList>();
                var DemandDetails = db.IceCreamDemandDetails.Where(r => r.IceCreamDemand.DateTime == model.TimeDate && r.IceProductId == model.ProductId && r.IceCreamDemand.Retailer_MSTR.ZoneCode == model.ZoneId && r.TripId == model.TripId).ToList();

                foreach (var item in model.adjustProduct)
                {
                    var demand = db.IceCreamDemands.Where(r => r.Id == item.DemandId).FirstOrDefault();
                    var proDem = DemandDetails.Where(r => r.IceDemandId == item.DemandId).FirstOrDefault();

                    if (item.TotalDemand != item.TotalSupply)
                    {
                        demand.ClosingBalance = (demand.ClosingBalance - proDem.Amount) + (item.TotalSupply * proDem.Rate);
                        demand.TotalDemand = (demand.TotalDemand - proDem.Amount) + (item.TotalSupply * proDem.Rate);
                        demand.TotalGST = (demand.TotalGST - proDem.Gst) + (((proDem.GstPercentage * proDem.Rate) / 100) * item.TotalSupply);
                        proDem.Demand = item.TotalSupply;
                        proDem.Amount = item.TotalSupply * proDem.Rate;
                        proDem.Gst = ((proDem.GstPercentage * proDem.Rate) / 100) * item.TotalSupply;

                        db.SaveChanges();
                    }
                }


                var Product = db.IceCreamProducts.Where(r => r.IsActive == true && r.AreaId == areaId).ToList();
                foreach (var item in Product)
                {
                    List.Add(new SalesProductList
                    {
                        Value = item.Id,
                        Text = item.IceCreamType_MSTR.Icecream_Type + "-" + item.PackSize + " " + item.PackUnit_MSTR.Description

                    });
                }

                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Zone
                }).ToList();


                ViewBag.zone = Zone;
                ViewBag.product = List;

                return View("IceCreamTripAdjustment");
            }
        }
        #endregion

    }
}
