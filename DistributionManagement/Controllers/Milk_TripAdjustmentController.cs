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
    public class Milk_TripAdjustmentController : Controller
    {
          [SessionExpire]
        //
        // GET: /Milk_TripAdjustment/

        public ActionResult MilkTripList()
        {
            List<SelectListItem> li = new List<SelectListItem>();
            li.Add(new SelectListItem { Text = "Morning", Value = "1" });
            li.Add(new SelectListItem { Text = "Evening", Value = "2" });
            ViewBag.shift = li;
            return View();
        }

        public ActionResult getMilkDemand(int shiftId,string date)
        {
            List<SelectListItem> li = new List<SelectListItem>();
            li.Add(new SelectListItem { Text = "Morning", Value = "1" });
            li.Add(new SelectListItem { Text = "Evening", Value = "2" });
            ViewBag.shift = li;
            return View();
        }

    }
}
