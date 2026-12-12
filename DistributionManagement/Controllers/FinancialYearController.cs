using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Net.Mail;
using System.Net;
using System.Web.Security;
using System.Globalization;
using System.Data;
using System.Data.Entity.Validation;
using System.Transactions;
using System.Text;

namespace DistributionManagement.Controllers
{
      [SessionExpire]
    public class FinancialYearController : Controller
    {
        //
        // GET: /FinancialYear/

        [HttpGet]
        public ActionResult CreateFinancial(string Msg, string Err)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var fym = new FinancialYearMasterModelView();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var fYear = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).FirstOrDefault();
               
                if (fYear == null)
                {
                  

                    if (Msg != null)
                    {
                        ViewBag.Message = Msg;
                    }
                    else
                    {
                        ViewBag.Error = Err;
                    }
                   
                    fym.StartDate = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    fym.EndDate = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));

                }
                else {
                    fym.StartDate = fYear.StartDate.Value.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                    fym.EndDate = fYear.EndDate.Value.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                }
                return View(fym);
            }


        }



        [HttpPost]
        public ActionResult CreateFinancial(FinancialYearMasterModelView financialyearmastermodelview)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    var culture = "es-AR";
                    string dateFormat = "dd/MM/yyyy";
                    var exist = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).FirstOrDefault();
                    if (exist != null)
                    {
                        exist.AreaId = areaId;
                        exist.StartDate = DateTime.ParseExact(financialyearmastermodelview.StartDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        exist.EndDate = DateTime.ParseExact(financialyearmastermodelview.EndDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var syear = exist.StartDate.Value.ToString("yy");
                        var eyear = exist.EndDate.Value.ToString("yy");
                        exist.Year = syear + "-" + eyear;
                        db.SaveChanges();

                    }
                    else
                    {

                        var financialyearmaster = new FinancualYear_MSTR();


                        int Createdby = 1;

                        financialyearmaster.Status = "Active";

                        financialyearmaster.StartDate = DateTime.ParseExact(financialyearmastermodelview.StartDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        financialyearmaster.EndDate = DateTime.ParseExact(financialyearmastermodelview.EndDate, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                        financialyearmaster.AreaId = areaId;
                        financialyearmaster.CreatedBy = Createdby;
                        financialyearmaster.CreatedOn = DateTime.Today;


                        var syear = financialyearmaster.StartDate.Value.ToString("yy");
                        var eyear = financialyearmaster.EndDate.Value.ToString("yy");


                        financialyearmaster.Year = syear + "-" + eyear;
                        var check = db.FinancualYear_MSTR.Any(f => f.Year == financialyearmaster.Year && f.AreaId == areaId);
                        if (check)
                        {
                            ViewBag.Message = "Duplicat entry not allowed";
                            return View(financialyearmastermodelview);
                        }

                        if (financialyearmaster.StartDate > financialyearmaster.EndDate)
                        {
                            ViewBag.Message = "Invalid date selection";
                            return View(financialyearmastermodelview);
                        }
                        if (!(DateTime.Today >= financialyearmaster.StartDate && DateTime.Now <= financialyearmaster.EndDate))
                        {
                            ViewBag.Message = "Sorry you can create this Financial Year Now.";
                            return View(financialyearmastermodelview);
                        }

                        db.FinancualYear_MSTR.Add(financialyearmaster);
                        db.SaveChanges();

                        // int fyearid = rep.Insertfinancial(financialyearmaster);
                        var countfyear = db.FinancualYear_MSTR.Where(f => f.AreaId == areaId).OrderByDescending(f => f.Id).Select(f => f.Id).FirstOrDefault();
                        // if(countfyear==1)
                        Session["fid"] = financialyearmaster.Id;
                        // Session["Role"] = "Admin";
                    }
                    return RedirectToAction("CreateFinancial","FinancialYear");
                }

                catch
                {


                    return RedirectToAction("CreateFinancial", "FinancialYear", new { Err="Financial Year Creation Failed"});
                }

            }


        }

    }
}
