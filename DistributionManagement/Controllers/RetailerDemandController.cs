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
    public class RetailerDemandController : Controller
    {
        //
        // GET: /RetailerDemand/



        #region RETAILER MILK DEMAND
        public ActionResult RetailerMilkDemandList(string Msg, string Err)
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
            int userId = Convert.ToInt32(Session["userid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerCode = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.RetailerCode).FirstOrDefault();
                var detailRetail = db.Retailer_MSTR.Where(r => r.RetailerCode == retailerCode && r.AreaId == AreaId).FirstOrDefault();
                int fYear = Convert.ToInt32(Session["fid"]);
                List<MilkDemandModelView> model = new List<MilkDemandModelView>();
                var milkDemand = db.MilkDemands.Where(r => r.AreaId == AreaId && r.FyId == fYear && r.RetailerId == detailRetail.Id).OrderByDescending(q => q.DateTime).ToList();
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
                return View(model);
            }
        }
        public ActionResult RetailerMilkDemand(string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            MilkDemandModelView model = new MilkDemandModelView();
            List<MilkTypeList> milkTypeList = new List<MilkTypeList>();
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            int fyear = Convert.ToInt32(Session["fid"]);
            var roleId = Convert.ToInt32(Session["RoleId"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var time = DateTime.Now.Hour;

                if (time >= 15)
                {
                    return RedirectToAction("RetailerMilkDemandList", new { Err = "Milk Demand For Today is CLOSED...." });
                }

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripId
                }).OrderBy(r => r.Name.Trim()).ToList();
                ViewBag.Trip = trip;
                var retailerCode = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.RetailerCode).FirstOrDefault();
                var detailRetail = db.Retailer_MSTR.Where(r => r.RetailerCode == retailerCode && r.AreaId == areaId).FirstOrDefault();

                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId && r.Id == detailRetail.BankId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;
                var lastTransaction = db.MilkDemands.Where(r => r.AreaId == areaId && r.RetailerId == detailRetail.Id).OrderByDescending(q => q.Id).FirstOrDefault();
                var nxtDay = DateTime.Today.AddDays(1);
                var retId = Convert.ToInt32(detailRetail.Id);

                model.Zone = detailRetail.Zone_MSTR.ZoneCode + "-" + detailRetail.Zone_MSTR.Zone;

                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(retId, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retId).FirstOrDefault().OpeningBalance ?? 0;

                model.ClosingBalance = closing;
                model.OpeningBalance = closing;
                model.TripName = db.Trip_MSTR.Where(r => r.Id == detailRetail.TripId).Select(s => s.TripId).FirstOrDefault();
                model.RetailerId = detailRetail.Id;
                model.RetailerName = detailRetail.RetailerName;
                model.RetailerCode = retailerCode;
                model.Trip = detailRetail.TripId;
                model.Date = nxtDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                if (lastTransaction == null)
                {
                    model.BankId = Bank.Select(s => s.Id).FirstOrDefault();
                }
                else
                {

                    model.BankId = lastTransaction.BankId;

                }

                var milkDetails = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == detailRetail.ZoneCode).OrderBy(o => o.MilkCode).ToList();
                foreach (var item in milkDetails)
                {
                    milkTypeList.Add(new MilkTypeList
                    {
                        MilkType = item.MilkType_MSTR.MilkType,
                        Rate = item.RetailerPrice,
                        MilkTypeId = item.MilkType_MSTR.Id
                    });
                }
                model.milkList = milkTypeList;
                // var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                //model.ClosingWithCredit= model.ClosingBalance
                return View(model);
            }
        }
        [HttpPost]
        public ActionResult RetailerMilkDemand(MilkDemandModelView model)
        {
            int userId = Convert.ToInt32(Session["userid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            var roleId = Convert.ToInt32(Session["RoleId"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";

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
                using (TransactionScope scope = new TransactionScope())
                {
                    var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                    var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                    var checkcodeDuplicate = db.MilkDemands.Where(c => c.AreaId == areaId && c.RetailerId == model.RetailerId && c.Trip == model.Trip && c.Date == model.Date).ToList();
                    if (checkcodeDuplicate.Count() > 0)
                    {
                        ViewBag.focus = 1;
                        ViewBag.Error = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip ";
                        return View(model);
                    }

                    try
                    {
                        var entryDt = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var yr = entryDt.Year;
                        if (entryDt.Month < 4)
                        {
                            yr = entryDt.Year - 1;
                        }
                        var startDt = "01/04/" + yr;
                        var dateTime = DateTime.ParseExact(startDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var totalMilkDemand = db.MilkDemands.Where(r => r.AreaId == areaId && r.DateTime >= dateTime);
                        int invoiceNo = totalMilkDemand.Max(r => r.InvoiceNo) == null ? 1 : (int)(totalMilkDemand.Max(r => r.InvoiceNo) + 1);

                        MilkDemand milkDemand = new MilkDemand();
                        milkDemand.AreaId = areaId;
                        milkDemand.FyId = fYear;
                        milkDemand.RetailerId = model.RetailerId;
                        milkDemand.OpeningBalance = model.OpeningBalance;
                        milkDemand.ClosingBalance = model.ClosingBalance;
                        milkDemand.Trip = model.Trip;
                        milkDemand.MrNo = model.MrNo;
                        milkDemand.Deposite = model.Deposite == null ? 0 : model.Deposite;
                        milkDemand.TotalDemand = model.GrandDemand == null ? 0 : model.GrandDemand;
                        milkDemand.CreatedBy = userId;
                        milkDemand.CreatedOn = DateTime.Now;
                        milkDemand.BankId = model.BankId;
                        milkDemand.Date = model.Date;
                        milkDemand.InvoiceNo = invoiceNo;
                        milkDemand.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                        db.MilkDemands.Add(milkDemand);
                        db.SaveChanges();


                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        GetRetailerClosing clo = new GetRetailerClosing();
                        var closing = clo.GetRetailerClosingDetails(model.RetailerId, areaId);
                        closing = (closing + (db.FYear_OpeningBalance.Where(r => r.RetailerId == model.RetailerId).FirstOrDefault().OpeningBalance ?? 0));

                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();

                            if (chkCreditLimit.Status == true)
                            {
                                var cLimit = ((chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount) * -1) - (ret.CreditLimit == null ? 0 : ret.CreditLimit);
                                if (cLimit >= closing)
                                {
                                    return RedirectToAction("RetailerMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= closing)
                                {
                                    return RedirectToAction("RetailerMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }


                        }

                        //if (RoleName.Trim() != "Super Admin")
                        //{
                        //    var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                        //    if (chkCreditLimit.Status == false)
                        //    {
                        //        var cLimit = ret.CreditLimit * -1;
                        //        if (cLimit >= ret.ClosingBalance)
                        //        {
                        //            return RedirectToAction("RetailerMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                        //        }
                        //    }

                        //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                        //if (chkCreditLimit.Allow == 1)
                        //{
                        //    var cLimit = ret.CreditLimit * -1;
                        //    if (cLimit >= ret.ClosingBalance)
                        //    {

                        //        return RedirectToAction("RetailerMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                        //    }
                        //}
                        //}
                        decimal? totalDemand = 0;
                        var mor = "";
                        var eve = "";
                        foreach (var item in model.milkList)
                        {
                            if (item.Amount != 0)
                            {
                                MilkDemandDetail milkDemandDetail = new MilkDemandDetail();
                                milkDemandDetail.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                                milkDemandDetail.MilkDemandId = milkDemand.Id;
                                milkDemandDetail.TripId = model.Trip;
                                milkDemandDetail.MilkTypeId = item.MilkTypeId;
                                milkDemandDetail.MorningDemand = item.MorningDemand == null ? 0 : item.MorningDemand;
                                milkDemandDetail.Rate = item.Rate;
                                db.MilkDemandDetails.Add(milkDemandDetail);
                                totalDemand = totalDemand + ((milkDemandDetail.EveningDemand + milkDemandDetail.MorningDemand) * milkDemandDetail.Rate);
                                if (milkDemandDetail.MorningDemand != 0)
                                {
                                    mor = mor + item.MilkType + "-" + milkDemandDetail.MorningDemand + ",";
                                }
                                if (milkDemandDetail.EveningDemand != 0)
                                {
                                    eve = eve + item.MilkType + "-" + milkDemandDetail.EveningDemand + ",";
                                }

                            }
                        }

                        db.SaveChanges();



                        var bankMaster = db.Bank_MSTR.ToList();
                        var mailRec = db.Users_MSTR.Where(r => r.AreaId == areaId && r.Role_MSTR.RoleName == "Super Admin").ToList();

                        //=================================================SEND MAIL =============================================
                        if (RoleName.Trim() == "Retailer")
                        {
                            General tc = new General();
                            foreach (var item in mailRec)
                            {
                                if (item.EmailId != null)
                                {
                                    MailMessage mail = new MailMessage();
                                    mail.To.Add(item.EmailId);
                                    mail.From = new MailAddress("sinhamarketingmadhu@gmail.com", "Sinha Marketing");
                                    mail.Subject = "Milk Demand";
                                    string body = "";
                                    body = "Retailer Code- " + ret.RetailerCode + " submitted milk demand with deposite of "
                                        + milkDemand.Deposite + " in bank " + bankMaster.Where(r => r.Id == milkDemand.BankId).Select(s => s.Name).FirstOrDefault();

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

                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                }
                            }


                            var closing1 = clo.GetRetailerClosingDetails(model.RetailerId, areaId);
                            closing1 = (closing1 + (db.FYear_OpeningBalance.Where(r => r.RetailerId == model.RetailerId).FirstOrDefault().OpeningBalance ?? 0));
                            closing1 = Math.Round(Convert.ToDecimal(closing1), 2);
                            string body1 = "";
                            //body1 = "Dear retailer " + ret.RetailerName + " (" + ret.RetailerCode + ")" + " your demand " + totalDemand + " with deposit of rs " + milkDemand.Deposite + " placed and now your balence is " + Convert.ToString(closing1);
                            body1 = "Dear " + ret.RetailerName + ",your demand on " + model.Date + " is Rs. " + totalDemand + " with deposit of Rs. " + milkDemand.Deposite + " is placed and your current balance is Rs.  " + Convert.ToString(closing) + "-SINHA MARKETING";

                            //body1 = "Retailer Code- " + ret.RetailerCode + " submitted milk demand with deposite of "
                            //    + milkDemand.Deposite + " in bank " + bankMaster.Where(r => r.Id == milkDemand.BankId).Select(s => s.Name).FirstOrDefault();

                            string mobileNo = Convert.ToString(mailRec.FirstOrDefault().MobileNo);
                            tc.sendSMSDemand(mobileNo, body1);
                        }
                        scope.Complete();
                        // =====================================================================================================
                        return RedirectToAction("RetailerMilkDemand", new { Msg = "Milk Order Saved Successfully...." });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("RetailerMilkDemand", new { Err = "Milk Order Creation Failed...." });
                    }
                }
            }
        }
        public ActionResult EditRetailerMilkDemand(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                MilkDemandModelView model = new MilkDemandModelView();
                List<MilkTypeList> milkDemandDetail = new List<MilkTypeList>();

                var demand = db.MilkDemands.Where(r => r.Id == id).FirstOrDefault();

                var roleId = Convert.ToInt32(Session["RoleId"]);
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("RetailerMilkDemandList", new { Err = "This Transaction is not editable" });
                }

                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId && r.Id == demand.Retailer_MSTR.BankId).Select(s => new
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
                model.GrandDemand = demand.TotalDemand;

                var milkDetails = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == demand.Retailer_MSTR.ZoneCode).ToList();

                var demandDetails = db.MilkDemandDetails.Where(r => r.MilkDemandId == demand.Id).ToList();

                foreach (var item1 in milkDetails)
                {
                    var final = demandDetails.Where(r => r.MilkTypeId == item1.Id).FirstOrDefault();
                    if (final != null)
                    {
                        milkDemandDetail.Add(new MilkTypeList
                        {
                            EveningDemand = final.EveningDemand,
                            MorningDemand = final.MorningDemand,
                            Rate = final.Rate,
                            MilkType = final.MilkType_MSTR.MilkType,
                            MilkTypeId = final.MilkTypeId,
                            MilkDemandId = final.MilkDemandId,
                            TripId = final.TripId,
                            Amount = Convert.ToDecimal((final.EveningDemand * final.Rate) + (final.MorningDemand * final.Rate)),
                        });
                    }

                    else
                    {
                        milkDemandDetail.Add(new MilkTypeList
                        {
                            EveningDemand = 0,
                            MorningDemand = 0,
                            Rate = item1.RetailerPrice,
                            MilkType = item1.MilkType_MSTR.MilkType,
                            MilkTypeId = item1.MilkCode,
                            MilkDemandId = 0,
                            //TripId = final.TripId,
                            Amount = 0,
                        });

                    }

                }

                model.milkList = milkDemandDetail;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditRetailerMilkDemand(MilkDemandModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var roleId = Convert.ToInt32(Session["RoleId"]);
                        int userId = Convert.ToInt32(Session["userid"]);
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var demand = db.MilkDemands.Where(r => r.Id == model.Id).FirstOrDefault();
                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.GrandDemand;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;

                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();

                            if (chkCreditLimit.Status == true)
                            {
                                var cLimit = ((chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount) * -1) - (ret.CreditLimit == null ? 0 : ret.CreditLimit);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("RetailerMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("RetailerMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= ret.ClosingBalance)
                            //    {

                            //        return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                            //    }
                            //}
                        }


                        //if (RoleName.Trim() != "Super Admin")
                        //{
                        //    var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                        //    if (chkCreditLimit.Status == false)
                        //    {
                        //        var cLimit = ret.CreditLimit * -1;
                        //        if (cLimit >= ret.ClosingBalance)
                        //        {
                        //            return RedirectToAction("RetailerMilkDemandList", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                        //        }
                        //    }

                        //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                        //if (chkCreditLimit.Allow == 1)
                        //{
                        //    var cLimit = ret.CreditLimit * -1;
                        //    if (cLimit >= model.ClosingBalance)
                        //    {

                        //        return RedirectToAction("RetailerMilkDemandList", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                        //    }
                        //}
                        //}

                        //var checkcodeDuplicate = db.MilkDemands.Where(c => c.AreaId == areaId && c.RetailerId == model.RetailerId && c.Trip == model.Trip && c.Date == model.Date).ToList();
                        //if (checkcodeDuplicate.Count() > 0)
                        //{
                        //    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        //}

                        var demandDetails = db.MilkDemandDetails.Where(r => r.MilkDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            db.MilkDemandDetails.Remove(item);
                        }

                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;
                        foreach (var item in model.milkList)
                        {
                            MilkDemandDetail milkDemandDetail = new MilkDemandDetail();

                            milkDemandDetail.MilkDemandId = model.Id;
                            milkDemandDetail.MilkTypeId = item.MilkTypeId;
                            milkDemandDetail.EveningDemand = item.EveningDemand;
                            milkDemandDetail.MorningDemand = item.MorningDemand;
                            milkDemandDetail.Rate = item.Rate;
                            milkDemandDetail.TripId = model.Trip;
                            db.MilkDemandDetails.Add(milkDemandDetail);
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("RetailerMilkDemandList", new { Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("RetailerMilkDemandList", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
                    }
                }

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
        //                                       row.MilkDemand.AreaId == areaId
        //                                       //&& row.MilkDemand.FyId == fYear
        //                                    && row.MilkDemand.RetailerId == retailerId
        //                                    && (row.MilkDemand.DateTime < DateFrom)
        //                                    ).Select(q =>
        //                         new RetailerLedgerList
        //                         {
        //                             MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
        //                         });

        //        var getProPurAmo = db.ProductDemands.Where(row =>
        //                                    row.AreaId == areaId

        //                                 && row.RetailerId == retailerId
        //                                 && (row.DateTime < DateFrom)

        //                                 )
        //                  .Select(q =>
        //                      new RetailerLedgerList
        //                      {
        //                          DateTime = q.DateTime,
        //                          Date = q.Date,
        //                          ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
        //                          // DepositeAmount = q.Deposite
        //                      });


        //        //var getMilkPurAmo = milkDemand.Sum(s => s.TotalDemand) ?? 0;
        //        var getMilkPurAmo = details.Sum(s => s.MilkAmount) ?? 0;

        //        //  var prodAmoOnly = productDemand.Sum(s => s.Amount) ?? 0;
        //        var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

        //        var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

        //       // var prodAmo = prodAmoOnly + prodAmoVat;
        //        var prodAmo = getProPurAmo.Sum(s => s.ProductAmount);

        //        var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;

        //        // var proDepo = productDemand.Sum(s => s.ProductDemand.Deposite) ?? 0;
        //        var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;

        //        var totDepo = milkDepo + proDepo;

        //        var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

        //        var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

        //        var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + penalAmo);

        //        return OpeningBalanceFinal;
        //    }

        //}
        #endregion


        #region RETAILER PRODUCT DEMAND
        public ActionResult RetailerProductDemandList(string Msg, string Err)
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
            int userId = Convert.ToInt32(Session["userid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var retailerCode = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.RetailerCode).FirstOrDefault();
                var detailRetail = db.Retailer_MSTR.Where(r => r.RetailerCode == retailerCode && r.AreaId == AreaId).FirstOrDefault();
                List<ProductDemandModelView> model = new List<ProductDemandModelView>();
                var productDemand = db.ProductDemands.Where(r => r.AreaId == AreaId && r.RetailerId == detailRetail.Id).OrderByDescending(o => o.DateTime).ToList();
                foreach (var item in productDemand)
                {
                    model.Add(new ProductDemandModelView
                    {
                        Id = item.Id,
                        RetailerName = item.Retailer_MSTR.RetailerName,
                        ClosingBalance = item.ClosingBalance,
                        Trip = item.Trip,
                        MrNo = item.MrNo,
                        Deposite = item.Deposite,
                        TotalDemand = item.TotalDemand,
                        VatTotal = item.Vat
                    });
                }
                return View(model);
            }
        }
        public ActionResult RetailerProductDemand()
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            ProductDemandModelView model = new ProductDemandModelView();
            List<ProductList> productList = new List<ProductList>();
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            int fyear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var time = DateTime.Now.Hour;
                if (areaId == 3)
                {
                    if (time > 15)
                    {
                        return RedirectToAction("RetailerProductDemandList", new { Err = "Product Demand For Today is CLOSED...." });
                    }
                }

                else
                {
                    if (time > 13)
                    {
                        return RedirectToAction("RetailerProductDemandList", new { Err = "Product Demand For Today is CLOSED...." });
                    }
                }
                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;
                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripDescription
                }).OrderBy(r => r.Name.Trim()).ToList();
                ViewBag.Trip = trip;

                var retailerCode = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.RetailerCode).FirstOrDefault();
                var detailRetail = db.Retailer_MSTR.Where(r => r.RetailerCode == retailerCode && r.AreaId == areaId).FirstOrDefault();
                var lastTransaction = db.ProductDemands.Where(r => r.AreaId == areaId && r.RetailerId == detailRetail.Id).OrderByDescending(q => q.Id).FirstOrDefault();
                var nxtDay = DateTime.Today.AddDays(1);
                var retId = Convert.ToInt32(detailRetail.Id);
                //if (lastTransaction == null)
                //{ model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                //else
                //{
                //    model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                //    model.BankId = lastTransaction.BankId;
                //}
                model.Date = nxtDay.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                model.RetailerName = detailRetail.RetailerName;
                model.RetailerCode = retailerCode;
                model.RetailerId = detailRetail.Id;
                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(retId, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retId).FirstOrDefault().OpeningBalance ?? 0;
                model.ClosingBalance = closing;
                model.OpeningBalance = closing;
                model.Trip = detailRetail.ProductTripId;
                model.TripName = trip.Where(r => r.Id == detailRetail.ProductTripId).Select(s => s.Name).FirstOrDefault();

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
        public ActionResult RetailerProductDemand(ProductDemandModelView model)
        {
            var roleId = Convert.ToInt32(Session["RoleId"]);
            int userId = Convert.ToInt32(Session["userid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var checkcodeDuplicate = db.ProductDemands.Where(c => c.AreaId == areaId && c.RetailerId == model.RetailerId && c.Trip == model.Trip && c.Date == model.Date).ToList();
                        if (checkcodeDuplicate.Count() > 0)
                        {
                            return RedirectToAction("RetailerProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        }
                        //  var invoiceNo = db.ProductDemands.Where(r => r.AreaId == areaId).Max(r => r.InvoiceNo) == null ? 1 : (db.ProductDemands.Where(r => r.AreaId == areaId).Max(r => r.InvoiceNo) + 1);


                        var entryDt = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                        var yr = entryDt.Year;
                        var mnth = entryDt.Month;
                        //if (entryDt.Month < 4)
                        //{
                        //    yr = entryDt.Year - 1;
                        //}
                        //var startDt = "01/04/" + yr;

                        //var dateTime = DateTime.ParseExact(startDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var totalMilkDemand = db.ProductDemands.Where(r => r.AreaId == areaId && r.DateTime.Value.Year == yr && r.DateTime.Value.Month == entryDt.Month);
                        int invoiceNo = totalMilkDemand.Count() == 0 ? 1 : (int)(totalMilkDemand.Count() + 1);

                        if (db.ProductDemands.Any(r => r.AreaId == areaId && r.DateTime.Value.Year == yr && r.DateTime.Value.Month == entryDt.Month && r.InvoiceNo == invoiceNo))
                        {
                            invoiceNo = invoiceNo + 1;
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
                        //  productDemand.InvoiceNo = invoiceNo;
                        productDemand.InvoiceNo = invoiceNo;
                        productDemand.InvoicePrefix = "PD" + "/" + yr + "/" + mnth + "-";
                        productDemand.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.ProductDemands.Add(productDemand);
                        db.SaveChanges();


                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        //if (RoleName.Trim() != "Super Admin")
                        //{
                        //    var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                        //    if (chkCreditLimit.Allow == 1)
                        //    {
                        //        var cLimit = ret.CreditLimit * -1;
                        //        if (cLimit >= ret.ClosingBalance)
                        //        {
                        //            return RedirectToAction("RetailerProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                        //        }
                        //    }

                        //}

                        GetRetailerClosing clo = new GetRetailerClosing();
                        var closing = clo.GetRetailerClosingDetails(model.RetailerId, areaId);
                        closing = (closing + (db.FYear_OpeningBalance.Where(r => r.RetailerId == model.RetailerId).FirstOrDefault().OpeningBalance ?? 0));


                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitAction_Product.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();

                            if (chkCreditLimit.Status == true)
                            {
                                var cLimit = ((chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount) * -1) - (ret.CreditLimit == null ? 0 : ret.CreditLimit);
                                if (cLimit >= closing)
                                {
                                    return RedirectToAction("RetailerProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }
                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= closing)
                                {
                                    return RedirectToAction("RetailerProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= ret.ClosingBalance)
                            //    {

                            //        return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                            //    }
                            //}
                        }
                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();

                        foreach (var item in model.productListDetails)
                        {
                            if (item.Demand != 0 && item.Demand.HasValue)
                            {
                                ProductDemandDetail productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = productDemand.Id;
                                productDemandDetail.ProductId = item.ProductId;
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.Vat = item.ProductVat;
                                productDemandDetail.VatPercentage = item.VatUnit;
                                productDemandDetail.Amount = item.Amount;
                                productDemandDetail.Demand = item.Demand;
                                productDemandDetail.TripId = model.Trip;
                                db.ProductDemandDetails.Add(productDemandDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                productDemandDetail.Product_MSTR.OpeningStock = opStock - item.Demand;
                            }
                        }


                        db.SaveChanges();

                        var bankMaster = db.Bank_MSTR.ToList();
                        var mailRec = db.Users_MSTR.Where(r => r.AreaId == areaId && r.Role_MSTR.RoleName == "Super Admin").ToList();
                        General tc = new General();
                        //=================================================SEND MAIL =============================================
                        if (RoleName.Trim() == "Retailer")
                        {

                            foreach (var item in mailRec)
                            {
                                if (item.EmailId != null)
                                {
                                    MailMessage mail = new MailMessage();
                                    mail.To.Add(item.EmailId);
                                    mail.From = new MailAddress("sinhamarketingmadhu@gmail.com", "Sinha Marketing");
                                    mail.Subject = "Product Demand";
                                    string body = "";
                                    body = "Retailer Code- " + ret.RetailerCode + " submitted product demand with deposite of "
                                        + productDemand.Deposite + " in bank " + bankMaster.Where(r => r.Id == productDemand.BankId).Select(s => s.Name).FirstOrDefault();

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

                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                }

                            }
                        }

                        string body1 = "";
                        //body1 = "Retailer Code- " + ret.RetailerCode + " submitted milk demand with deposite of "
                        //    + productDemand.Deposite + " in bank " + bankMaster.Where(r => r.Id == productDemand.BankId).Select(s => s.Name).FirstOrDefault();
                        // body1 = "Dear retailer " + ret.RetailerName + " your demand "+ productDemand.TotalDemand + "with deposit of rs " + productDemand.Deposite + " placed and now your balence is " + Convert.ToString(closing);
                        body1 = "Dear " + ret.RetailerName + ",your demand on " + model.Date + " is Rs. " + productDemand.TotalDemand + " with deposit of Rs. " + productDemand.Deposite + " is placed and your current balance is Rs.  " + Convert.ToString(closing) + "-SINHA MARKETING";

                        string mobileNo = Convert.ToString(mailRec.FirstOrDefault().MobileNo);
                        tc.sendSMSDemand(mobileNo, body1);
                        scope.Complete();
                        // =====================================================================================================
                        return RedirectToAction("RetailerProductDemand", new { Msg = "Product Order Saved Successfully...." });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("RetailerProductDemand", new { Err = "Product Order Creation Failed...." });
                    }
                }
            }

        }

        public ActionResult EditRetailerProductDemand(int id)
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
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("RetailerProductDemandList", new { Err = "This Transaction is not editable" });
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
                model.GrandDemand = demand.TotalDemand + demand.Vat;

                var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == demand.Id).ToList();
                model.OnlyProductDemand = demandDetails.Sum(r => r.Amount);
                model.VatTotal = demandDetails.Sum(r => r.Vat);

                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();

                foreach (var item1 in productDatails)
                {
                    var final = demandDetails.Where(r => r.ProductId == item1.Id).FirstOrDefault();
                    if (final != null)
                    {
                        productList.Add(new ProductList
                        {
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
                            Product = item1.BasicProduct_MSTR.ProductName + " " + item1.PackSize + " " + item1.PackUnit_MSTR.Description,
                            Rate = item1.RetailerPriceB,
                            VatUnit = item1.Vat,
                            ProductId = item1.Id
                        });
                    }
                }

                model.productListDetails = productList;
                return View(model);
            }
        }
        [HttpPost]
        public ActionResult EditRetailerProductDemand(ProductDemandModelView model)
        {
            var roleId = Convert.ToInt32(Session["RoleId"]);
            int userId = Convert.ToInt32(Session["userid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var demand = db.ProductDemands.Where(r => r.Id == model.Id).FirstOrDefault();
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

                            if (chkCreditLimit.Status == true)
                            {
                                var cLimit = ((chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount) * -1) - (ret.CreditLimit == null ? 0 : ret.CreditLimit);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("RetailerProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("RetailerProductDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }



                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= ret.ClosingBalance)
                            //    {

                            //        return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                            //    }
                            //}
                        }

                        //if (RoleName.Trim() != "Super Admin")
                        //{
                        //    var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                        //    if (chkCreditLimit.Allow == 1)
                        //    {
                        //        var cLimit = ret.CreditLimit * -1;
                        //        if (cLimit >= ret.ClosingBalance)
                        //        {
                        //            return RedirectToAction("RetailerProductDemandList", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Have Cross The Credit Limit...." });
                        //        }
                        //    }

                        //}

                        var demandDetails = db.ProductDemandDetails.Where(r => r.ProductDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            db.ProductDemandDetails.Remove(item);
                        }


                        ret.ClosingBalance = model.ClosingBalance;
                        ret.ModifiedBy = 1;
                        ret.ModifiedOn = DateTime.Now;

                        foreach (var item in model.productListDetails)
                        {
                            if (item.Demand != 0 && item.Demand.HasValue)
                            {
                                ProductDemandDetail productDemandDetail = new ProductDemandDetail();
                                productDemandDetail.ProductDemandId = model.Id;
                                productDemandDetail.ProductId = item.ProductId;
                                productDemandDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productDemandDetail.VatPercentage = item.VatUnit;
                                productDemandDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productDemandDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productDemandDetail.Rate = item.Rate;
                                productDemandDetail.TripId = model.Trip;
                                db.ProductDemandDetails.Add(productDemandDetail);
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("RetailerProductDemandList", new { Msg = "Product Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("RetailerProductDemandList", new { id = model.Id, Err = "Product Order Edit is Failed...." });
                    }
                }

            }
        }

        #endregion
    }
}
