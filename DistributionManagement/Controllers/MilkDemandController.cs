using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Globalization;
using System.Transactions;
using System.Net.Mail;
using DistributionManagement.Models.Repository;


namespace DistributionManagement.Controllers
{
    [SessionExpire]
    public class MilkDemandController : Controller
    {
        private const string DateFormat = "dd/MM/yyyy";
        private const string CultureName = "es-AR";

        private int GetAreaId()
        {
            int areaId;
            return Int32.TryParse(Convert.ToString(Session["areaid"]), out areaId) ? areaId : 0;
        }

        private int GetUserId()
        {
            int userId;
            return Int32.TryParse(Convert.ToString(Session["userid"]), out userId) ? userId : 0;
        }

        private int GetRoleId()
        {
            int roleId;
            return Int32.TryParse(Convert.ToString(Session["RoleId"]), out roleId) ? roleId : 0;
        }

        private int GetFinancialYearId()
        {
            int financialYearId;
            return Int32.TryParse(Convert.ToString(Session["fid"]), out financialYearId) ? financialYearId : 0;
        }

        private void SetFeedback(string message, string error)
        {
            if (!String.IsNullOrWhiteSpace(message))
            {
                ViewBag.Message = message;
            }
            else
            {
                ViewBag.Error = error;
            }
        }

        private DateTime ParseDemandDate(string value)
        {
            DateTime date;
            if (DateTime.TryParseExact(value, DateFormat,
                CultureInfo.CreateSpecificCulture(CultureName),
                DateTimeStyles.None, out date))
            {
                return date;
            }

            throw new FormatException("Demand date must use the dd/MM/yyyy format.");
        }

        private decimal GetOpeningBalance(sinhamarketingEntities db, long retailerId)
        {
            return db.FYear_OpeningBalance
                .Where(r => r.RetailerId == retailerId)
                .Select(r => r.OpeningBalance)
                .FirstOrDefault() ?? 0;
        }

        private string GetUserName(IDictionary<long, string> users, long? userId)
        {
            if (!userId.HasValue)
            {
                return "NA";
            }

            string name;
            return users.TryGetValue(userId.Value, out name) ? name : "NA";
        }

        private string FormatDate(DateTime? value)
        {
            return value.HasValue
                ? value.Value.ToString(DateFormat, CultureInfo.CreateSpecificCulture(CultureName))
                : "NA";
        }

        public ActionResult MilkListSHow(string Msg, string Err, string date)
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
        public ActionResult MilkDemandList(long? retailerId, string dateFrom, string DateTo, string Msg, string Err)
        {
            SetFeedback(Msg, Err);
            int areaId = GetAreaId();

            try
            {
                DateTime from = ParseDemandDate(dateFrom);
                DateTime to = ParseDemandDate(DateTo);

                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {
                    IQueryable<MilkDemand> demandQuery = db.MilkDemands
                        .Include("Retailer_MSTR.Zone_MSTR")
                        .Include("Trip_MSTR")
                        .Where(r => r.AreaId == areaId && r.DateTime >= from && r.DateTime <= to);

                    if (retailerId.HasValue && retailerId.Value != 10000000)
                    {
                        demandQuery = demandQuery.Where(r => r.RetailerId == retailerId.Value);
                    }

                    List<MilkDemand> demands = demandQuery
                        .OrderByDescending(r => r.DateTime)
                        .ThenBy(r => r.Retailer_MSTR.RetailerCode)
                        .ToList();

                    Dictionary<long, string> users = db.Users_MSTR
                        .Where(r => r.AreaId == areaId && r.IsActive == true)
                        .Select(r => new { r.Id, r.Name })
                        .ToList()
                        .ToDictionary(r => r.Id, r => r.Name);

                    List<long> demandIds = demands.Select(r => r.Id).ToList();
                    Dictionary<long, List<MilkDemandDetail>> detailsByDemand = db.MilkDemandDetails
                        .Include("MilkType_MSTR")
                        .Where(r => demandIds.Contains(r.MilkDemandId))
                        .ToList()
                        .GroupBy(r => r.MilkDemandId)
                        .ToDictionary(r => r.Key, r => r.ToList());

                    List<MilkDemandModelView> model = demands.Select(demand =>
                    {
                        List<MilkDemandDetail> details;
                        detailsByDemand.TryGetValue(demand.Id, out details);

                        return new MilkDemandModelView
                        {
                            RetailerCode = demand.Retailer_MSTR.RetailerCode,
                            Id = demand.Id,
                            RetailerName = demand.Retailer_MSTR.RetailerName,
                            Zone = demand.Retailer_MSTR.Zone_MSTR.Zone,
                            OpeningBalance = demand.OpeningBalance,
                            ClosingBalance = demand.ClosingBalance,
                            TripName = demand.Trip_MSTR != null ? demand.Trip_MSTR.TripDescription : String.Empty,
                            MrNo = demand.MrNo,
                            Date = demand.Date,
                            Deposite = demand.Deposite ?? 0,
                            CreBy = GetUserName(users, demand.CreatedBy),
                            CreOn = FormatDate(demand.CreatedOn),
                            ModBy = GetUserName(users, demand.ModifiedBy),
                            ModOn = FormatDate(demand.ModifiedOn),
                            milkList = (details ?? new List<MilkDemandDetail>())
                                .Select(detail => new MilkTypeList
                                {
                                    MilkType = detail.MilkType_MSTR.MilkType,
                                    MorningDemand = detail.MorningDemand,
                                    EveningDemand = detail.EveningDemand,
                                    Rate = detail.Rate
                                }).ToList()
                        };
                    }).ToList();

                    return View(model);
                }
            }
            catch (FormatException)
            {
                return RedirectToAction("MilkListSHow",
                    new { Err = "Invalid date format. Use dd/MM/yyyy.", date = dateFrom });
            }
        }



