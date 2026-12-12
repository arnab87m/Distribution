using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class NotificationController : Controller
    {
        public ActionResult SendNotification()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                ViewBag.retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).Select(s => new { Value = s.Id, Text = s.RetailerCode + "(" + s.RetailerName + ")" }).ToList();
                return View();
            }
        }

        [HttpPost]
        public ActionResult SendNotification(SendNotification model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                ViewBag.retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).Select(s => new { Value = s.Id, Text = s.RetailerCode + "(" + s.RetailerName + ")" }).ToList();
                General tc = new General();
                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).ToList();

                System.Text.Encoding utf_8 = System.Text.Encoding.UTF8;
                // This is our Unicode string:
                string s_unicode = model.Message;

                // Convert a string to utf-8 bytes.
                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(s_unicode);

                // Convert utf-8 bytes to a string.
                string s_unicode2 = System.Text.Encoding.UTF8.GetString(utf8Bytes);

                string uni = s_unicode2;

               

                if (model.RetailerId == null)
                {
                    foreach (var item in retailer)
                    {

                        string msgBody = uni + " From Sinha Marketing";
                        var mobile = Convert.ToString(item.MobileNo == null ? 0 : item.MobileNo); ;
                        //tc.sendSMS(mobile, msgBody);
                    }
                }

                else
                {
                    var ret = retailer.Where(r => r.Id == model.RetailerId).FirstOrDefault();

                    string msgBody = uni + " From Sinha Marketing";
                    var mobile = Convert.ToString(ret.MobileNo == null ? 0 : ret.MobileNo); ;
                   // tc.sendSMS(mobile, msgBody);
                }



                return View();
            }
        }

    }
}
