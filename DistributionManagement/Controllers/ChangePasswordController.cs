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
    public class ChangePasswordController : Controller
    {
        //
        // GET: /ChangePssword/

        public ActionResult ChangePasswordCreate(string Msg, string Err)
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
                var userId =Convert.ToUInt32(Session["userid"]);
                Users_MSTR model = new Users_MSTR();
                var usrDetails = db.Users_MSTR.Where(r => r.Id == userId).FirstOrDefault();

                return View(usrDetails);
            }
        }
        [HttpPost]
        public ActionResult ChangePasswordCreate(Users_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                int areaId = Convert.ToInt32(Session["areaid"]);
                //var checkcodeDuplicate = db.Users_MSTR.Any(c => c.AreaId == areaId && c.Name == model.Name && c.RoleId==model.RoleId && c.IsActive == true);
                //if (checkcodeDuplicate)
                //{
                //    return RedirectToAction("UserList", new { Err = "User In This Role Already Exist..." });
                //}
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifieOn = DateTime.Now;
                    model.ModifiedBy = 1;
                    model.AreaId = areaId;
                    model.IsActive = true;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("ChangePasswordCreate", new { Msg = "Password Change Successfully...." });
                }
                catch
                {
                    return RedirectToAction("ChangePasswordCreate", new { Err = "Password Change Failed...." });
                }
            }
        }

    }
}