        public ActionResult MilkDemandToday(string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }

            long? AreaId = Convert.ToInt32(Session["areaid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                List<MilkDemandModelView> model = new List<MilkDemandModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.Today;
                var users = db.Users_MSTR.ToList();
                var milkDemand = db.MilkDemands.Where(r => r.AreaId == AreaId && r.CreatedOn >= DateFrom).OrderByDescending(q => q.CreatedOn).ThenBy(t => t.Retailer_MSTR.RetailerCode).ToList();
                var milkDemandDetailsTotal = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == AreaId && r.MilkDemand.CreatedOn >= DateFrom);
                foreach (var item in milkDemand)
                {
                    GetRetailerClosing clo = new GetRetailerClosing();
                    var closing = clo.GetRetailerClosingDetails(item.RetailerId, AreaId);
                    closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == item.RetailerId).FirstOrDefault().OpeningBalance ?? 0;
                    List<MilkTypeList> milkList = new List<MilkTypeList>();
                    MilkDemandModelView list = new MilkDemandModelView();
                    list.RetailerCode = item.Retailer_MSTR.RetailerCode;
                    list.Id = item.Id;
                    list.RetailerName = item.Retailer_MSTR.RetailerName;
                    list.Zone = item.Retailer_MSTR.Zone_MSTR.Zone;
                    list.OpeningBalance = item.OpeningBalance;
                    list.ClosingBalance = closing;
                    list.TripName = item.Trip_MSTR.TripDescription;
                    list.MrNo = item.MrNo;
                    list.Date = item.Date;
                    list.Deposite = item.Deposite == null ? 0 : item.Deposite;
                    list.CreBy = item.CreatedBy == null ? "NA" : users.Where(r => r.Id == item.CreatedBy).Select(s => s.Name).FirstOrDefault();
                    list.CreOn = item.CreatedOn == null ? "NA" : Convert.ToDateTime(item.CreatedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    list.ModBy = item.ModifiedBy == null ? "NA" : users.Where(r => r.Id == item.ModifiedBy).Select(s => s.Name).FirstOrDefault();
                    list.ModOn = item.ModifiedOn == null ? "NA" : Convert.ToDateTime(item.ModifiedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    var milkDemandDetails = milkDemandDetailsTotal.Where(r => r.MilkDemandId == item.Id).ToList();
                    foreach (var item1 in milkDemandDetails)
                    {
                        MilkTypeList list1 = new MilkTypeList();
                        list1.MilkType = item1.MilkType_MSTR.MilkType;
                        list1.MorningDemand = item1.MorningDemand;
                        list1.EveningDemand = item1.EveningDemand;
                        list1.Rate = item1.Rate;
                        milkList.Add(list1);
                    }
                    list.milkList = milkList;
                    model.Add(list);
                    // TotalDemand = item.MilkDemandDetails.Sum(q => q.MorningDemand) + item.MilkDemandDetails.Sum(q => q.EveningDemand),

                }


                return View(model);
            }
        }

        public ActionResult EditedMilkDemand(long? MilkDemandId,string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }

            long? AreaId = Convert.ToInt32(Session["areaid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                List<MilkDemandModelView> model = new List<MilkDemandModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.Today;
                var users = db.Users_MSTR.ToList();
                var milkDemand = db.MilkDemand_Tracker.Where(r => r.MilkDemand_Id==MilkDemandId).OrderByDescending(q => q.CreatedOn).ThenBy(t => t.Retailer_MSTR.RetailerCode).ToList();
                //var milkDemandDetailsTotal = db.MilkDemandDetails.Where(r => r.MilkDemand.AreaId == AreaId && r.MilkDemand.CreatedOn >= DateFrom);
                foreach (var item in milkDemand)
                {
                    GetRetailerClosing clo = new GetRetailerClosing();
                    var closing = clo.GetRetailerClosingDetails(item.RetailerId, AreaId);
                    closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == item.RetailerId).FirstOrDefault().OpeningBalance ?? 0;
                    List<MilkTypeList> milkList = new List<MilkTypeList>();
                    MilkDemandModelView list = new MilkDemandModelView();
                    list.RetailerCode = item.Retailer_MSTR.RetailerCode;
                    list.Id = item.Id;
                    list.RetailerName = item.Retailer_MSTR.RetailerName;
                    list.Zone = item.Retailer_MSTR.Zone_MSTR.Zone;
                    list.OpeningBalance = item.OpeningBalance;
                    list.ClosingBalance = closing;
                    list.TripName = item.Trip_MSTR.TripDescription;
                    list.MrNo = item.MrNo;
                    list.Date = item.Date;
                    list.Deposite = item.Deposite == null ? 0 : item.Deposite;
                    list.CreBy = item.CreatedBy == null ? "NA" : users.Where(r => r.Id == item.CreatedBy).Select(s => s.Name).FirstOrDefault();
                    list.CreOn = item.CreatedOn == null ? "NA" : Convert.ToDateTime(item.CreatedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    list.ModBy = item.ModifiedBy == null ? "NA" : users.Where(r => r.Id == item.ModifiedBy).Select(s => s.Name).FirstOrDefault();
                    list.ModOn = item.ModifiedOn == null ? "NA" : Convert.ToDateTime(item.ModifiedOn).ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    var milkDemandDetails = db.MilkDemandDetail_Tracker.Where(r => r.MilkDemand_TrackerId == item.Id).ToList();
                    foreach (var item1 in milkDemandDetails)
                    {
                        MilkTypeList list1 = new MilkTypeList();
                        list1.MilkType = item1.MilkType_MSTR.MilkType;
                        list1.MorningDemand = item1.MorningDemand;
                        list1.EveningDemand = item1.EveningDemand;
                        list1.Rate = item1.Rate;
                        milkList.Add(list1);
                    }
                    list.milkList = milkList;
                    model.Add(list);
                    // TotalDemand = item.MilkDemandDetails.Sum(q => q.MorningDemand) + item.MilkDemandDetails.Sum(q => q.EveningDemand),

                }


                return View(model);
            }
        }

