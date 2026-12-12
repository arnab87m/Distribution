using DistributionManagement.Models;
using DistributionManagement.Models.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class DepositeController : Controller
    {

        public ActionResult DepositeListShow(string Msg, string Err, string date)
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

        public ActionResult DepositeList(int retailerId, string dateFrom, string DateTo, string Msg, string Err)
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
                int fYear = Convert.ToInt32(Session["fid"]);
                List<MilkDemandModelView> model = new List<MilkDemandModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                if (retailerId == 10000000)
                {
                    var milkDemand = db.MilkDemands.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo && r.TotalDemand == 0 && r.Deposite != 0).OrderByDescending(q => q.DateTime).ThenBy(t => t.Retailer_MSTR.RetailerCode).ToList();
                    foreach (var item in milkDemand)
                    {
                        model.Add(new MilkDemandModelView
                        {
                            RetailerCode = item.Retailer_MSTR.RetailerCode,
                            Id = item.Id,
                            RetailerName = item.Retailer_MSTR.RetailerName,
                            Zone = item.Retailer_MSTR.Zone_MSTR.Zone,
                            OpeningBalance = item.OpeningBalance,
                            ClosingBalance = item.ClosingBalance,
                            TripName = item.Trip_MSTR.TripDescription,
                            MrNo = item.MrNo,
                            Date = item.Date,
                            Deposite = item.Deposite == null ? 0 : item.Deposite,
                            TotalDemand = item.TotalDemand,
                        });
                    }
                }

                else
                {
                    var milkDemand = db.MilkDemands.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo && r.RetailerId == retailerId && r.TotalDemand == 0 && r.Deposite != 0).OrderByDescending(q => q.DateTime).ThenBy(t => t.Retailer_MSTR.RetailerCode).ToList();
                    foreach (var item in milkDemand)
                    {
                        model.Add(new MilkDemandModelView
                        {
                            RetailerCode = item.Retailer_MSTR.RetailerCode,
                            Id = item.Id,
                            RetailerName = item.Retailer_MSTR.RetailerName,
                            Zone = item.Retailer_MSTR.Zone_MSTR.Zone,
                            OpeningBalance = item.OpeningBalance,
                            ClosingBalance = item.ClosingBalance,
                            TripName = item.Trip_MSTR.TripDescription,
                            MrNo = item.MrNo,
                            Date = item.Date,
                            Deposite = item.Deposite == null ? 0 : item.Deposite,
                            TotalDemand = item.TotalDemand,
                        });
                    }

                }
                return View(model);
            }
        }


        public ActionResult CreateDeposite(MilkDemandModelView model, string Msg, string Err)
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
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userid = Convert.ToInt32(Session["userid"]);



                var lastTransaction = db.MilkDemands.Where(r => r.AreaId == areaId && r.CreatedBy == userid).OrderByDescending(q => q.Id).FirstOrDefault();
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

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripId
                }).ToList();
                ViewBag.Trip = trip;

                if (lastTransaction == null)
                { model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                else { model.Date = lastTransaction.Date; model.BankId = lastTransaction.BankId; }

                //model.GivenDate = DateTime.Today;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult CreateDeposite(MilkDemandModelView model)
        {
            int userId = Convert.ToInt32(Session["userid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            General tc = new General();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var roleId = Convert.ToInt32(Session["RoleId"]);

                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripId
                }).ToList();
                ViewBag.Trip = trip;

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

                var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();

                using (TransactionScope scope = new TransactionScope())
                {
                    var today = DateTime.Today;
                    if ((today- demDate).Days>2)
                    {
                        ViewBag.Error = "You haven't permission to create a deposite againest this retailer";
                    }
                    if ((demDate - today).Days > 2)
                    {
                        ViewBag.Error = "You haven't permission to create a deposite againest this retailer";
                    }
                    //decimal? totalDemand = 0;
                    var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId && r.IsActive == true).FirstOrDefault();
                    if (ret == null)
                    {
                        ViewBag.Error = "You haven't permission to create a deposite againest this retailer";
                    }


                    try
                    {

                        MilkDemand milkDemand = new MilkDemand();
                        milkDemand.AreaId = areaId;
                        milkDemand.FyId = fYear;
                        milkDemand.RetailerId = model.RetailerId;
                        milkDemand.OpeningBalance = model.OpeningBalance;
                        milkDemand.ClosingBalance = model.ClosingBalance;
                        milkDemand.Trip = model.Trip == null ? trip.FirstOrDefault().Id : model.Trip;
                        milkDemand.MrNo = model.MrNo;
                        milkDemand.Deposite = model.Deposite == null ? 0 : model.Deposite;
                        milkDemand.TotalDemand = model.GrandDemand == null ? 0 : model.GrandDemand;
                        milkDemand.CreatedBy = userId;
                        milkDemand.CreatedOn = DateTime.Now;
                        milkDemand.BankId = model.BankId;
                        milkDemand.Date = model.Date;
                        milkDemand.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                        db.MilkDemands.Add(milkDemand);
                        db.SaveChanges();


                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        db.SaveChanges();

                        var RetMobNo = ret.MobileNo;
                        //====================================SEND SMS TO RETAILER======================================================
                        GetRetailerClosing clo = new GetRetailerClosing();
                        var closing = clo.GetRetailerClosingDetails(ret.Id, areaId);
                        closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == ret.Id).FirstOrDefault().OpeningBalance ?? 0;
                        closing = Math.Round(Convert.ToDecimal(closing), 2);

                        string body1 = "";
                        //body1 = "YOUR DEMAND(Retailer Code:" + ret.RetailerCode + ") WITH DEPOSIT OF RS"
                        //    + depositeMilkDemand + " " + "AND MILK " + totalDemandSMS + " LT. AND  VALUE OF MILK IS RS " 
                        //    + totalDemand + " SUBMITTED SUCCESSFULLY NOW YOUR BALANCE IS Rs." + Convert.ToString(closing);

                        //body1 = "Your demand on " + model.Date + " of Mor-" + mor + " Eve-" + eve + " with deposit of Rs. " + depositeMilkDemand + " and closing balance Rs." + Convert.ToString(closing) + " submitted";
                        //body1 = "Dear " + ret.RetailerName + " your demand " + 0 + " with deposit of Rs " + milkDemand.Deposite + " placed and now your balance is " + Convert.ToString(closing);
                        body1 = "Dear " + ret.RetailerName + ",your deposit of Rs. " + milkDemand.Deposite + " on " + model.Date + " is received. Thanking You-SINHA MARKETING";
                        string mobileNo1 = Convert.ToString(RetMobNo);
                        
                        tc.sendSMSDeposit(mobileNo1, body1);
                        //=======================================================================================================

                        scope.Complete();
                        return RedirectToAction("CreateDeposite", new { Msg = "Deposit Saved Successfully for " + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateDeposite", new { Err = "Deposit Creation Failed for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                }
            }
        }

        public ActionResult EditDeposite(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? totalDemand = 0;
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);

                MilkDemandModelView model = new MilkDemandModelView();
                List<MilkTypeList> milkDemandDetail = new List<MilkTypeList>();

                var demand = db.MilkDemands.Where(r => r.Id == id).FirstOrDefault();






                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateDeposite", new { Msg = "You Are Not Able To Edit Deposite" + " " + model.Date });
                }

                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateDeposite", new { Err = "This Transaction is not editable" });
                }


                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;



                model.CreatedOn = demand.CreatedOn;
                model.Id = demand.Id;
                model.BankId = demand.BankId;
                model.ClosingBalance = demand.Retailer_MSTR.ClosingBalance;
                model.Deposite = demand.Deposite == null ? 0 : demand.Deposite;
                model.MrNo = demand.MrNo;
                model.OpeningBalance = (demand.Retailer_MSTR.ClosingBalance + demand.TotalDemand) - demand.Deposite;
                model.Date = demand.Date;
                model.Trip = demand.Trip;
                model.TripName = demand.Trip_MSTR.TripDescription;
                model.RetailerName = demand.Retailer_MSTR.RetailerName;
                model.RetailerCode = demand.Retailer_MSTR.RetailerCode;
                model.RetailerId = demand.RetailerId;
                model.Zone = demand.Retailer_MSTR.Zone_MSTR.ZoneCode + "-" + demand.Retailer_MSTR.Zone_MSTR.Zone;



                model.GrandDemand = totalDemand;
                model.milkList = milkDemandDetail.OrderBy(o => o.MilkTypeId).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditDeposite(MilkDemandModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                using (TransactionScope scope = new TransactionScope())
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    var roleId = Convert.ToInt32(Session["RoleId"]);
                    decimal? totalDemand = 0;
                    try
                    {
                        int userId = Convert.ToInt32(Session["userid"]);
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var demand = db.MilkDemands.Where(r => r.Id == model.Id).FirstOrDefault();

                        var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                        var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                        if (chkEdit == null)
                        {
                            return RedirectToAction("DepositeListShow", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                        }
                        if (DateTime.Now > editLimit)
                        {
                            return RedirectToAction("DepositeListShow", new { Err = "This Transaction is not editable" });
                        }

                   
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                    
                        var depositeRs = demand.Deposite;
                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.GrandDemand;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;



                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;
                        demand.TotalDemand = totalDemand;
                        db.SaveChanges();
                        int fYear = Convert.ToInt32(Session["fid"]);
                      

                      
                        if (depositeRs != model.Deposite)
                        {
                            int retId = Convert.ToInt32(ret.Id);
                            GetRetailerClosing clo = new GetRetailerClosing();
                            var closing = clo.GetRetailerClosingDetails(retId, areaId);
                            closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retId).FirstOrDefault().OpeningBalance ?? 0;

                        
                            var depositeDate = demand.Date;
                            //====================================SEND SMS TO RETAILER======================================================
                            General tc = new General();
                            string body1 = "";
                            body1 = "DEAR RETAILER CODE " + ret.RetailerCode + " YOUR PAYMENT OF DATED " + depositeDate + " WAS EDITED FROM RS " + depositeRs + " TO RS " + model.Deposite;

                           // body1 = "Your payment of dated " + depositeDate + " was edited from Rs. " + depositeRs + " to Rs. " + model.Deposite + " now your balance is Rs." + Convert.ToString(closing);
                            string mobileNo1 = Convert.ToString(ret.MobileNo);
                            tc.sendSMSEdit(mobileNo1, body1);
                            //=======================================================================================================

                        }
                        scope.Complete();
                        return RedirectToAction("DepositeListShow", new { Msg = "Deposite Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("DepositeListShow", new { id = model.Id, Err = "Deposite Edit is Failed" });
                    }
                }

            }
        }

        public ActionResult DepositList(string Msg, string Err)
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
                var depositList = db.MilkDemands.Where(r => r.TotalDemand == 0).ToList();

                return View(depositList);
            }
        }


        public ActionResult RetailerDetails(string code)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            MilkDemandModelView model = new MilkDemandModelView();
            List<MilkTypeList> milkTypeList = new List<MilkTypeList>();
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userid = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var lastTransaction = db.MilkDemands.Where(r => r.AreaId == areaId && r.CreatedBy == userid).OrderByDescending(q => q.Id).FirstOrDefault();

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
                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripId
                }).OrderBy(r => r.Name.Trim()).ToList();
                ViewBag.Trip = trip;


                int fYear = Convert.ToInt32(Session["fid"]);

                var detailRetail = db.Retailer_MSTR.Where(r => r.RetailerCode == code && r.AreaId == areaId).FirstOrDefault();
                int retid = Convert.ToInt32(detailRetail.Id);
                //string DateTran=lastTransaction.Date;
                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(retid, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retid).FirstOrDefault().OpeningBalance ?? 0;

                decimal? getCloDtls = closing;

                model.Zone = detailRetail.Zone_MSTR.ZoneCode + "-" + detailRetail.Zone_MSTR.Zone;
                //model.ClosingBalance = detailRetail.ClosingBalance;
                //model.OpeningBalance = detailRetail.ClosingBalance;
                model.ClosingBalance = getCloDtls;
                model.OpeningBalance = getCloDtls;
                model.TripName = db.Trip_MSTR.Where(r => r.Id == detailRetail.TripId).Select(s => s.TripId).FirstOrDefault();
                model.RetailerId = detailRetail.Id;
                model.RetailerName = detailRetail.RetailerName;
                model.RetailerCode = code;
                model.Trip = detailRetail.TripId;

                if (lastTransaction == null)
                {
                    model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    model.BankId = Bank.Select(s => s.Id).FirstOrDefault();
                }
                else
                {
                    model.Date = lastTransaction.Date;
                    model.BankId = lastTransaction.BankId;

                }

                model.milkList = milkTypeList;
                return View("CreateDeposite", model);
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
        //        //   var productDemand = db.ProductDemandDetails.Where(row => row.ProductDemand.AreaId == areaId && row.ProductDemand.RetailerId == retailerId && (row.ProductDemand.DateTime < DateFrom)).ToList();
        //        var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));

        //        var details = db.MilkDemandDetails.Where(row =>
        //                                    row.MilkDemand.AreaId == areaId
        //                                       // && row.MilkDemand.FyId == fYear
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

        //        //  var prodAmoOnly = productDemand.Sum(s => s.Amount) ?? 0;
        //        var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

        //        var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

        //        //  var prodAmo = prodAmoOnly + prodAmoVat;
        //        var prodAmo = getProPurAmo.Sum(s => s.ProductAmount);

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
    }
}
