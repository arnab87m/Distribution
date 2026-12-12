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

namespace DistributionManagement.Controllers
{
    public class CrateDepositeController : Controller
    {
        public ActionResult CrateDepositeListShow(string Msg, string Err, string date)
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
        public ActionResult CrateDepositeList(int partyId, string dateFrom, string DateTo, string Msg, string Err)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            int areaId = Convert.ToInt32(Session["areaid"]);
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (partyId == 10000000)
                {
                    var crateDeposite = db.CrateDeposites.Include("Party_MSTR").Include("Depo_MSTR").Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= dateTo).OrderBy(o => o.DateTime).ToList();
                    return View(crateDeposite);
                }

                else
                {
                    var crateDeposite = db.CrateDeposites.Include("Party_MSTR").Include("Depo_MSTR").Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= dateTo && r.PartyId == partyId).OrderBy(o => o.DateTime).ToList();
                    return View(crateDeposite);
                }


            }
        }

        public ActionResult CrateDepositeListReceipt(string ChallanNo)
        {

            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var crateDeposite = db.CrateDeposites.Include("Party_MSTR").Include("Depo_MSTR").Where(r => r.AreaId == areaId && r.ReceiptNo == ChallanNo).OrderBy(o => o.DateTime).ToList();
                return View(crateDeposite);
            }
        }
        public ActionResult CreateCrateDeposite(string Msg, string Err)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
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
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                var Depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.DepoCode + "-" + s.Name
                }).ToList();
                ViewBag.depo = Depo;

                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateCrateDeposite(CrateDeposite model)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {

                        var checkcodeDuplicate = db.CrateDeposites.Any(c => c.AreaId == areaId && c.ReceiptNo == model.ReceiptNo);
                        if (checkcodeDuplicate)
                        {
                            return RedirectToAction("CrateDepositeListShow", new { Err = "Receipt No Already Exist..." });
                        }
                        model.CreatedBy = 1;
                        model.AreaId = areaId;
                        model.CreatedOn = DateTime.Now;
                        model.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var tomorrow = DateTime.Now.AddDays(1);
                        if (model.DateTime > tomorrow)
                        {
                            return RedirectToAction("CrateDepositeListShow", new { Msg = "You Are Not Able To Entry Crate on" + " " + model.Date });
                        }
                        db.CrateDeposites.Add(model);
                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("CrateDepositeListShow", new { Msg = "Crate Deposite Saved Successfully...." });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateCrateDeposite", new { Err = "Crate Deposit Does Not Save Successfully...." });
                    }
                }
            }
        }

        public ActionResult EditCrateDeposite(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                var Depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.DepoCode + "-" + s.Name
                }).ToList();
                ViewBag.depo = Depo;
                var details = db.CrateDeposites.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditCrateDeposite(CrateDeposite model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {

                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = 1;

                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("CrateDepositeListShow", new { Msg = "Crate Deposit Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("EditCrateDeposite", new { Err = "Crate Deposit Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteCrateDeposite(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.CrateDeposites.Where(r => r.Id == Id).FirstOrDefault();
                    db.CrateDeposites.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("CrateDepositeList", new { Msg = "Crate Deposit Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("CrateDepositeList", new { Err = "Crate Deposit Is Not Deleted. It Is Used In Application Data...." });
                }
            }
        }

        public ActionResult CrateDepositeReport()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;
                return View();
            }
        }

        public ActionResult DepoWisrCrateReport(string dateFrom, string dateTo, int depoId, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                CrateDepositeModelView model = new CrateDepositeModelView();
                List<CrateDepositeDetails> milkDemandList = new List<CrateDepositeDetails>();

                var openCrateRec = db.MilkPurchases
                .Where(r => r.AreaId == areaId && r.DateTime < DateFrom && r.PartyId == partyId && r.DepoId == depoId)
                .Select(s => new CrateDepositeDetails
                {
                    DepoId = s.DepoId,
                    DepoName = s.Depo_MSTR.Name,
                    opeReceiveCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                    Date = s.Date,
                    DateTime = s.DateTime
                }).ToList();

                var crateReceive = db.MilkPurchases
                  .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId && r.DepoId == depoId)

                  .Select(s => new CrateDepositeDetails
                  {
                      DepoId = s.DepoId,
                      DepoName = s.Depo_MSTR.Name,
                      ReceiveCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                      Date = s.Date,
                      DateTime = s.DateTime
                  }).ToList();

                var openCrateDeposite = db.CrateDeposites
               .Where(r => r.AreaId == areaId && r.DateTime < DateFrom && r.PartyId == partyId && r.DepoId == depoId)

               .Select(s => new CrateDepositeDetails
               {
                   DepoId = s.DepoId,
                   DepoName = s.Depo_MSTR.Name,
                   opeDepositeCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                   Date = s.Date,
                   DateTime = s.DateTime

               }).ToList();

                var crateDeposite = db.CrateDeposites
                 .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId && r.DepoId == depoId)

                 .Select(s => new CrateDepositeDetails
                 {
                     DepoId = s.DepoId,
                     DepoName = s.Depo_MSTR.Name,
                     DepositeCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                     Date = s.Date,
                     DateTime = s.DateTime

                 }).ToList();

                //var final = openCrateRec.Concat(crateReceive).Concat(openCrateDeposite).Concat(crateDeposite).ToList();
                var final = crateReceive.Concat(crateDeposite).ToList();

                var details = final.GroupBy(g => g.DateTime).Select(s => new CrateDepositeDetails
                {
                    // Date = s.Key.Date,
                    DepoId = depoId,
                    PartyId = partyId,
                    //DepoName = s.DepoName,
                    // OpeningCrate = s.Sum(g => g.opeReceiveCrate) - s.Sum(g => g.opeDepositeCrate),
                    //  OpeningCrate = openCrateRec.Sum(g => g.opeReceiveCrate) - openCrateDeposite.Sum(g => g.opeDepositeCrate),
                    ReceiveCrate = s.Sum(g => g.ReceiveCrate),
                    DepositeCrate = s.Sum(g => g.DepositeCrate),
                    Day = s.Sum(g => g.ReceiveCrate) - s.Sum(g => g.DepositeCrate),
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    Date = s.Select(q => q.Date).FirstOrDefault(),
                    DateTime = s.Key,
                    // ClosingCrate = (s.Sum(g => g.opeReceiveCrate) + s.Sum(g => g.ReceiveCrate)) - (s.Sum(g => g.opeDepositeCrate) + s.Sum(g => g.DepositeCrate))
                }).OrderBy(o => o.DateTime).ToList();
                model.FinalOpeningCrate = openCrateRec.Sum(g => g.opeReceiveCrate) - openCrateDeposite.Sum(g => g.opeDepositeCrate);
                model.crateDepositeList = details;
                return PartialView(model);
            }
        }

        public ActionResult GetCrateDepositeReport(string dateFrom, string dateTo, int partyId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                CrateDepositeModelView model = new CrateDepositeModelView();
                List<CrateDepositeDetails> milkDemandList = new List<CrateDepositeDetails>();

                var openCrateRec = db.MilkPurchases
                .Where(r => r.AreaId == areaId && r.DateTime < DateFrom && r.PartyId == partyId)
                .GroupBy(q => new { q.DepoId })
                .Select(s => new CrateDepositeDetails
                {
                    DepoId = s.Key.DepoId,
                    DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                    opeReceiveCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                    // Date = s.Key.Date
                }).ToList();

                var crateReceive = db.MilkPurchases
                  .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId)
                  .GroupBy(q => new { q.DepoId })
                  .Select(s => new CrateDepositeDetails
                  {
                      DepoId = s.Key.DepoId,
                      DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                      ReceiveCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                      //Date = s.Key.Date
                  }).ToList();

                var openCrateDeposite = db.CrateDeposites
               .Where(r => r.AreaId == areaId && r.DateTime < DateFrom && r.PartyId == partyId)
               .GroupBy(q => new { q.DepoId })
               .Select(s => new CrateDepositeDetails
               {
                   DepoId = s.Key.DepoId,
                   DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                   opeDepositeCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                   // Date = s.Key.Date
               }).ToList();

                var crateDeposite = db.CrateDeposites
                 .Where(r => r.AreaId == areaId && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId)
                 .GroupBy(q => new { q.DepoId })
                 .Select(s => new CrateDepositeDetails
                 {
                     DepoId = s.Key.DepoId,
                     DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                     DepositeCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                     // Date = s.Key.Date
                 }).ToList();

                var final = openCrateRec.Concat(crateReceive).Concat(openCrateDeposite).Concat(crateDeposite).ToList();

                var details = final.GroupBy(g => new { g.DepoId }).Select(s => new CrateDepositeDetails
                {
                    // Date = s.Key.Date,
                    DepoName = s.Select(q => q.DepoName).FirstOrDefault(),
                    DepoId = s.Key.DepoId,
                    OpeningCrate = s.Sum(g => g.opeReceiveCrate) - s.Sum(g => g.opeDepositeCrate),
                    ReceiveCrate = s.Sum(g => g.ReceiveCrate),
                    DepositeCrate = s.Sum(g => g.DepositeCrate),
                    Day = s.Sum(g => g.ReceiveCrate) - s.Sum(g => g.DepositeCrate),
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    PartyId = partyId,
                    ClosingCrate = (s.Sum(g => g.opeReceiveCrate) + s.Sum(g => g.ReceiveCrate)) - (s.Sum(g => g.opeDepositeCrate) + s.Sum(g => g.DepositeCrate))
                }).ToList();

                model.crateDepositeList = details;
                return PartialView(model);
            }
        }

        public ActionResult CrateDeposite_PDFLink(string dateFrom, string dateTo, int partyId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("CrateDeposite_PDF", new { dateFrom = dateFrom, dateTo = dateTo, partyId = partyId, area = areaId }) { FileName = "CrateDepositeReport.pdf" };
            }
            catch
            {
                return RedirectToAction("CrateDepositeReport");
            }
        }

        [HttpGet]
        public ActionResult CrateDeposite_PDF(string dateFrom, string dateTo, int partyId, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                CrateDepositeModelView model = new CrateDepositeModelView();
                List<CrateDepositeDetails> milkDemandList = new List<CrateDepositeDetails>();

                var openCrateRec = db.MilkPurchases
                .Where(r => r.AreaId == area && r.DateTime < DateFrom && r.PartyId == partyId)
                .GroupBy(q => new { q.DepoId })
                .Select(s => new CrateDepositeDetails
                {
                    DepoId = s.Key.DepoId,
                    DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                    opeReceiveCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                    // Date = s.Key.Date
                }).ToList();

                var crateReceive = db.MilkPurchases
                  .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId)
                  .GroupBy(q => new { q.DepoId })
                  .Select(s => new CrateDepositeDetails
                  {
                      DepoId = s.Key.DepoId,
                      DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                      ReceiveCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                      //Date = s.Key.Date
                  }).ToList();

                var openCrateDeposite = db.CrateDeposites
               .Where(r => r.AreaId == area && r.DateTime < DateFrom && r.PartyId == partyId)
               .GroupBy(q => new { q.DepoId })
               .Select(s => new CrateDepositeDetails
               {
                   DepoId = s.Key.DepoId,
                   DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                   opeDepositeCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                   // Date = s.Key.Date
               }).ToList();

                var crateDeposite = db.CrateDeposites
                 .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId)
                 .GroupBy(q => new { q.DepoId })
                 .Select(s => new CrateDepositeDetails
                 {
                     DepoId = s.Key.DepoId,
                     DepoName = s.Select(q => q.Depo_MSTR.Name).FirstOrDefault(),
                     DepositeCrate = s.Sum(g => g.NoOfCrate) == null ? 0 : s.Sum(g => g.NoOfCrate),
                     // Date = s.Key.Date
                 }).ToList();

                var final = openCrateRec.Concat(crateReceive).Concat(openCrateDeposite).Concat(crateDeposite).ToList();

                var details = final.GroupBy(g => new { g.DepoId }).Select(s => new CrateDepositeDetails
                {
                    // Date = s.Key.Date,
                    DepoName = s.Select(q => q.DepoName).FirstOrDefault(),
                    DepoId = s.Key.DepoId,
                    OpeningCrate = s.Sum(g => g.opeReceiveCrate) - s.Sum(g => g.opeDepositeCrate),
                    ReceiveCrate = s.Sum(g => g.ReceiveCrate),
                    DepositeCrate = s.Sum(g => g.DepositeCrate),
                    Day = s.Sum(g => g.ReceiveCrate) - s.Sum(g => g.DepositeCrate),
                    ClosingCrate = (s.Sum(g => g.opeReceiveCrate) + s.Sum(g => g.ReceiveCrate)) - (s.Sum(g => g.opeDepositeCrate) + s.Sum(g => g.DepositeCrate))
                }).ToList();

                model.crateDepositeList = details;
                return PartialView(model);
            }

        }

        public ActionResult DateWiseCrateDeposite_PDFLink(string dateFrom, string dateTo, int partyId, int depoId)
        {
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("DateWiseCrateDeposite_PDF", new { dateFrom = dateFrom, dateTo = dateTo, partyId = partyId, area = areaId, depo = depoId }) { FileName = "DateWiseCrateDepositeReport.pdf" };
            }
            catch
            {
                return RedirectToAction("CrateDepositeReport");
            }
        }

        [HttpGet]
        public ActionResult DateWiseCrateDeposite_PDF(string dateFrom, string dateTo, int partyId, int area, int depo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.depoName = db.Depo_MSTR.Where(r => r.Id == depo).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                CrateDepositeModelView model = new CrateDepositeModelView();
                List<CrateDepositeDetails> milkDemandList = new List<CrateDepositeDetails>();

                var openCrateRec = db.MilkPurchases
              .Where(r => r.AreaId == area && r.DateTime < DateFrom && r.PartyId == partyId && r.DepoId == depo)
              .Select(s => new CrateDepositeDetails
              {
                  DepoId = s.DepoId,
                  DepoName = s.Depo_MSTR.Name,
                  opeReceiveCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                  Date = s.Date
              }).ToList();

                var crateReceive = db.MilkPurchases
                  .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId && r.DepoId == depo)

                  .Select(s => new CrateDepositeDetails
                  {
                      DepoId = s.DepoId,
                      DepoName = s.Depo_MSTR.Name,
                      ReceiveCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                      Date = s.Date

                  }).ToList();

                var openCrateDeposite = db.CrateDeposites
                .Where(r => r.AreaId == area && r.DateTime < DateFrom && r.PartyId == partyId && r.DepoId == depo)

                .Select(s => new CrateDepositeDetails
                {
                    DepoId = s.DepoId,
                    DepoName = s.Depo_MSTR.Name,
                    opeDepositeCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                    Date = s.Date

                }).ToList();

                var crateDeposite = db.CrateDeposites
                 .Where(r => r.AreaId == area && r.DateTime >= DateFrom && r.DateTime <= DateTo && r.PartyId == partyId && r.DepoId == depo)

                 .Select(s => new CrateDepositeDetails
                 {
                     DepoId = s.DepoId,
                     DepoName = s.Depo_MSTR.Name,
                     DepositeCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                     Date = s.Date

                 }).ToList();

                // var final = openCrateRec.Concat(crateReceive).Concat(openCrateDeposite).Concat(crateDeposite).ToList();
                var final = crateReceive.Concat(crateDeposite).ToList();

                var details = final.GroupBy(g => new { g.Date }).Select(s => new CrateDepositeDetails
                {
                    Date = s.Key.Date,
                    DepoName = s.Select(q => q.DepoName).FirstOrDefault(),
                    DepoId = depo,
                    // OpeningCrate = s.Sum(g => g.opeReceiveCrate) - s.Sum(g => g.opeDepositeCrate),
                    // OpeningCrate = openCrateRec.Sum(g => g.opeReceiveCrate) - openCrateDeposite.Sum(g => g.opeDepositeCrate),
                    ReceiveCrate = s.Sum(g => g.ReceiveCrate),
                    DepositeCrate = s.Sum(g => g.DepositeCrate),
                    Day = s.Sum(g => g.ReceiveCrate) - s.Sum(g => g.DepositeCrate),
                    // ClosingCrate = (s.Sum(g => g.opeReceiveCrate) + s.Sum(g => g.ReceiveCrate)) - (s.Sum(g => g.opeDepositeCrate) + s.Sum(g => g.DepositeCrate))
                }).ToList();
                model.FinalOpeningCrate = openCrateRec.Sum(g => g.opeReceiveCrate) - openCrateDeposite.Sum(g => g.opeDepositeCrate);
                model.crateDepositeList = details;
                return PartialView(model);
            }

        }


        #region DEPO AND DATE WISE CRATE REPORT
        public ActionResult DepoWiseCrate()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.Name
                }).ToList();
                ViewBag.depo = depo;
                return View();
            }
        }

        public ActionResult DepoWiseCrateDetails(string dateFrom, string dateTo, int depoId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.depoName = db.Depo_MSTR.Where(r => r.Id == depoId).Select(s => s.Name).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == depoId).Select(s => s.AreaName).FirstOrDefault();
                CrateDepositeModelView model = new CrateDepositeModelView();
                List<CrateDepositeDetails> milkDemandList = new List<CrateDepositeDetails>();


                var crateReceive = db.MilkPurchases
                  .Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo && r.DepoId == depoId)

                  .Select(s => new CrateDepositeDetails
                  {
                      DepoId = s.DepoId,
                      DepoName = s.Depo_MSTR.Name,
                      ReceiveCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                      Date = s.Date,
                      DateTime = s.DateTime,
                      ReceiptNo = s.ChallanNo,
                      Shift = s.Shift,
                      ZoneName=s.Zone_MSTR.Zone

                  }).ToList();



                var crateDeposite = db.CrateDeposites
                 .Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo && r.DepoId == depoId)

                 .Select(s => new CrateDepositeDetails
                 {
                     DepoId = s.DepoId,
                     DepoName = s.Depo_MSTR.Name,
                     DepositeCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                     Date = s.Date,
                     DateTime = s.DateTime,
                     ReceiptNo = s.ReceiptNo,
                     Shift = "Morning",
                     ZoneName=s.Party_MSTR.Zone_MSTR.Zone

                 }).ToList();

                // var final = openCrateRec.Concat(crateReceive).Concat(openCrateDeposite).Concat(crateDeposite).ToList();0  
                var final = crateReceive.Concat(crateDeposite).ToList();

                var details = final.Select(s => new CrateDepositeDetails
                {
                    Date = s.Date,
                    DateTime = s.DateTime,
                    DepoName = s.DepoName,
                    DepoId = depoId,
                    ReceiptNo = s.ReceiptNo,
                    ReceiveCrate = s.ReceiveCrate ?? 0,
                    DepositeCrate = s.DepositeCrate ?? 0,
                    Shift = s.Shift,
                    ZoneName=s.ZoneName
                    
                }).ToList();
                model.crateDepositeList = details.OrderBy(o => o.DateTime).ToList();
                return PartialView(model);

            }
        }
        #endregion


        #region ZONE AND DATE WISE CRATE REPORT
        public ActionResult ZoneWiseCrate()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var depo = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.Zone
                }).ToList();
                ViewBag.depo = depo;
                return View();
            }
        }

        public ActionResult ZoneWiseCrateDetails(string dateFrom, string dateTo, int depoId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateFrom = dateFrom;
                ViewBag.dateTo = dateTo;
                ViewBag.depoName = db.Zone_MSTR.Where(r => r.Id == depoId).Select(s => s.Zone).FirstOrDefault();
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == depoId).Select(s => s.AreaName).FirstOrDefault();
                CrateDepositeModelView model = new CrateDepositeModelView();
                List<CrateDepositeDetails> milkDemandList = new List<CrateDepositeDetails>();


                var crateReceive = db.MilkPurchases
                  .Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo && r.ZoneId == depoId)

                  .Select(s => new CrateDepositeDetails
                  {
                      DepoId = s.DepoId,
                      DepoName = s.Depo_MSTR.Name,
                      ReceiveCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                      Date = s.Date,
                      DateTime = s.DateTime,
                      ReceiptNo = s.ChallanNo,
                      Shift = s.Shift,
                      ZoneName = s.Zone_MSTR.Zone

                  }).ToList();



                var crateDeposite = db.CrateDeposites
                 .Where(r => r.DateTime >= DateFrom && r.DateTime <= DateTo && r.Party_MSTR.ZoneId == depoId)

                 .Select(s => new CrateDepositeDetails
                 {
                     DepoId = s.DepoId,
                     DepoName = s.Depo_MSTR.Name,
                     DepositeCrate = s.NoOfCrate == null ? 0 : s.NoOfCrate,
                     Date = s.Date,
                     DateTime = s.DateTime,
                     ReceiptNo = s.ReceiptNo,
                     Shift = "Morning",
                     ZoneName = s.Party_MSTR.Zone_MSTR.Zone

                 }).ToList();

                // var final = openCrateRec.Concat(crateReceive).Concat(openCrateDeposite).Concat(crateDeposite).ToList();0  
                var final = crateReceive.Concat(crateDeposite).ToList();

                var details = final.Select(s => new CrateDepositeDetails
                {
                    Date = s.Date,
                    DateTime = s.DateTime,
                    DepoName = s.DepoName,
                    DepoId = depoId,
                    ReceiptNo = s.ReceiptNo,
                    ReceiveCrate = s.ReceiveCrate ?? 0,
                    DepositeCrate = s.DepositeCrate ?? 0,
                    Shift = s.Shift,
                    ZoneName=s.ZoneName

                }).ToList();
                model.crateDepositeList = details.OrderBy(o => o.DateTime).ToList();
                return PartialView(model);

            }
        }
        #endregion
    }
}