        public ActionResult CreateMilkDemand(MilkDemandModelView model, string Msg, string Err)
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

                //var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                //{
                //    Id = s.Id,
                //    Name = s.TripId
                //}).ToList();
                //ViewBag.Trip = trip;

                if (lastTransaction == null)
                { model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                else
                {
                    model.Date = lastTransaction.Date; //model.BankId = lastTransaction.BankId; 
                }

                //model.GivenDate = DateTime.Today;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult CreateMilkDemand(MilkDemandModelView model)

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

                //var retailerCode = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                //{
                //    Id = s.Id,
                //    Name = s.RetailerCode + "-" + s.RetailerName
                //}).ToList();
                //ViewBag.retailer = retailerCode;

                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);
                if (demDate > tomorrow)
                {
                    return RedirectToAction("CreateMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }


                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }

                else
                {

                    var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                    if (DateTime.Now > editLimit)
                    {
                        return RedirectToAction("CreateMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                    }
                }


                //var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                //{
                //    Id = s.Id,
                //    Name = s.TripId
                //}).ToList();
                //ViewBag.Trip = trip;

                //var retailerCode = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                //{
                //    Id = s.Id,
                //    Name = s.RetailerCode + "-" + s.RetailerName
                //}).ToList();
                //ViewBag.retailer = retailerCode;

                //var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                //{
                //    Id = s.Id,
                //    Name = s.Name
                //}).ToList();

                //ViewBag.bank = Bank;

                var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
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
                    decimal? totalDemand = 0;
                    var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId && r.IsActive == true).FirstOrDefault();
                    if (ret == null)
                    {
                        return RedirectToAction("CreateMilkDemand",
                            new { Err = "You do not have permission to create a demand for this retailer." });
                    }
                    bool duplicateDemand = db.MilkDemands.Any(c =>
                        c.AreaId == areaId &&
                        c.RetailerId == model.RetailerId &&
                        c.Trip == model.Trip &&
                        c.Date == model.Date);
                    if (duplicateDemand)
                    {
                        ViewBag.focus = 1;
                        ViewBag.Error = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip ";
                        //return View(model);
                        return RedirectToAction("CreateMilkDemand", new { Msg = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });

                    }

                    if (model.Trip == null)
                    {
                        ViewBag.focus = 1;
                        ViewBag.Error = "You haven't choose the trip properly.Please try again.";
                        //return View(model);
                        return RedirectToAction("CreateMilkDemand", new { Msg = "You haven't choose the trip properly.Please try again." });

                    }

                    try
                    {


                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();

                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1) - (chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }

                            }


                        }

