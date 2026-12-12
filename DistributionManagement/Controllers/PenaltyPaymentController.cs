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
    public class PenaltyPaymentController : Controller
    {
        //
        // GET: /PenaltyPayment/

        public ActionResult PenaltyPaymentList(string Msg, string Err)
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
                var party = db.PartyPayment_Penalty.Include("Party_MSTR").Where(r => r.AreaId == AreaId && r.Deposite == 0).ToList();
                return View(party);
            }
        }
        public ActionResult CreatePenaltyPayment(string Msg, string Err)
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
        public ActionResult CreatePenaltyPayment(PartyPayment_Penalty model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                      
                        model.CreatedBy = 1;
                        model.CreatedOn = DateTime.Now;
                        model.AreaId = areaId;
                        model.FyId = fYear;
                        model.OpeningBalance = party.OpeningBalance;
                        model.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        model.Deposite = model.Deposite == null ? 0 : model.Deposite;
                        db.PartyPayment_Penalty.Add(model);

                     
                        party.OpeningBalance = party.OpeningBalance - model.Penalty;

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("PenaltyPaymentList", new { Msg = "Penalty Payment Saved Successfully...." });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreatePenaltyPayment", new { Msg = "Penalty Payment Failed...." });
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

        public ActionResult EditPenaltyPayment(int id)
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
        public ActionResult EditPenaltyPayment(PartyPayment_Penalty model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int AreaId = Convert.ToInt32(Session["areaid"]);
                    var chkEdit = db.Settings.Where(c => c.AreaId == AreaId && c.Name == "Days Allows To Edit").FirstOrDefault();
                    var editLimit = model.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                    if (DateTime.Now > editLimit)
                    {
                        return RedirectToAction("PenaltyPaymentList", new { Err = "This Transaction is not editable" });
                    }
                 

                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = 1;
                    model.AreaId = AreaId;
                    model.Deposite = model.Deposite == null ? 0 : model.Deposite;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("PenaltyPaymentList", new { Msg = "Penalty Payment Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("PenaltyPaymentList", new { Err = "Penalty Payment Updation Failed...." });
                }
            }
        }

    }
}
