using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Validation;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DistributionManagement.Controllers;
//using EASendMail;




namespace DistributionManagement.Controllers
{
    //[SessionExpire]
    public class HomeController : Controller
    {
     

        #region LOGIN..............
        public ActionResult Login(string Msg, string Err)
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

        public static class RandomNumber
        {
            public static int getRandomNumber()
            {
                Random r = new Random();

                return r.Next(1000, 9999);
            }
        }

        [HttpPost]
        public ActionResult Login(Users_MSTR user)
        {

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                General tc = new General();
                var userdet = db.Users_MSTR.Where(d => d.UserName == user.UserName && d.Password == user.Password && d.IsActive == true).FirstOrDefault();

                if (userdet != null)
                {
                    var roleId = userdet.RoleId;
                    if (roleId == 6 || roleId == 7 || roleId == 8 || roleId == 9 || roleId == 20 || roleId == 10027 || roleId == 10029)
                    {
                        if (userdet.IsActive == true)
                        {
                            var roles = db.Role_MSTR.Where(d => d.Id == roleId).FirstOrDefault();
                            var finYear = db.FinancualYear_MSTR.Where(d => d.AreaId == roles.AreaId).Select(s => s.Id).FirstOrDefault();
                            Session["fid"] = finYear;
                            int roleid = Convert.ToInt32(userdet.Id);
                            Session["Role"] = roles.RoleName;
                            Session["areaid"] = userdet.AreaId;
                            Session["userid"] = userdet.Id;
                            Session["RoleId"] = userdet.RoleId;
                            Session["UsrName"] = userdet.Name;
                            return RedirectToAction("DashBoard", "Home", new { id = userdet.AreaId });//, new { @id = userdet.CompanyId });
                        }
                        else
                        {
                            return RedirectToAction("Login", "Home", new { Err = "You are not authorized to Login.Please contact your Admin." });
                        }
                    }

                    else
                    {
                        String trimMobNo = Convert.ToString(userdet.MobileNo).Trim();
                        var number = RandomNumber.getRandomNumber();
                        string encodedBody = HttpUtility.UrlEncode(number.ToString());
                        userdet.UserOtp = number;
                        db.SaveChanges();

                        string body1 = "";
                        body1 = "Your varification number is " + number + " for login with SINHA MARKETING";

                      // ================Comment By Arnab========================
                        tc.sendSMSLogin(trimMobNo, body1);

                        // MailMessage mail = new MailMessage();
                        // mail.To.Add(userdet.EmailId);
                        //// mail.From = new MailAddress("systemsinhamerketing@gmail.com", "Sinha Marketing");
                        // mail.From = new MailAddress("sinha_marketing@yahoo.com", "Sinha Marketing");
                        // mail.Subject = "Login Varification Code";
                        // mail.Body = body1;
                        // mail.BodyEncoding = System.Text.Encoding.UTF8;
                        // mail.IsBodyHtml = true;


                        // SmtpClient client = new SmtpClient();
                        ////client.Credentials = new System.Net.NetworkCredential("systemsinhamerketing@gmail.com", "systemsinha");
                        //client.Credentials = new System.Net.NetworkCredential("sinha_marketing@yahoo.com", "rkmadhu@2016");
                        //client.Port = 25;
                        //client.Host = "smtp.mail.yahoo.com";
                        //client.EnableSsl = true;
                        //client.UseDefaultCredentials = false;

                        //try
                        //{
                        //    client.Send(mail);
                        //}
                        //catch (Exception ex)
                        // {

                        //}



                        string smtpAddress = "smtp.gmail.com";
                        int portNumber = 587;
                        bool enableSSL = true;

                        string emailFrom = "sinhamarketingsudha@gmail.com";
                       // string password = "Sinha@2016";
                        //string password = "Aks@pol11486";
                        string password = "keadvrqsswjundxd ";
                        string emailTo = Convert.ToString(userdet.EmailId);
                        string subject = "OTP for login";
                        string body = "";
                        body = "Dear &nbsp;" + userdet.Name + ",<br/><br/>";
                        body = body + "Your varification number is as follows:" + "<br/>";
                        body = body + "<h3>OTP:</h3>" + number + "<br/><br/>";
                        body = body + "Regards,<br/>";
                        body = body + "Sinha Marketing<br/><br/>";


                        if (emailTo != null)
                        {
                            using (MailMessage mail = new MailMessage())
                            {
                                mail.From = new MailAddress(emailFrom);
                                mail.To.Add(emailTo);
                                mail.Subject = subject;
                                mail.Body = body;
                                mail.IsBodyHtml = true;
                                // Can set to false, if you are sending pure text.

                                //mail.Attachments.Add(new Attachment("C:\\SomeFile.txt"));
                                //mail.Attachments.Add(new Attachment("C:\\SomeZip.zip"));

                                using (SmtpClient smtp = new SmtpClient(smtpAddress, portNumber))
                                {
                                    try
                                    {
                                        smtp.Credentials = new NetworkCredential(emailFrom, password);
                                        smtp.EnableSsl = enableSSL;
                                        smtp.Send(mail);
                                    }

                                    catch (Exception ex)
                                    {

                                    }
                                }
                            }
                        }

                        return RedirectToAction("OtpLogin", "Home", new { EmpId = userdet.Id, Msg = "Please logged in with Varification number which is send to your authorised mobile number" });
                        //role = Convert.ToInt32(userdet.RoleId);
                    }
                }
                else
                {

                    return RedirectToAction("Login", "Home", new { Err = "You are not authorise to access this.Please contact with admin" });

                }
                //if (role == 1)
                //{
                //    if (userdet.IsActive == true)
                //    {
                //        Session["userid"] = userdet.Id;
                //        Session["Role"] = "Super Admin";
                //        Session["RoleId"] = userdet.RoleId;
                //        Session["areaid"] = userdet.AreaId;
                //        Session["UsrName"] = userdet.Name;
                //        //return RedirectToAction("OperationAreaList", "MilkMaster");
                //    }

                //}
                //else
                //{
                //    if (userdet.IsActive == true)
                //    {
                //        var roles = db.Role_MSTR.Where(d => d.Id == role).FirstOrDefault();
                //        var finYear = db.FinancualYear_MSTR.Where(d => d.AreaId == roles.AreaId).Select(s => s.Id).FirstOrDefault();
                //        Session["fid"] = finYear;
                //        int roleid = Convert.ToInt32(userdet.Id);
                //        Session["Role"] = roles.RoleName;
                //        Session["areaid"] = userdet.AreaId;
                //        Session["userid"] = userdet.Id;
                //        Session["RoleId"] = userdet.RoleId;
                //        Session["UsrName"] = userdet.Name;
                //        return RedirectToAction("DashBoard", "Home", new { id = userdet.AreaId });//, new { @id = userdet.CompanyId });
                //    }
                //    else
                //    {
                //        return RedirectToAction("Login", "Home", new { Err = "You are not authorized to Login.Please contact your Admin." });
                //    }

                //}

                //if (userdet.IsActive == true)
                //{

                //    FormsAuthenticationTicket tkt = null;
                //    String CookieStr = null;
                //    HttpCookie Ck = null;

                //    tkt = new FormsAuthenticationTicket(1, userdet.UserName, DateTime.Now, DateTime.Now.AddMinutes(30), true, userdet.Name, FormsAuthentication.FormsCookiePath);

                //    CookieStr = FormsAuthentication.Encrypt(tkt);
                //    Ck = new HttpCookie(FormsAuthentication.FormsCookieName, CookieStr);


                //    Ck.Expires = tkt.Expiration;

                //    Ck.Path = FormsAuthentication.FormsCookiePath;

                //    Response.Cookies.Add(Ck);
                //    return RedirectToAction("OperationAreaList", "MilkMaster");
                //}
                //else
                //{

                //    return RedirectToAction("Login", "Home", new { Msg = "You are not authorized to Login.Please contact your Admin." });

                //}
            }
        }