                        var entryDt = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var yr = entryDt.Year;
                        if (entryDt.Month < 4)
                        {
                            yr = entryDt.Year - 1;
                        }
                        var startDt = "01/04/" + yr;
                        var dateTime = DateTime.ParseExact(startDt, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var totalMilkDemand = db.MilkDemands.Where(r => r.AreaId == areaId && r.DateTime >= dateTime);
                        int invoiceNo = totalMilkDemand.Count() == 0 ? 1 : (int)(totalMilkDemand.Max(r => r.InvoiceNo) + 1);


                        MilkDemand milkDemand = new MilkDemand();
                        milkDemand.AreaId = areaId;
                        milkDemand.FyId = fYear;
                        milkDemand.RetailerId = model.RetailerId;
                        milkDemand.OpeningBalance = model.OpeningBalance;
                        milkDemand.ClosingBalance = model.ClosingBalance;
                        milkDemand.Trip = model.Trip == null ? 1 : model.Trip;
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

                        var mor = "";
                        var eve = "";

                        foreach (var item in model.milkList)
                        {
                            if (item.Amount != 0)
                            {
                                MilkDemandDetail milkDemandDetail = new MilkDemandDetail();
                                milkDemandDetail.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                                milkDemandDetail.MilkDemandId = milkDemand.Id;
                                milkDemandDetail.TripId = model.Trip == null ? 1 : model.Trip;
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


                        milkDemand.TotalDemand = totalDemand;

                        db.SaveChanges();



                        var depositeMilkDemand = milkDemand.Deposite;
                        var totalDemandSMS = (model.milkList.Sum(s => s.MorningDemand) + model.milkList.Sum(s => s.EveningDemand));
                        var RetMobNo = ret.MobileNo;
                        //=================================================SEND MAIL =============================================
                        if (RoleName.Trim() == "Retailer")
                        {

                            var mailRec = db.Users_MSTR.Where(r => r.AreaId == areaId && r.Role_MSTR.RoleName == "Super Admin" || r.Role_MSTR.RoleName == "Sub Admin").ToList();
                            foreach (var item in mailRec)
                            {
                                MailMessage mail = new MailMessage();
                                mail.To.Add(item.EmailId);
                                mail.From = new MailAddress("sinhamarketingmadhu@gmail.com", "Sinha Marketing");
                                mail.Subject = "Milk Demand";
                                string body = "";
                                body = "Retailer Code-" + ret.RetailerCode + "submitted milk demand with deposite of"
                                    + milkDemand.Deposite + "in bank" + milkDemand.Bank_MSTR.Name;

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
                                    //client.Send(mail);
                                    string mobileNo = Convert.ToString(item.MobileNo);
                                    // tc.sendSMS(mobileNo, body);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }

                        //===============CLOSING CALCULATION====================================
                        using (sinhamarketingEntities db1 = new sinhamarketingEntities())
                        {
                            GetRetailerClosing clo = new GetRetailerClosing();
                            var closing = clo.GetRetailerClosingDetails(ret.Id, areaId);
                            closing = closing + db1.FYear_OpeningBalance.Where(r => r.RetailerId == ret.Id).FirstOrDefault().OpeningBalance ?? 0;
                            closing = Math.Round(Convert.ToDecimal(closing), 2);
                            //var closing = GetRetailerClosingDetails(retId, areaId, fYear);

                            // =====================================================================================================

                            //====================================SEND SMS TO RETAILER======================================================


                            string body1 = "";
                            //body1 = "YOUR DEMAND(Retailer Code:" + ret.RetailerCode + ") WITH DEPOSIT OF RS"
                            //    + depositeMilkDemand + " " + "AND MILK " + totalDemandSMS + " LT. AND  VALUE OF MILK IS RS " 
                            //    + totalDemand + " SUBMITTED SUCCESSFULLY NOW YOUR BALANCE IS Rs." + Convert.ToString(closing);

                            //body1 = "Your demand on " + model.Date + " of Mor-" + mor + " Eve-" + eve + " with deposit of Rs. " + depositeMilkDemand + " and closing balance Rs." + Convert.ToString(closing) + " submitted";
                            //body1 = "Dear retailer " + ret.RetailerName + " your demand " + mor + " " + eve + " with deposit of Rs " + depositeMilkDemand + " placed and now your balence is " + Convert.ToString(closing);
                            //body1 = "Dear retailer " + ret.RetailerName + " (" + ret.RetailerCode + ")" + " your demand " + totalDemand + " with deposit of rs " + depositeMilkDemand + " placed and now your balence is " + Convert.ToString(closing);
                            body1 = "Dear " + ret.RetailerName + ",your demand on " + model.Date + " is Rs. " + totalDemand + " with deposit of Rs. " + depositeMilkDemand + " is placed and your current balance is Rs.  " + Convert.ToString(closing) + "-SINHA MARKETING";
                            body1 = Convert.ToString(body1);
                            string mobileNo1 = Convert.ToString(RetMobNo);

                            tc.sendSMSDemand(mobileNo1, body1);
                            milkDemand.ClosingBalance = closing;
                            db.SaveChanges();
                            //=======================================================================================================
                        }


                        scope.Complete();

                        return RedirectToAction("CreateMilkDemand", new { Msg = "Milk Order Saved Successfully for " + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });

                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateMilkDemand", new { Err = "Milk Order Creation Failed for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                }
            }
        }

        //======================================================CODE COMMENT FOR NEW SELECT 2 ADD==================================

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
                var closing = clo.GetRetailerClosingDetails(detailRetail.Id, areaId);
                var fyearClo = db.FYear_OpeningBalance.Where(r => r.RetailerId == detailRetail.Id).FirstOrDefault();

                if (fyearClo == null)
                {
                    FYear_OpeningBalance bal = new FYear_OpeningBalance();
                    bal.AreaId = areaId;
                    bal.Fyear = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).Select(s => s.Year).FirstOrDefault();
                    bal.OpeningBalance = 0;
                    bal.OpeningDate = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).Select(s => s.StartDate).FirstOrDefault();
                    bal.RetailerId = detailRetail.Id;
                    db.FYear_OpeningBalance.Add(bal);
                    db.SaveChanges();
                }

                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == detailRetail.Id).FirstOrDefault().OpeningBalance ?? 0;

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
                    model.BankId = detailRetail.BankId;
                }
                else
                {
                    model.Date = lastTransaction.Date;
                    model.BankId = detailRetail.BankId;

                }



                var milkDetails = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == detailRetail.ZoneCode && r.MilkType_MSTR.IsActive == true).OrderBy(o => o.MilkCode).ToList();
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
                return View("CreateMilkDemand", model);
            }
        }

        //public ActionResult RetailerDetails(int RetId)
        //{
        //    var culture = "es-AR";
        //    string dateFormat = "dd/MM/yyyy";
        //    MilkDemandModelView model = new MilkDemandModelView();
        //    List<MilkTypeList> milkTypeList = new List<MilkTypeList>();
        //    int areaId = Convert.ToInt32(Session["areaid"]);
        //    int userid = Convert.ToInt32(Session["userid"]);
        //    using (sinhamarketingEntities db = new sinhamarketingEntities())
        //    {
        //        var lastTransaction = db.MilkDemands.Where(r => r.AreaId == areaId && r.CreatedBy == userid).OrderByDescending(q => q.Id).FirstOrDefault();

        //        var retailerCode = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
        //        {
        //            Id = s.Id,
        //            Name = s.RetailerCode + "-" + s.RetailerName
        //        }).ToList();
        //        ViewBag.retailer = retailerCode;

        //        var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
        //        {
        //            Id = s.Id,
        //            Name = s.Name
        //        }).ToList();
        //        ViewBag.bank = Bank;
        //        var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
        //        {
        //            Id = s.Id,
        //            Name = s.TripId
        //        }).OrderBy(r => r.Name.Trim()).ToList();
        //        ViewBag.Trip = trip;


        //        int fYear = Convert.ToInt32(Session["fid"]);

        //        var detailRetail = db.Retailer_MSTR.Where(r => r.Id == RetId && r.AreaId == areaId).FirstOrDefault();
        //        int retid = Convert.ToInt32(detailRetail.Id);
        //        //string DateTran=lastTransaction.Date;
        //        GetRetailerClosing clo = new GetRetailerClosing();
        //        var closing = clo.GetRetailerClosingDetails(detailRetail.Id, areaId);
        //        var fyearClo = db.FYear_OpeningBalance.Where(r => r.RetailerId == detailRetail.Id).FirstOrDefault();

        //        if (fyearClo == null)
        //        {
        //            FYear_OpeningBalance bal = new FYear_OpeningBalance();
        //            bal.AreaId = areaId;
        //            bal.Fyear = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).Select(s => s.Year).FirstOrDefault();
        //            bal.OpeningBalance = 0;
        //            bal.OpeningDate = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).Select(s => s.StartDate).FirstOrDefault();
        //            bal.RetailerId = detailRetail.Id;
        //            db.FYear_OpeningBalance.Add(bal);
        //            db.SaveChanges();
        //        }

        //        closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == detailRetail.Id).FirstOrDefault().OpeningBalance ?? 0;

        //        decimal? getCloDtls = closing;

        //        model.Zone = detailRetail.Zone_MSTR.ZoneCode + "-" + detailRetail.Zone_MSTR.Zone;
        //        //model.ClosingBalance = detailRetail.ClosingBalance;
        //        //model.OpeningBalance = detailRetail.ClosingBalance;
        //        model.ClosingBalance = getCloDtls;
        //        model.OpeningBalance = getCloDtls;
        //        model.TripName = db.Trip_MSTR.Where(r => r.Id == detailRetail.TripId).Select(s => s.TripId).FirstOrDefault();
        //        model.RetailerId = detailRetail.Id;
        //        model.RetailerName = detailRetail.RetailerName;
        //        model.RetailerCode = detailRetail.RetailerCode;
        //        model.Trip = detailRetail.TripId;

        //        if (lastTransaction == null)
        //        {
        //            model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
        //            model.BankId = detailRetail.BankId;
        //        }
        //        else
        //        {
        //            model.Date = lastTransaction.Date;
        //            model.BankId = detailRetail.BankId;

        //        }



        //        var milkDetails = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == detailRetail.ZoneCode).OrderBy(o => o.MilkCode).ToList();
        //        foreach (var item in milkDetails)
        //        {
        //            milkTypeList.Add(new MilkTypeList
        //            {
        //                MilkType = item.MilkType_MSTR.MilkType,
        //                Rate = item.RetailerPrice,
        //                MilkTypeId = item.MilkType_MSTR.Id
        //            });
        //        }
        //        model.milkList = milkTypeList;
        //        return View("CreateMilkDemand", model);
        //    }
        //}

        //private decimal? GetRetailerClosingDetails(int retailerId, int areaId, int fYear)
        //{

        //    var culture = "es-AR";
        //    string dateFormat = "dd/MM/yyyy";

        //    // var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
        //    using (sinhamarketingEntities db = new sinhamarketingEntities())
        //    {
        //        var DateFrom = db.FinancualYear_MSTR.FirstOrDefault().StartDate;
        //        var DateTo = DateTime.Now.AddDays(10);
        //        var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
        //        var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo).Sum(s => s.Deposite);
        //        var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo);



        //        var details = db.MilkDemandDetails.Where(row =>
        //                                    row.MilkDemand.AreaId == areaId
        //                                 && row.MilkDemand.RetailerId == retailerId
        //                                 && (row.MilkDemand.DateTime >= DateFrom)
        //                                 && (row.MilkDemand.DateTime <= DateTo)
        //                                 ).Select(q =>
        //                      new RetailerLedgerList
        //                      {
        //                          MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
        //                      });

        //        var getProPurAmo = db.ProductDemands.Where(row =>
        //                             row.AreaId == areaId

        //                          && row.RetailerId == retailerId
        //                         && (row.DateTime >= DateFrom)
        //                          && (row.DateTime <= DateTo)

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
        //        // var prodAmoOnly = productDemand.FirstOrDefault().prodAmoOnly == null ? 0 : productDemand.Sum(s => s.prodAmoOnly);

        //        var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;
        //        // var prodAmoVat = productDemand == null ? 0 : productDemand.Sum(s => s.prodAmoVat);

        //        //  var prodAmo = prodAmoOnly + prodAmoVat;
        //        var prodAmo = getProPurAmo.Sum(s => s.ProductAmount) ?? 0;

        //        // var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;
        //        var milkDepo = milkDemand == null ? 0 : milkDemand;
        //        // var proDepo = productDemand.Sum(s => s.ProductDemand.Deposite) ?? 0;
        //        var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;
        //        //var proDepo = productDemand == null ? 0 : productDemand.Sum(s => s.proDepo);

        //        var totDepo = milkDepo + proDepo;

        //        var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo).Sum(s => s.Deposite) ?? 0;

        //        var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo).Sum(s => s.DiscountAmount) ?? 0;

        //        var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + (penalAmo));

        //        return OpeningBalanceFinal;
        //    }

        //}

        public JsonResult getRetail(string query = "")
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = GetAreaId();
                string search = String.IsNullOrWhiteSpace(query) ? String.Empty : query.Trim();
                var detailRetail = db.Retailer_MSTR
                    .Where(p => p.AreaId == areaId && p.IsActive == true &&
                        (search == String.Empty || p.RetailerCode.Contains(search)))
                    .OrderBy(p => p.RetailerCode)
                    .Take(20)
                    .Select(p => new
                    {
                        RetailerName = p.RetailerName,
                        Code = p.RetailerCode,
                        Id = p.Id
                    }).ToList();
                return Json(detailRetail, JsonRequestBehavior.AllowGet);
            }
        }



        public JsonResult getTrip(string query = "")
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = GetAreaId();
                string search = String.IsNullOrWhiteSpace(query) ? String.Empty : query.Trim();
                var detailTrip = db.Trip_MSTR
                    .Where(p => p.AreaId == areaId && p.IsActive == true &&
                        (search == String.Empty || p.TripDescription.Contains(search)))
                    .OrderBy(p => p.TripDescription)
                    .Take(20)
                    .Select(p => new
                    {
                        Trip = p.TripDescription,
                        Id = p.Id
                    }).ToList();
                return Json(detailTrip, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult chkTripDetails(string query = "")
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var productDetails = db.Trip_MSTR.Where(p => p.TripDescription.Contains(query) && p.AreaId == areaId)//&& p.Code == companyid) && p.BranchCode == Branchid)
                                       .Select(p => new
                                       {
                                           TripCode = p.TripDescription,
                                           Id = p.Id,
                                       }).FirstOrDefault();
                return Json(productDetails, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EditMilkDemand(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                decimal? totalDemand = 0;
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                MilkDemandModelView model = new MilkDemandModelView();
                List<MilkTypeList> milkDemandDetail = new List<MilkTypeList>();

                var demand = db.MilkDemands.Where(r => r.Id == id).FirstOrDefault();
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                if (demand == null)
                {
                    return RedirectToAction("MilkDemandList",
                        new { retailerId = 10000000, dateFrom = DateTime.Today.ToString(DateFormat), DateTo = DateTime.Today.ToString(DateFormat), Err = "Milk demand not found." });
                }
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }
                if (!demand.CreatedOn.HasValue)
                {
                    return RedirectToAction("MilkDemandList",
                        new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "This transaction cannot be verified for editing." });
                }
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "This Transaction is not editable" });
                }

                var Bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.bank = Bank;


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
                model.OpeningBalance = (model.ClosingBalance + demand.TotalDemand) - model.Deposite;
                model.Date = demand.Date;
                model.Trip = demand.Trip;
                model.TripName = demand.Trip_MSTR.TripDescription;
                model.RetailerName = demand.Retailer_MSTR.RetailerName;
                model.RetailerCode = demand.Retailer_MSTR.RetailerCode;
                model.RetailerId = demand.RetailerId;
                model.Zone = demand.Retailer_MSTR.Zone_MSTR.ZoneCode + "-" + demand.Retailer_MSTR.Zone_MSTR.Zone;


                var milkDetails = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == demand.Retailer_MSTR.ZoneCode && r.MilkType_MSTR.IsActive == true).ToList();

                var demandDetails = db.MilkDemandDetails.Where(r => r.MilkDemandId == demand.Id).ToList();

                foreach (var item1 in milkDetails)
                {
                    var final = demandDetails.Where(r => r.MilkTypeId == item1.MilkCode).FirstOrDefault();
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

                        totalDemand = totalDemand + ((final.MorningDemand + final.EveningDemand) * final.Rate);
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
                model.GrandDemand = totalDemand;
                model.milkList = milkDemandDetail.OrderBy(o => o.MilkTypeId).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditMilkDemand(MilkDemandModelView model)
        {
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
                    var roleId = Convert.ToInt32(Session["RoleId"]);
                    int fYear = Convert.ToInt32(Session["fid"]);
                    decimal? totalDemand = 0;
                    try
                    {
                        int userId = Convert.ToInt32(Session["userid"]);
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var RoleName = db.Users_MSTR.Where(r => r.Id == userId).Select(s => s.Role_MSTR.RoleName).FirstOrDefault();
                        var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId).FirstOrDefault();
                        var demand = db.MilkDemands.Where(r => r.Id == model.Id).FirstOrDefault();

                        MilkDemand_Tracker tracker = new MilkDemand_Tracker();
                        tracker.MilkDemand_Id = demand.Id;
                        tracker.RetailerId = demand.RetailerId;
                        tracker.OpeningBalance = demand.OpeningBalance;
                        tracker.ClosingBalance = demand.ClosingBalance;
                        tracker.Trip = demand.Trip;
                        tracker.MrNo = demand.MrNo;
                        tracker.Deposite = demand.Deposite;
                        tracker.TotalDemand = demand.TotalDemand;
                        tracker.CreatedBy = userId;
                        tracker.CreatedOn = DateTime.Now;
                        tracker.Date = demand.Date;
                        tracker.BankId = demand.BankId;
                        tracker.AreaId = areaId;
                        tracker.FyId = fYear;
                        tracker.DateTime = demand.DateTime;
                        tracker.InvoiceNo = demand.InvoiceNo;
                        tracker.Status = "Edited";
                        db.MilkDemand_Tracker.Add(tracker);



                        var depositeRs = demand.Deposite;
                        demand.Deposite = model.Deposite;
                        demand.Trip = model.Trip;
                        demand.MrNo = model.MrNo;
                        demand.BankId = model.BankId;
                        demand.ClosingBalance = model.ClosingBalance;
                        demand.TotalDemand = model.GrandDemand;
                        demand.ModifiedBy = userId;
                        demand.ModifiedOn = DateTime.Now;
                        demand.InvoiceNo = model.InvoiceNo;

                   



                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1);
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            else
                            {
                                var cLimit = ((ret.CreditLimit == null ? 0 : ret.CreditLimit) * -1) - (chkCreditLimit.Amount == null ? 0 : chkCreditLimit.Amount);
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

                            //        return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                            //    }
                            //}
                        }

                        //var checkcodeDuplicate = db.MilkDemands.Where(c => c.AreaId == areaId && c.RetailerId == model.RetailerId && c.Trip == model.Trip && c.Date == model.Date).ToList();
                        //if (checkcodeDuplicate.Count() > 0)
                        //{
                        //    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        //}

                        var demandDetails = db.MilkDemandDetails.Where(r => r.MilkDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            MilkDemandDetail_Tracker demandDetrail_Tracker = new MilkDemandDetail_Tracker();
                            demandDetrail_Tracker.MilkDemand_TrackerId = tracker.Id;
                            demandDetrail_Tracker.MilkTypeId = item.MilkTypeId;
                            demandDetrail_Tracker.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                            demandDetrail_Tracker.MorningDemand = item.MorningDemand == null ? 0 : item.MorningDemand;
                            demandDetrail_Tracker.Rate = item.Rate;
                            demandDetrail_Tracker.TripId = model.Trip;
                            db.MilkDemandDetail_Tracker.Add(demandDetrail_Tracker);
                           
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
                            milkDemandDetail.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                            milkDemandDetail.MorningDemand = item.MorningDemand == null ? 0 : item.MorningDemand;
                            milkDemandDetail.Rate = item.Rate;
                            milkDemandDetail.TripId = model.Trip;
                            db.MilkDemandDetails.Add(milkDemandDetail);
                            totalDemand = totalDemand + ((milkDemandDetail.EveningDemand + milkDemandDetail.MorningDemand) * milkDemandDetail.Rate);
                        }

                        demand.TotalDemand = totalDemand;
                        tracker.TotalDemand = totalDemand;
                        db.SaveChanges();

                        var dDate = demand.Date;
                        var depositModel = model.Deposite;
                        var retMobileNo = ret.MobileNo;
                        int retId = Convert.ToInt32(ret.Id);
                        GetRetailerClosing clo = new GetRetailerClosing();
                        var closing = clo.GetRetailerClosingDetails(retId, areaId);
                        closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == retId).FirstOrDefault().OpeningBalance ?? 0;


                        scope.Complete();

                        if (depositeRs != model.Deposite)
                        {

                            var depositeDate = dDate;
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
                        // return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                        return RedirectToAction("MilkListSHow", new { Msg = "Milk Order Edited Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });

                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditMilkDemand", new { id = model.Id, Err = "Milk Order Edit is Failed" });
                    }
                }

            }
        }

        public ActionResult EditMilkDemandNew(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                MilkDemandModelView model = new MilkDemandModelView();
                List<MilkTypeList> milkDemandDetail = new List<MilkTypeList>();

                var demand = db.MilkDemands.Where(r => r.Id == id).FirstOrDefault();
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                if (demand == null)
                {
                    return RedirectToAction("MilkDemandList",
                        new { retailerId = 10000000, dateFrom = DateTime.Today.ToString(DateFormat), DateTo = DateTime.Today.ToString(DateFormat), Err = "Milk demand not found." });
                }
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateMilkDemand", new { Msg = "You are not allowed to edit this demand." });
                }
                if (!demand.CreatedOn.HasValue)
                {
                    return RedirectToAction("MilkDemandList",
                        new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "This transaction cannot be verified for editing." });
                }
                var editLimit = demand.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "This Transaction is not editable" });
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
                GetRetailerClosing clo = new GetRetailerClosing();
                var closing = clo.GetRetailerClosingDetails(demand.RetailerId, areaId);
                closing = closing + db.FYear_OpeningBalance.Where(r => r.RetailerId == demand.RetailerId).FirstOrDefault().OpeningBalance ?? 0;

                model.ClosingBalance = closing;
                model.Deposite = demand.Deposite == null ? 0 : demand.Deposite;
                model.MrNo = demand.MrNo;
                model.OpeningBalance = (model.ClosingBalance + demand.TotalDemand) - model.Deposite;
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
                    var final = demandDetails.Where(r => r.MilkTypeId == item1.MilkCode).FirstOrDefault();
                    if (final != null)
                    {
                        milkDemandDetail.Add(new MilkTypeList
                        {
                            EveningDemand = final.EveningDemand,
                            MorningDemand = final.MorningDemand,
                            Rate = item1.RetailerPrice,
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

                model.milkList = milkDemandDetail.OrderBy(o => o.MilkTypeId).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditMilkDemandNew(MilkDemandModelView model)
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
                        var demand = db.MilkDemands.Where(r => r.Id == model.Id).FirstOrDefault();


                        MilkDemand_Tracker tracker = new MilkDemand_Tracker();
                        tracker.MilkDemand_Id = demand.Id;
                        tracker.RetailerId = demand.RetailerId;
                        tracker.OpeningBalance = demand.OpeningBalance;
                        tracker.ClosingBalance = demand.ClosingBalance;
                        tracker.Trip = demand.Trip;
                        tracker.MrNo = demand.MrNo;
                        tracker.Deposite = demand.Deposite;
                        tracker.TotalDemand = demand.TotalDemand;
                        tracker.CreatedBy = userId;
                        tracker.CreatedOn = DateTime.Now;
                        tracker.Date = demand.Date;
                        tracker.BankId = demand.BankId;
                        tracker.AreaId = areaId;
                        tracker.FyId = demand.FyId;
                        tracker.DateTime = demand.DateTime;
                        tracker.InvoiceNo = demand.InvoiceNo;
                        tracker.Status = "Edited";
                        db.MilkDemand_Tracker.Add(tracker);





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
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= model.ClosingBalance)
                                {
                                    return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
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

                            //        return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                            //    }
                            //}
                        }

                        //var checkcodeDuplicate = db.MilkDemands.Where(c => c.AreaId == areaId && c.RetailerId == model.RetailerId && c.Trip == model.Trip && c.Date == model.Date).ToList();
                        //if (checkcodeDuplicate.Count() > 0)
                        //{
                        //    return RedirectToAction("CreateMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip " });
                        //}

                        var demandDetails = db.MilkDemandDetails.Where(r => r.MilkDemandId == model.Id).ToList();
                        foreach (var item in demandDetails)
                        {
                            MilkDemandDetail_Tracker demandDetrail_Tracker = new MilkDemandDetail_Tracker();
                            demandDetrail_Tracker.MilkDemand_TrackerId = tracker.Id;
                            demandDetrail_Tracker.MilkTypeId = item.MilkTypeId;
                            demandDetrail_Tracker.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                            demandDetrail_Tracker.MorningDemand = item.MorningDemand == null ? 0 : item.MorningDemand;
                            demandDetrail_Tracker.Rate = item.Rate;
                            demandDetrail_Tracker.TripId = model.Trip;
                            db.MilkDemandDetail_Tracker.Add(demandDetrail_Tracker);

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
                            milkDemandDetail.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                            milkDemandDetail.MorningDemand = item.MorningDemand == null ? 0 : item.MorningDemand;
                            milkDemandDetail.Rate = item.Rate;
                            milkDemandDetail.TripId = model.Trip;
                            db.MilkDemandDetails.Add(milkDemandDetail);
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("MilkListSHow", new { Msg = "Milk Order Edited Successfully for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")", date = model.Date });
                        // return RedirectToAction("MilkDemandList", new { retailerId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditMilkDemand", new { id = model.Id, Err = "Milk Order Edit is Failed " });
                    }
                }

            }
        }

        #region OLD MILK RATE

        public ActionResult CreateOldMilkDemand(MilkDemandModelView model, string Msg, string Err)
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
        public ActionResult CreateOldMilkDemand(MilkDemandModelView model)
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
                    return RedirectToAction("CreateOldMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }


                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateOldMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }

                else
                {

                    var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                    if (DateTime.Now > editLimit)
                    {
                        return RedirectToAction("CreateOldMilkDemand", new { Msg = "You Are Not Able To Entry Demand on" + " " + model.Date });
                    }
                }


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
                    decimal? totalDemand = 0;
                    var ret = db.Retailer_MSTR.Where(r => r.Id == model.RetailerId && r.IsActive == true).FirstOrDefault();
                    if (ret == null)
                    {
                        return RedirectToAction("CreateOldMilkDemand",
                            new { Err = "You do not have permission to create a demand for this retailer." });
                    }
                    bool duplicateDemand = db.MilkDemands.Any(c =>
                        c.AreaId == areaId &&
                        c.RetailerId == model.RetailerId &&
                        c.Trip == model.Trip &&
                        c.Date == model.Date);
                    if (duplicateDemand)
                    {
                        ViewBag.focus = 1;
                        ViewBag.Error = "The Retailer" + " " + ret.RetailerName + " " + "Has Already Issues Demand In This Trip ";
                        return View(model);
                    }

                    if (model.Trip == null)
                    {
                        ViewBag.focus = 1;
                        ViewBag.Error = "You haven't choose the trip properly.Please try again.";
                        return View(model);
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

                        if (RoleName.Trim() != "Super Admin")
                        {
                            var chkCreditLimit = db.CreditLimitActions.Where(r => r.AreaId == areaId && r.RoleId == roleId).FirstOrDefault();
                            if (chkCreditLimit.Status == false)
                            {
                                var cLimit = ret.CreditLimit * -1;
                                if (cLimit >= ret.ClosingBalance)
                                {
                                    return RedirectToAction("CreateOldMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                                }
                            }

                            //var chkCreditLimit = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                            //if (chkCreditLimit.Allow == 1)
                            //{
                            //    var cLimit = ret.CreditLimit * -1;
                            //    if (cLimit >= ret.ClosingBalance)
                            //    {

                            //        return RedirectToAction("CreateOldMilkDemand", new { Err = "The Retailer" + " " + ret.RetailerName + " " + "Has Cross The Credit Limit...." });
                            //    }
                            //}
                        }


                        foreach (var item in model.milkList)
                        {
                            if (item.Amount != 0)
                            {
                                MilkDemandDetail milkDemandDetail = new MilkDemandDetail();
                                milkDemandDetail.EveningDemand = item.EveningDemand == null ? 0 : item.EveningDemand;
                                milkDemandDetail.MilkDemandId = milkDemand.Id;
                                milkDemandDetail.TripId = model.Trip == null ? trip.FirstOrDefault().Id : model.Trip;
                                milkDemandDetail.MilkTypeId = item.MilkTypeId;
                                milkDemandDetail.MorningDemand = item.MorningDemand == null ? 0 : item.MorningDemand;
                                milkDemandDetail.Rate = item.Rate;
                                db.MilkDemandDetails.Add(milkDemandDetail);
                                totalDemand = totalDemand + ((milkDemandDetail.EveningDemand + milkDemandDetail.MorningDemand) * milkDemandDetail.Rate);
                            }
                        }
                        milkDemand.TotalDemand = totalDemand;
                        db.SaveChanges();

                        scope.Complete();
                        return RedirectToAction("CreateOldMilkDemand", new { Msg = "Milk Order Saved Successfully for " + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateOldMilkDemand", new { Err = "Milk Order Creation Failed for" + ret.RetailerName + "(Code-" + ret.RetailerCode + ")" });
                    }
                }
            }
        }

        public ActionResult RetailerDetailsOld(string code, string Date)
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

                var CreateDate = DateTime.ParseExact(Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var milkType = db.MilkDemandDetails.Include("MilkDemand").Where(r => r.MilkDemand.DateTime == CreateDate && r.MilkDemand.AreaId == areaId && r.MilkDemand.Retailer_MSTR.ZoneCode == detailRetail.ZoneCode).Select(s => new { MilkType = s.MilkTypeId, MilkRate = s.Rate }).Distinct().ToList();
                var milkDetails = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneCode == detailRetail.ZoneCode).OrderBy(o => o.MilkCode).ToList();

                foreach (var item1 in milkType)
                {
                    var milkDetails1 = milkDetails.Where(r => r.MilkCode == item1.MilkType).FirstOrDefault();
                    if (milkDetails1 != null)
                    {
                        milkTypeList.Add(new MilkTypeList
                        {
                            MilkType = milkDetails1.MilkType_MSTR.MilkType,
                            Rate = item1.MilkRate,
                            MilkTypeId = item1.MilkType
                        });
                    }
                }
                //foreach (var item in milkDetails)
                //{
                //    milkTypeList.Add(new MilkTypeList
                //    {
                //        MilkType = item.MilkType_MSTR.MilkType,
                //        Rate = item.RetailerPrice,
                //        MilkTypeId = item.MilkType_MSTR.Id
                //    });
                //}
                model.milkList = milkTypeList;
                return View("CreateOldMilkDemand", model);
            }
        }

        #endregion
    }
}
