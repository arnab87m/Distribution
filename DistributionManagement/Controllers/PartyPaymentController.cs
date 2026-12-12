using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Globalization;
using System.Transactions;
using System.Data.Entity.Validation;
namespace DistributionManagement.Controllers
{
      [SessionExpire]
    public class PartyPaymentController : Controller
    {
        //
        // GET: /PartyPayment/

          public ActionResult PartyPaymentListShow(string Msg, string Err)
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
                  var party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                  {
                      Value = s.Id,
                      Text = s.PartyCode + "-" + s.Name
                  }).ToList();
                  ViewBag.Party = party;
                  return View();
              }
          }
          public ActionResult PartyPaymentList(int partyId, string dateFrom, string DateTo, string Msg, string Err)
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
               var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            int AreaId = Convert.ToInt32(Session["areaid"]);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (partyId == 10000000)
                {
                    var party = db.PartyPayment_Penalty.Include("Party_MSTR").Where(r => r.AreaId == AreaId && r.Penalty == 0 && r.DateTime >= DateFrom && r.DateTime <= dateTo).ToList();
                    return View(party);
                }
                else {
                    var party = db.PartyPayment_Penalty.Include("Party_MSTR").Where(r => r.AreaId == AreaId && r.Penalty == 0 && r.PartyId == partyId && r.DateTime >= DateFrom && r.DateTime <= dateTo).ToList();
                    return View(party);
                }
              
              
            }
        }
        public ActionResult CreatePartyPayment(string Msg, string Err)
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
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreatePartyPayment(PartyPayment_Penalty model)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        int fYear = Convert.ToInt32(Session["fid"]);
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        model.CreatedBy = 1;
                        model.CreatedOn = DateTime.Now;
                        model.AreaId = areaId;
                        model.FyId = fYear;
                        model.OpeningBalance = party.OpeningBalance==null?0:party.OpeningBalance;
                        model.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        model.Penalty = model.Penalty == null ? 0 : model.Penalty;
                      
                        db.PartyPayment_Penalty.Add(model);

                        party.OpeningBalance = party.OpeningBalance + model.Deposite;

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("PartyPaymentList", new { partyId = 10000000, dateFrom = model.Date, DateTo = model.Date, Msg = "Party Payment Saved Successfully...." });
                    }
                    //catch {
                    //    scope.Dispose();
                    //    return RedirectToAction("CreatePartyPayment", new { Msg = "Party Payment Failed...." });
                    //}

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
                return RedirectToAction("PartyPaymentListShow", new { Err = "User details  not  saved successfully.." });

            }
                }
            }
        }

        public ActionResult EditPartyPayment(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);

                var details = db.PartyPayment_Penalty.Where(r => r.Id == id).FirstOrDefault();

                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                return View(details);
            }
        }

        [HttpPost]
        public ActionResult EditPartyPayment(PartyPayment_Penalty model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    int AreaId = Convert.ToInt32(Session["areaid"]);
                    var roleId = Convert.ToInt32(Session["RoleId"]);
                    var chkEdit = db.Edit_Setting.Where(c => c.AreaId == AreaId && c.RoleId==roleId).FirstOrDefault();
                    var editLimit = model.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                    if (DateTime.Now > editLimit)
                    {
                        return RedirectToAction("PartyPaymentList", new {partyId=10000000,dateFrom=model.Date,DateTo=model.Date, Err = "This Transaction is not editable" });
                    }
                 

                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = 1;
                    model.AreaId = AreaId;
                    model.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    model.Penalty = model.Penalty == null ? 0 : model.Penalty;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("PartyPaymentList", new {partyId=model.PartyId,dateFrom=model.Date,DateTo=model.Date, Msg = "Party Payment Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("PartyPaymentListShow", new { Err = "Party Payment Updation Failed...." });
                }
            }
        }
    }
}