        public ActionResult ResendOtp(long? EmpId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                General tc = new General();
                var userdet = db.Users_MSTR.Where(d => d.Id == EmpId && d.IsActive == true).FirstOrDefault();

                String trimMobNo = Convert.ToString(userdet.MobileNo).Trim();
                var number = RandomNumber.getRandomNumber();
                string encodedBody = HttpUtility.UrlEncode(number.ToString());
                userdet.UserOtp = number;
                db.SaveChanges();

                string body1 = "";
                body1 = "Your varification number is " + number + " for login with SINHA MARKETING";

                tc.sendSMSLogin(trimMobNo, body1);
                return RedirectToAction("OtpLogin", "Home", new { EmpId = userdet.Id, Msg = "Please logged in with Varification number which is send to your authorised mobile number" });
            }
        }

        public ActionResult OtpLogin(long EmpId, string Msg, string Err)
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
                var userdet = db.Users_MSTR.Where(d => d.Id == EmpId && d.IsActive == true).Select(s => s.UserOtp).FirstOrDefault();
                Users_MSTR model = new Users_MSTR();
                model.Id = EmpId;
                //model.UserOtp = userdet;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult OtpLogin(Users_MSTR user)
        {

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var userdet = db.Users_MSTR.Where(d => d.Id == user.Id && d.IsActive == true && d.UserOtp == user.UserOtp).FirstOrDefault();
                int role = 0;
                if (userdet != null)
                {
                    role = Convert.ToInt32(userdet.RoleId);
                }
                else
                {

                    return RedirectToAction("Login", "Home", new { Err = "You are not authorise to access this.Please contact with admin" });

                }
                if (role == 1)
                {
                    if (userdet.IsActive == true)
                    {
                        Session["userid"] = userdet.Id;
                        Session["Role"] = "Super Admin";
                        Session["RoleId"] = userdet.RoleId;
                        Session["areaid"] = userdet.AreaId;
                        Session["UsrName"] = userdet.Name;
                        //return RedirectToAction("OperationAreaList", "MilkMaster");
                    }

                }
                else
                {
                    if (userdet.IsActive == true)
                    {
                        var roles = db.Role_MSTR.Where(d => d.Id == role).FirstOrDefault();
                        var finYear = db.FinancualYear_MSTR.Where(d => d.AreaId == roles.AreaId).Select(s => s.Id).FirstOrDefault();
                        Session["fid"] = finYear;
                        int roleid = Convert.ToInt32(userdet.Id);
                        Session["Role"] = roles.RoleName;
                        Session["areaid"] = userdet.AreaId;
                        Session["userid"] = userdet.Id;
                        Session["RoleId"] = userdet.RoleId;
                        Session["UsrName"] = userdet.Name;
                        return RedirectToAction("DashBoard", "Home", new { id = userdet.AreaId });//, new { @id = userdet.CompanyId });
                    }
                    else
                    {
                        return RedirectToAction("Login", "Home", new { Err = "You are not authorized to Login.Please contact your Admin." });
                    }

                }

                if (userdet.IsActive == true)
                {

                    FormsAuthenticationTicket tkt = null;
                    String CookieStr = null;
                    HttpCookie Ck = null;

                    tkt = new FormsAuthenticationTicket(1, userdet.UserName, DateTime.Now, DateTime.Now.AddMinutes(30), true, userdet.Name, FormsAuthentication.FormsCookiePath);

                    CookieStr = FormsAuthentication.Encrypt(tkt);
                    Ck = new HttpCookie(FormsAuthentication.FormsCookieName, CookieStr);


                    Ck.Expires = tkt.Expiration;

                    Ck.Path = FormsAuthentication.FormsCookiePath;

                    Response.Cookies.Add(Ck);
                    return RedirectToAction("OperationAreaList", "MilkMaster");
                }
                else
                {

                    return RedirectToAction("Login", "Home", new { Msg = "You are not authorized to Login.Please contact your Admin." });

                }
            }
        }


        public ActionResult Logout()
        {   //Disable back button In all browsers.
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            FormsAuthentication.SignOut();
            Session.Abandon();
            Session.Clear();
            return RedirectToAction("Login");
        }

        public ActionResult MobileLogin(string Msg, string Err)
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

        [HttpPost]
        public ActionResult MobileLogin(Users_MSTR user)
        {

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                General tc = new General();
                var userdet = db.Users_MSTR.Where(d => d.UserName == user.UserName && d.Password == user.Password && d.IsActive == true).FirstOrDefault();


                if (userdet != null)
                {
                    var roleId = userdet.RoleId;
                    if (roleId == 6 || roleId == 7 || roleId == 8 || roleId == 9 || roleId == 20 || roleId == 10027 || roleId == 10029)
                    {
                        if (userdet.IsActive == true)
                        {
                            var roles = db.Role_MSTR.Where(d => d.Id == roleId).FirstOrDefault();
                            var finYear = db.FinancualYear_MSTR.Where(d => d.AreaId == roles.AreaId).Select(s => s.Id).FirstOrDefault();
                            Session["fid"] = finYear;
                            int roleid = Convert.ToInt32(userdet.Id);
                            Session["Role"] = roles.RoleName;
                            Session["areaid"] = userdet.AreaId;
                            Session["userid"] = userdet.Id;
                            Session["RoleId"] = userdet.RoleId;
                            Session["UsrName"] = userdet.Name;
                            return RedirectToAction("DashBoard", "Home", new { id = userdet.AreaId });//, new { @id = userdet.CompanyId });
                        }
                        else
                        {
                            return RedirectToAction("MobileLogin", "Home", new { Err = "You are not authorized to Login.Please contact your Admin." });
                        }
                    }

                    else
                    {
                        String trimMobNo = Convert.ToString(userdet.MobileNo).Trim();
                        var number = RandomNumber.getRandomNumber();
                        string encodedBody = HttpUtility.UrlEncode(number.ToString());
                        userdet.UserOtp = number;
                        db.SaveChanges();

                        string body1 = "";
                        body1 = "Your varification number is " + number + " for login with SINHA MARKETING";
                        tc.sendSMSLogin(trimMobNo, body1);

                        //MailMessage mail = new MailMessage();
                        //mail.To.Add(userdet.EmailId);
                        //mail.From = new MailAddress("sinhamarketingmadhu@gmail.com", "Sinha Marketing");
                        //mail.Subject = "Login Varification Code";
                        //mail.Body = body1;
                        //mail.BodyEncoding = System.Text.Encoding.UTF8;
                        //mail.IsBodyHtml = true;
                        //SmtpClient client = new SmtpClient();
                        //client.Credentials = new System.Net.NetworkCredential("sinhamarketingmadhu@gmail.com", "Sinha@1234");
                        //client.Port = 587;
                        //client.Host = "smtp.gmail.com";
                        //client.EnableSsl = true;
                        //try
                        //{
                        //    client.Send(mail);
                        //}
                        //catch (Exception ex)
                        //{

                        //}
                        return RedirectToAction("OtpLogin", "Home", new { EmpId = userdet.Id, Msg = "Please logged in with Varification number which is send to your authorised mobile number" });
                        //role = Convert.ToInt32(userdet.RoleId);
                    }
                }
                else
                {

                    return RedirectToAction("MobileLogin", "Home", new { Err = "You are not authorise to access this.Please contact with admin" });

                }
                //var userdet = db.Users_MSTR.Where(d => d.UserName == user.UserName && d.Password == user.Password).FirstOrDefault();
                //int role = 0;
                //if (userdet != null)
                //{
                //    role = Convert.ToInt32(userdet.RoleId);
                //}
                //else
                //{

                //    return RedirectToAction("MobileLogin", "Home", new { Err = "User Name or Password Incorrect." });

                //}
                //if (role == 1)
                //{
                //    if (userdet.IsActive == true)
                //    {
                //        Session["userid"] = userdet.Id;
                //        Session["Role"] = "Super Admin";
                //        Session["RoleId"] = userdet.RoleId;
                //        Session["areaid"] = userdet.AreaId;
                //        Session["UsrName"] = userdet.Name;
                //        return RedirectToAction("OperationAreaList", "MilkMaster");
                //    }

                //}
                //else
                //{
                //    if (userdet.IsActive == true)
                //    {
                //        var roles = db.Role_MSTR.Where(d => d.Id == role).FirstOrDefault();
                //        var finYear = db.FinancualYear_MSTR.Where(d => d.AreaId == roles.AreaId).Select(s => s.Id).FirstOrDefault();
                //        Session["fid"] = finYear;
                //        int roleid = Convert.ToInt32(userdet.Id);
                //        Session["Role"] = roles.RoleName;
                //        Session["areaid"] = userdet.AreaId;
                //        Session["userid"] = userdet.Id;
                //        Session["RoleId"] = userdet.RoleId;
                //        Session["UsrName"] = userdet.Name;
                //        return RedirectToAction("DashBoard", "Home", new { id = userdet.AreaId });//, new { @id = userdet.CompanyId });
                //    }
                //    else
                //    {
                //        return RedirectToAction("MobileLogin", "Home", new { Err = "You are not authorized to Login.Please contact your Admin." });
                //    }

                //}

                //if (userdet.IsActive == true)
                //{

                //    FormsAuthenticationTicket tkt = null;
                //    String CookieStr = null;
                //    HttpCookie Ck = null;

                //    tkt = new FormsAuthenticationTicket(1, userdet.UserName, DateTime.Now, DateTime.Now.AddMinutes(30), true, userdet.Name, FormsAuthentication.FormsCookiePath);

                //    CookieStr = FormsAuthentication.Encrypt(tkt);
                //    Ck = new HttpCookie(FormsAuthentication.FormsCookieName, CookieStr);


                //    Ck.Expires = tkt.Expiration;

                //    Ck.Path = FormsAuthentication.FormsCookiePath;

                //    Response.Cookies.Add(Ck);
                //    return RedirectToAction("Next", "Start");
                //}
                //else
                //{

                //    return RedirectToAction("MobileLogin", "Home", new { Msg = "You are not authorized to Login.Please contact your Admin." });

                //}
            }
        }

        #endregion

        public ActionResult DashBoard(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var role = Convert.ToString(Session["Role"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);
                var userId = Convert.ToInt32(Session["userid"]);

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";

                var finYear = db.FinancualYear_MSTR.Where(r => r.AreaId == id).Select(s => s.Id).FirstOrDefault();
                Session["fid"] = finYear;
                int fid= Convert.ToInt32(Session["fid"]);
                long? areaid = id;
                Session["areaid"] = areaid;
                int AreaId = Convert.ToInt32(Session["areaid"]);
                Session["company"] = 1;
                var area = db.OperationArea_MSTR.Where(d => d.Id == AreaId).FirstOrDefault();

                Session["companyname"] = area.AreaName;

                if (role == "Retailer")
                {
                    RetailerLedgerModelView model = new RetailerLedgerModelView();
                    var retailerCode = db.Users_MSTR.Where(r => r.Id == userId && r.AreaId == areaid).Select(s => s.RetailerCode).FirstOrDefault();
                    //long retailerId =Convert.ToInt32(retailerCode);
                  var retailerId = db.Retailer_MSTR.Where(r => r.RetailerCode == retailerCode && r.AreaId == areaid).Select(s => s.Id).FirstOrDefault();
                   int retailerId1 = Convert.ToInt32(retailerId);
                    DateTime dateTo = DateTime.Today.AddDays(1);
                    var todt = Convert.ToDateTime(dateTo).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    DateTime dateFrom = dateTo.AddDays(-5);
                    var frmdt= Convert.ToDateTime(dateFrom).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));


     



                    List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetails(retailerId1, frmdt, todt, AreaId, fid);
                    List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId1, frmdt, todt, AreaId, fid);
                    List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetails(retailerId1, frmdt, todt, AreaId, fid);
                    List<RetailerLedgerList> getDepositeDtls = GetRetailerDepositeDetails(retailerId1, frmdt, todt, AreaId, fid);
                    decimal? getCloDtls = GetRetailerClosingDetails(retailerId1, frmdt, AreaId, fid);
                    // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                    List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                        .Concat(getPenaltyDtls).Concat(getDepositeDtls).OrderBy(o => o.Date).ToList();

                    var final = concatList.GroupBy(g => new { g.Date, g.DateTime }).Select(s => new RetailerLedgerList
                    {
                        DateTime = s.Key.DateTime,
                        Date = s.Key.Date,
                        MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                        ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                        DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                        DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                        CalculateBalance = (s.Sum(q => q.MilkAmount) + s.Sum(q => q.ProductAmount) - (-s.Sum(q => q.DiscountAmount))) - s.Sum(q => q.DepositeAmount),
                        FromDate = frmdt,
                        ToDate = todt,
                        RetailerId = retailerId
                    }).OrderBy(o => o.DateTime).ToList();

                    //==========================================MILK TYPE WISE REPORT===================

                    List<MilkDemandList> milkDemandList = new List<MilkDemandList>();


                    var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                       .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == AreaId && r.MilkDemand.DateTime >= dateFrom && r.MilkDemand.DateTime <= dateTo)
                       .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                       .Select(s => new MilkDemandList
                       {
                           dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                           MilkType = s.Key.MilkType,
                           ShiftType = "M",
                           MorningDemand = s.Sum(d => d.MorningDemand),
                       // EveningDemand = s.Sum(d => d.EveningDemand),
                       Date = s.Key.Date
                       }).OrderBy(o => o.dateTime).ToList();

                    var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                           .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == AreaId && r.MilkDemand.DateTime >= dateFrom && r.MilkDemand.DateTime <= dateTo)
                           .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                           .Select(s => new MilkDemandList
                           {
                               dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                               MilkType = s.Key.MilkType,
                               ShiftType = "E",
                               MorningDemand = s.Sum(d => d.EveningDemand),
                               Date = s.Key.Date
                           }).OrderBy(o => o.dateTime).ToList();
                    var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.dateTime).ToList();
                    model.milkDemandList = demandDetails;


                    model.OpeningBalanceFinal = getCloDtls;
                    model.retailerLedgerList = final;


                    return View("RetailerDashBoard", model);
                }

                return View();

            }
        }

        public ActionResult ClassicDashboard()
        {
            return View();
        }

        public ActionResult GetRetailerLedgerDetails(int retailerId, string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                RetailerLedgerModelView model = new RetailerLedgerModelView();
                List<RetailerLedgerList> ListParty = new List<RetailerLedgerList>();

                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.RetailerCode = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerCode).FirstOrDefault();
                ViewBag.RetailerName = db.Retailer_MSTR.Where(r => r.Id == retailerId).Select(s => s.RetailerName).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == areaId).Select(s => s.AreaName).FirstOrDefault();


                List<RetailerLedgerList> getMilkDtls = GetRetailerMilkDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                List<RetailerLedgerList> getProductDtls = GetRetailerProductDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                List<RetailerLedgerList> getPenaltyDtls = GetRetailerDiscountDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                List<RetailerLedgerList> getDepositeDtls = GetRetailerDepositeDetails(retailerId, dateFrom, dateTo, areaId, fYear);
                decimal? getCloDtls = GetRetailerClosingDetails(retailerId, dateFrom, areaId, fYear);
                // List<RetailerLedgerList> getDepositeDtls = GetDepositeDetails(retailerId, dateFrom, dateTo);

                List<RetailerLedgerList> concatList = getMilkDtls.Concat(getProductDtls)
                    .Concat(getPenaltyDtls).Concat(getDepositeDtls).OrderBy(o => o.Date).ToList();

                var final = concatList.GroupBy(g => new { g.Date, g.DateTime }).Select(s => new RetailerLedgerList
                {
                    DateTime = s.Key.DateTime,
                    Date = s.Key.Date,
                    MilkAmount = s.Sum(q => q.MilkAmount) ?? 0,
                    ProductAmount = s.Sum(q => q.ProductAmount) ?? 0,
                    DiscountAmount = s.Sum(q => q.DiscountAmount) ?? 0,
                    DepositeAmount = s.Sum(q => q.DepositeAmount) ?? 0,
                    CalculateBalance = (s.Sum(q => q.MilkAmount) + s.Sum(q => q.ProductAmount) - (-s.Sum(q => q.DiscountAmount))) - s.Sum(q => q.DepositeAmount),
                    FromDate = dateFrom,
                    ToDate = dateTo,
                    RetailerId = retailerId
                }).OrderBy(o => o.DateTime).ToList();

                //==========================================MILK TYPE WISE REPORT===================

                List<MilkDemandList> milkDemandList = new List<MilkDemandList>();


                var mordemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                   .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                   .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                   .Select(s => new MilkDemandList
                   {
                       dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                       MilkType = s.Key.MilkType,
                       ShiftType = "M",
                       MorningDemand = s.Sum(d => d.MorningDemand),
                       // EveningDemand = s.Sum(d => d.EveningDemand),
                       Date = s.Key.Date
                   }).OrderBy(o => o.dateTime).ToList();

                var evendemandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                       .Where(r => r.MilkDemand.RetailerId == retailerId && r.MilkDemand.AreaId == areaId && r.MilkDemand.DateTime >= DateFrom && r.MilkDemand.DateTime <= DateTo)
                       .GroupBy(q => new { q.MilkType_MSTR.MilkType, q.MilkDemand.Date })
                       .Select(s => new MilkDemandList
                       {
                           dateTime = s.Select(g => g.MilkDemand.DateTime).FirstOrDefault(),
                           MilkType = s.Key.MilkType,
                           ShiftType = "E",
                           MorningDemand = s.Sum(d => d.EveningDemand),
                           Date = s.Key.Date
                       }).OrderBy(o => o.dateTime).ToList();
                var demandDetails = mordemandDetails.Concat(evendemandDetails).OrderBy(d => d.dateTime).ToList();
                model.milkDemandList = demandDetails;


                model.OpeningBalanceFinal = getCloDtls;
                model.retailerLedgerList = final;
                return View(model);
            }
        }


        private decimal? GetRetailerClosingDetails(int retailerId, string dateFrom, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));
                var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));


                var details = db.MilkDemandDetails.Where(row =>
                                               row.MilkDemand.AreaId == areaId
                                            // && row.MilkDemand.FyId == fYear
                                            && row.MilkDemand.RetailerId == retailerId
                                            && (row.MilkDemand.DateTime < DateFrom)
                                            ).Select(q =>
                                 new RetailerLedgerList
                                 {
                                     MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                                 });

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

                var getProPurAmo = db.ProductDemandDetails.Where(row =>
                                           row.ProductDemand.AreaId == areaId

                                        && row.ProductDemand.RetailerId == retailerId
                                        && (row.ProductDemand.DateTime < DateFrom)

                                        )
                         .Select(q =>
                             new RetailerLedgerList
                             {
                                 DateTime = q.ProductDemand.DateTime,
                                 Date = q.ProductDemand.Date,
                                 ProductAmount = q.Amount + q.Vat,
                                 // DepositeAmount = q.Deposite
                             });



                var getMilkPurAmo = details.Sum(s => s.MilkAmount) ?? 0;

                var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;

                var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;

                //var prodAmo = prodAmoOnly + prodAmoVat;

                var prodAmo = getProPurAmo.Sum(s => s.ProductAmount) ?? 0;
                var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;

                var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;

                var totDepo = milkDepo + proDepo;

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + (penalAmo));

                return OpeningBalanceFinal;
            }

        }
        private List<RetailerLedgerList> GetRetailerMilkDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                //var totalAmount = 0;
                var details = db.MilkDemandDetails.Where(row =>
                                                  row.MilkDemand.AreaId == areaId
                                               // && row.MilkDemand.FyId == fYear
                                               && row.MilkDemand.RetailerId == retailerId
                                               && (row.MilkDemand.DateTime >= DateFrom)
                                               && (row.MilkDemand.DateTime <= DateTo)
                                               ).Select(q =>
                                    new RetailerLedgerList
                                    {
                                        //DepositeAmount = q.MilkDemand.Deposite,
                                        DateTime = q.MilkDemand.DateTime,
                                        Date = q.MilkDemand.Date,
                                        Id = q.MilkDemandId,
                                        MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                                    }).ToList();

                var getMilkPurAmo = details.GroupBy(g => g.DateTime)
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        //DepositeAmount = q.Where(r => r.DepositeAmount != 0).FirstOrDefault() == null ? 0 : q.Where(r => r.DepositeAmount != 0).FirstOrDefault().DepositeAmount,
                                        DateTime = q.FirstOrDefault().DateTime,
                                        Date = q.FirstOrDefault().Date,
                                        Id = q.FirstOrDefault().Id,
                                        MilkAmount = q.Sum(s => s.MilkAmount)
                                    }).ToList();

                return getMilkPurAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerProductDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPurAmo = db.ProductDemands.Where(row =>
                                                  row.AreaId == areaId

                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
                                        // DepositeAmount = q.Deposite
                                    }).ToList();
                return getProPurAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerDiscountDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getPenAmo = db.RetailerDiscounts.Where(row =>
                                                  row.AreaId == areaId

                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        DiscountAmount = q.DiscountAmount
                                    }).ToList();
                return getPenAmo;
            }

        }

        private List<RetailerLedgerList> GetRetailerDepositeDetails(int retailerId, string dateFrom, string dateTo, int areaId, int fYear)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getDepAmo = db.MilkDemands.Where(row =>
                                                  row.AreaId == areaId
                                               && row.RetailerId == retailerId
                                               && (row.DateTime >= DateFrom)
                                               && (row.DateTime <= DateTo)
                                               )
                                .Select(q =>
                                    new RetailerLedgerList
                                    {
                                        DateTime = q.DateTime,
                                        Date = q.Date,
                                        DepositeAmount = q.Deposite
                                    }).ToList();

                var getDepAmo_Pro = db.ProductDemands.Where(row =>
                                                 row.AreaId == areaId
                                              && row.RetailerId == retailerId
                                              && (row.DateTime >= DateFrom)
                                              && (row.DateTime <= DateTo)
                                              )
                               .Select(q =>
                                   new RetailerLedgerList
                                   {
                                       DateTime = q.DateTime,
                                       Date = q.Date,
                                       DepositeAmount = q.Deposite
                                   }).ToList();
                List<RetailerLedgerList> depoList = getDepAmo.Concat(getDepAmo_Pro).ToList();
                // getDepAmo.Concat(getDepAmo_Pro).ToList();
                return depoList;
            }

        }



        #region FORGET PASSWORD
        [HttpPost]
        public ActionResult ForgotPassword()
        {
            return PartialView();

        }

        [HttpGet]
        public ActionResult ResetPasswardEmail(string RetCode, long? Mob)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    General tc = new General();
                    string[] charPool = "1-2-3-4-5-6-7-8-9-0".Split('-');
                    StringBuilder rs = new StringBuilder();
                    int length = 10;
                    Random rnd = new Random();
                    while (length-- > 0)
                    {
                        int index = (int)(rnd.NextDouble() * charPool.Length);
                        if (charPool[index] != "-")
                        {
                            rs.Append(charPool[index]);
                            charPool[index] = "-";
                        }
                        else
                            length++;
                    }
                    var NewPassward = rs.ToString();

                    var user = new Users_MSTR();

                    //if (UserId == "")
                    //{
                    user = db.Users_MSTR.Where(r => r.RetailerCode == RetCode && r.MobileNo == Mob && r.IsActive == true).FirstOrDefault();

                    // }

                    //else
                    //{

                    //    user = db.Users.Where(r => r.UserName == UserId && r.IsActive == true).FirstOrDefault();
                    //}

                    if (user != null)
                    {

                        user.Password = NewPassward;
                        //user.ConfirmPassward = NewPassward;
                        db.Entry(user).State = EntityState.Modified;
                        db.SaveChanges();
                        string msgBody = "Dear" + user.Name
                            + ",Your password reset successfully."
                                                  + "Code:" + user.RetailerCode
                                                  + ",User Id:" + user.UserName
                                                  + ",New Password:" + user.Password;

                        string mobileNo = Convert.ToString(user.MobileNo);

                        //tc.sendSMS(mobileNo, msgBody);


                        return RedirectToAction("Login", new { Msg = "New Password Has Been Send To Your Given Mobile Number" });
                    }

                    else
                    {
                        return RedirectToAction("Login", new { Err = "Mobile Number Or Code Is Not Valid" });

                    }
                }
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                        }
                    }
                    throw;
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    return RedirectToAction("ShowAllPlan", new { Err = "User details  not  saved successfully.." });

                }
                //----------------------------------------MAIL SENDING CODE________--------------------------------------------------------//

            }
        }

        [HttpPost]
        public ActionResult ForgotPasswordMobile()
        {
            return PartialView();

        }

        [HttpGet]
        public ActionResult ResetPasswardEmailMobile(string RetCode, long? Mob)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    General tc = new General();
                    string[] charPool = "1-2-3-4-5-6-7-8-9-0".Split('-');
                    StringBuilder rs = new StringBuilder();
                    int length = 10;
                    Random rnd = new Random();
                    while (length-- > 0)
                    {
                        int index = (int)(rnd.NextDouble() * charPool.Length);
                        if (charPool[index] != "-")
                        {
                            rs.Append(charPool[index]);
                            charPool[index] = "-";
                        }
                        else
                            length++;
                    }
                    var NewPassward = rs.ToString();

                    var user = new Users_MSTR();

                    //if (UserId == "")
                    //{
                    user = db.Users_MSTR.Where(r => r.RetailerCode == RetCode && r.MobileNo == Mob && r.IsActive == true).FirstOrDefault();

                    // }

                    //else
                    //{

                    //    user = db.Users.Where(r => r.UserName == UserId && r.IsActive == true).FirstOrDefault();
                    //}

                    if (user != null)
                    {

                        user.Password = NewPassward;
                        //user.ConfirmPassward = NewPassward;
                        db.Entry(user).State = EntityState.Modified;
                        db.SaveChanges();
                        string msgBody = "Dear" + user.Name
                            + ",Your password reset successfully."
                                                  + "Code:" + user.RetailerCode
                                                  + ",User Id:" + user.UserName
                                                  + ",New Password:" + user.Password;

                        string mobileNo = Convert.ToString(user.MobileNo);

                        //tc.sendSMS(mobileNo, msgBody);


                        return RedirectToAction("MobileLogin", new { Msg = "New Password Has Been Send To Your Given Mobile Number" });
                    }

                    else
                    {
                        return RedirectToAction("MobileLogin", new { Err = "Mobile Number Or Code Is Not Valid" });

                    }
                }
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                        }
                    }
                    throw;
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    return RedirectToAction("ShowAllPlan", new { Err = "User details  not  saved successfully.." });

                }
                //----------------------------------------MAIL SENDING CODE________--------------------------------------------------------//

            }
        }
        #endregion


        #region WEBSITE LOGIN

        public ActionResult LandWebsite()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                WebsiteModelView model = new WebsiteModelView();
                var area = db.OperationArea_MSTR.ToList();
                var zone = db.Zone_MSTR.ToList();
                List<AreaDisplay> list = new List<AreaDisplay>();

                List<NoticeDisplay> list2 = new List<NoticeDisplay>();

                foreach (var item in area)
                {
                    AreaDisplay areaDisp = new AreaDisplay();
                    List<ZoneDisplay> list1 = new List<ZoneDisplay>();
                    var areazone = zone.Where(r => r.AreaId == item.Id).ToList();
                    areaDisp.Area = item.AreaName;
                 
                    var retailer= db.Retailer_MSTR.Where(r => r.AreaId == item.Id && r.IsActive == true).ToList();
                    areaDisp.TotalRetailer = retailer.Count();
                    foreach (var item1 in areazone)
                    {
                        ZoneDisplay zoneDisp = new ZoneDisplay();
                        zoneDisp.Zone = item1.Zone;
                        zoneDisp.TotalRetailer = retailer.Where(r => r.ZoneCode == item1.Id).Count();
                        list1.Add(zoneDisp);
                    }
                    areaDisp.ZoneDisplayList = list1;
                    list.Add(areaDisp);
                }
                model.AreaDisplayList = list;
                var notice = db.Notifications.ToList();
                foreach (var item in notice)
                {
                    NoticeDisplay dispNot = new NoticeDisplay();
                    dispNot.Date = item.DateString;
                    dispNot.Description = item.Notice;
                    dispNot.IsActive = item.Status;
                    list2.Add(dispNot);
                }
                model.NoticeDisplayList = list2;
                return View(model);
            }
        }


        #endregion

        #region Notice MASTER
        public ActionResult NoticeList(string Msg, string Err)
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
                var notice = db.Notifications.ToList();
                return View(notice);
            }
        }

        public ActionResult CreateNotice()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateNotice(Notification model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.Notice = model.Notice;
                    model.Status = model.Status;
                    model.DateString = model.DateString;
                    model.Date = DateTime.ParseExact(model.DateString, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    db.Notifications.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("NoticeList", new { Msg = "Notice Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("NoticeList", new { Err = "Notice Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditNotice(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var details = db.Notifications.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditNotice(Notification model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";

                    int userId = Convert.ToInt32(Session["userid"]);

                    model.Notice = model.Notice;
                    model.Status = model.Status;
                    model.DateString = model.DateString;
                    model.Date = DateTime.ParseExact(model.DateString, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("NoticeList", new { Msg = "Notice Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("NoticeList", new { Err = "Notice Updation Failed...." });
                }
            }
        }

        public ActionResult ViewNotice(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Notifications.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }
        #endregion
    }
}
