using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Globalization;
using System.Transactions;

namespace DistributionManagement.Controllers
{
    [SessionExpire]
    public class RetailerDiscountController : Controller
    {
        //
        // GET: /RetailerDiscount/

        public ActionResult RetailerDiscountList(string Msg, string Err)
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
            int fYear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var discount = db.RetailerDiscounts.Include("Retailer_MSTR").Where(r => r.AreaId == AreaId).ToList();
                return View(discount);
            }
        }
        public ActionResult CreateRetailerDiscount(string Msg, string Err)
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
                var Retailer = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RetailerCode + "-" + s.RetailerName
                }).ToList();
                ViewBag.party = Retailer;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateRetailerDiscount(RetailerDiscount model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    try
                    {
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        int fYear = Convert.ToInt32(Session["fid"]);
                        model.CreatedBy = 1;
                        model.CreatedOn = DateTime.Now;
                        model.AreaId = areaId;
                        model.FyId = fYear;
                        model.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.RetailerDiscounts.Add(model);
                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("RetailerDiscountList", new { Msg = "Retailer Discount Saved Successfully...." });
                    }
                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateRetailerDiscount", new { Msg = "Retailer Discount Given Failed...." });
                    }
                }
            }
        }

        public ActionResult EditRetailerDiscount(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);
                var details = db.RetailerDiscounts.Where(r => r.Id == id).FirstOrDefault();

                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = details.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (chkEdit == null)
                {
                    return RedirectToAction("RetailerDiscountList", new { Msg = "You Are Not Able To Edit Deposite" + " " + details.Date });
                }

                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("RetailerDiscountList", new { Err = "This Transaction is not editable" });
                }

                var Retailer = db.Retailer_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RetailerCode + "-" + s.RetailerName
                }).ToList();
                ViewBag.party = Retailer;

                return View(details);
            }
        }

        [HttpPost]
        public ActionResult EditRetailerDiscount(RetailerDiscount model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var roleId = Convert.ToInt32(Session["RoleId"]);
                    int AreaId = Convert.ToInt32(Session["areaid"]);
                    //var chkEdit = db.Settings.Where(c => c.AreaId ==AreaId && c.Name == "Days Allows To Edit").FirstOrDefault();
                    //var editLimit = model.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                    //if (DateTime.Now > editLimit)
                    //{
                    //    return RedirectToAction("RetailerDiscountList", new { Err = "This Transaction is not editable" });
                    //}

                    var chkEdit = db.Edit_Setting.Where(c => c.AreaId == AreaId && c.RoleId == roleId).FirstOrDefault();
                    var editLimit = model.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                    if (chkEdit == null)
                    {
                        return RedirectToAction("RetailerDiscountList", new { Err = "This Transaction is not editable" });
                    }
                    if (DateTime.Now > editLimit)
                    {
                        return RedirectToAction("RetailerDiscountList", new { Err = "This Transaction is not editable" });
                    }


                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = 1;
                    model.AreaId = AreaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("RetailerDiscountList", new { Msg = "Retailer Discount Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RetailerDiscountList", new { Err = "Retailer Discount Updation Failed...." });
                }
            }
        }

    }
}
