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
    [SessionExpire]
    public class TripAdjustmentMilkController : Controller
    {
        //
        // GET: /TripAdjustmentMilk/

        public ActionResult MilkTripAdjustment(string Msg, string Err, string date)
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
         
            List<SelectListItem> li = new List<SelectListItem>();
            li.Add(new SelectListItem { Text = "Morning", Value = "1" });
            li.Add(new SelectListItem { Text = "Evening", Value = "2" });
            ViewBag.shift = li;
            ViewBag.date = date;
            return View();
        }

        public ActionResult CreateMilkTripAdjustment(int RetailerId,string date, int shift)
        {
            
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            TripAdjustmentModelView model = new TripAdjustmentModelView();
            List<MilkTripAdjustment> milkDemandList = new List<MilkTripAdjustment>();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                
                if (RetailerId == 10000000)
                {
                    if (shift == 1)
                    {
                        model.Date = date;
                        model.ShiftId = shift;
                        var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date)
                            //.GroupBy(q => new { q})
                            .Select(s => new MilkTripAdjustment
                            {
                                RetailerId = s.MilkDemand.RetailerId,
                                RetailerCode = s.MilkDemand.Retailer_MSTR.RetailerCode,
                                ZoneId = s.MilkDemand.Retailer_MSTR.ZoneCode,
                                TripId = s.MilkDemand.Trip,
                                TripCode = s.Trip_MSTR.TripId,
                                TripName = s.Trip_MSTR.TripDescription,
                                MilkType = s.MilkType_MSTR.MilkType,
                                MilkTypeId = s.MilkTypeId,
                                TotalDemand = s.MorningDemand,
                                MorningDemand = s.MorningDemand,
                                zoneName = s.MilkDemand.Retailer_MSTR.Zone_MSTR.Area,

                            }).OrderBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ThenBy(r => r.TripId).ToList();

                        //.OrderBy(r => r.TripCode).ThenBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ToList();

                        var final = demandDetails.GroupBy(g => new { g.MilkTypeId, g.RetailerId }).Select(s => new FinalMilkList
                        {

                            RetailerId = s.Select(q => q.RetailerId).FirstOrDefault(),
                            MilkTypeId = s.Select(q => q.MilkTypeId).FirstOrDefault(),
                        }).ToList();

                        if (demandDetails == null)
                            return null;

                        model.TripMilkAdjustment = demandDetails;
                        model.finalMilkList = final;
                        return PartialView(model);
                    }
                    else
                    {
                        model.Date = date;
                        model.ShiftId = shift;
                        var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date)
                            //.GroupBy(q => new { q})
                            .Select(s => new MilkTripAdjustment
                            {
                                RetailerId = s.MilkDemand.RetailerId,
                                RetailerCode = s.MilkDemand.Retailer_MSTR.RetailerCode,
                                ZoneId = s.MilkDemand.Retailer_MSTR.ZoneCode,
                                TripId = s.MilkDemand.Trip,
                                TripCode = s.Trip_MSTR.TripId,
                                TripName = s.Trip_MSTR.TripDescription,
                                MilkType = s.MilkType_MSTR.MilkType,
                                MilkTypeId = s.MilkTypeId,
                                TotalDemand = s.EveningDemand,
                                MorningDemand = s.EveningDemand,
                                zoneName = s.MilkDemand.Retailer_MSTR.Zone_MSTR.Area,

                            }).OrderBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ThenBy(r => r.TripId).ToList();
                        // .OrderBy(r => r.TripCode).ThenBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ToList();

                        var final = demandDetails.GroupBy(g => new { g.MilkTypeId, g.RetailerId }).Select(s => new FinalMilkList
                        {

                            RetailerId = s.Select(q => q.RetailerId).FirstOrDefault(),
                            MilkTypeId = s.Select(q => q.MilkTypeId).FirstOrDefault(),
                        }).ToList();

                        if (demandDetails == null)
                            return null;

                        model.TripMilkAdjustment = demandDetails;
                        model.finalMilkList = final;
                        return PartialView(model);

                    }
                }

                else {

                    if (shift == 1)
                    {
                        model.Date = date;
                        model.ShiftId = shift;
                        var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            .Where(r => r.MilkDemand.AreaId == areaId && r.MorningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.RetailerId==RetailerId)
                            //.GroupBy(q => new { q})
                            .Select(s => new MilkTripAdjustment
                            {
                                RetailerId = s.MilkDemand.RetailerId,
                                RetailerCode = s.MilkDemand.Retailer_MSTR.RetailerCode,
                                ZoneId = s.MilkDemand.Retailer_MSTR.ZoneCode,
                                TripId = s.MilkDemand.Trip,
                                TripCode = s.Trip_MSTR.TripId,
                                TripName = s.Trip_MSTR.TripDescription,
                                MilkType = s.MilkType_MSTR.MilkType,
                                MilkTypeId = s.MilkTypeId,
                                TotalDemand = s.MorningDemand,
                                MorningDemand = s.MorningDemand,
                                zoneName = s.MilkDemand.Retailer_MSTR.Zone_MSTR.Area,

                            }).OrderBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ThenBy(r => r.TripId).ToList();

                        //.OrderBy(r => r.TripCode).ThenBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ToList();

                        var final = demandDetails.GroupBy(g => new { g.MilkTypeId, g.RetailerId }).Select(s => new FinalMilkList
                        {

                            RetailerId = s.Select(q => q.RetailerId).FirstOrDefault(),
                            MilkTypeId = s.Select(q => q.MilkTypeId).FirstOrDefault(),
                        }).ToList();

                        if (demandDetails == null)
                            return null;

                        model.TripMilkAdjustment = demandDetails;
                        model.finalMilkList = final;
                        return PartialView(model);
                    }
                    else
                    {
                        model.Date = date;
                        model.ShiftId = shift;
                        var demandDetails = db.MilkDemandDetails.Include("MilkDemand").Include("MilkDemand.Retailer_Mstr")
                            .Where(r => r.MilkDemand.AreaId == areaId && r.EveningDemand != 0 && r.MilkDemand.DateTime == Date && r.MilkDemand.RetailerId == RetailerId)
                            //.GroupBy(q => new { q})
                            .Select(s => new MilkTripAdjustment
                            {
                                RetailerId = s.MilkDemand.RetailerId,
                                RetailerCode = s.MilkDemand.Retailer_MSTR.RetailerCode,
                                ZoneId = s.MilkDemand.Retailer_MSTR.ZoneCode,
                                TripId = s.MilkDemand.Trip,
                                TripCode = s.Trip_MSTR.TripId,
                                TripName = s.Trip_MSTR.TripDescription,
                                MilkType = s.MilkType_MSTR.MilkType,
                                MilkTypeId = s.MilkTypeId,
                                TotalDemand = s.EveningDemand,
                                MorningDemand = s.EveningDemand,
                                zoneName = s.MilkDemand.Retailer_MSTR.Zone_MSTR.Area,

                            }).OrderBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ThenBy(r => r.TripId).ToList();
                        // .OrderBy(r => r.TripCode).ThenBy(r => r.ZoneId).ThenBy(r => r.RetailerId).ToList();

                        var final = demandDetails.GroupBy(g => new { g.MilkTypeId, g.RetailerId }).Select(s => new FinalMilkList
                        {

                            RetailerId = s.Select(q => q.RetailerId).FirstOrDefault(),
                            MilkTypeId = s.Select(q => q.MilkTypeId).FirstOrDefault(),
                        }).ToList();

                        if (demandDetails == null)
                            return null;

                        model.TripMilkAdjustment = demandDetails;
                        model.finalMilkList = final;
                        return PartialView(model);

                    }
                }
            }
        }

        [HttpPost]
        public ActionResult AdjustmentOfMilkTrip(FormCollection collection)
        {
          //  var scope = new System.Transactions.TransactionScope(
          //      // a new transaction will always be created
          //    TransactionScopeOption.RequiresNew,

          //      // we will allow volatile data to be read during transaction
          //    new TransactionOptions()
          //    {
          //        IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted,
          //        Timeout = TransactionManager.DefaultTimeout
          //    }
          //);
         //   var tran=new TransactionUtils();
            var scope = TransactionUtils.CreateTransactionScope();
            try
            {
                using (scope)
                {
                    // use the scope we just defined
                    using (sinhamarketingEntities db = new sinhamarketingEntities())
                    {


                        int userId = Convert.ToInt32(Session["userid"]);
                        long areaId = Convert.ToInt32(Session["areaid"]);
                        int fYear = Convert.ToInt32(Session["fid"]);
                        var bankId = db.Bank_MSTR.Where(r => r.AreaId == areaId && r.Name.ToLower() == "CASH").Select(s => s.Id).FirstOrDefault();
                        var culture = "es-AR";
                        string dateFormat = "dd/MM/yyyy";
                        var Date = DateTime.ParseExact(collection["Date"], dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        int shiftid = Convert.ToInt32(collection["ShiftId"]);
                        string[] ZoneName = collection["ZoneName"].Split(',');
                        string[] ZoneId = collection["ZoneId"].Split(',');
                        string[] RetailerCode = collection["RetailerCode"].Split(',');
                        string[] RetailerId = collection["RetailerId"].Split(',');
                        string[] MilkType = collection["MilkType"].Split(',');
                        string[] MilkTypeId = collection["MilkTypeId"].Split(',');
                        string[] TotalDemand = collection["TotalDemand"].Split(',');
                        string[] Trip1 = collection["Trip1"].Split(',');
                        string[] Trip2 = collection["Trip2"].Split(',');
                        string[] Trip3 = collection["Trip3"].Split(',');
                        string[] Trip4 = collection["Trip4"].Split(',');
                        string[] Trip5 = collection["Trip5"].Split(',');
                        string[] Trip6 = collection["Trip6"].Split(',');
                        string[] Trip7 = collection["Trip7"].Split(',');
                        string[] Trip8 = collection["Trip8"].Split(',');
                        string[] Trip9 = collection["Trip9"].Split(',');
                        string[] Trip10 = collection["Trip10"].Split(',');

                        // NEW CODE INTEGRATION FOR TRIP 15 -----------------------------------
                        string[] Trip11 = collection["Trip11"].Split(',');
                        string[] Trip12 = collection["Trip12"].Split(',');
                        string[] Trip13 = collection["Trip13"].Split(',');
                        string[] Trip14 = collection["Trip14"].Split(',');
                        string[] Trip15 = collection["Trip15"].Split(',');


                        //string[] Type = collection["txtType"].Split(',');
                        var triplist = db.Trip_MSTR.Where(d => d.AreaId == areaId).OrderBy(r => r.TripId).ToList();
                        List<MilkTripAdjustment> modelList = new List<Models.MilkTripAdjustment>();
                        int i = 0;

                        foreach (var prod in ZoneName)
                        {
                            MilkTripAdjustment Imodel = new MilkTripAdjustment();
                            Imodel.ZoneId = Convert.ToInt32(ZoneId[i]);
                            Imodel.RetailerId = Convert.ToInt32(RetailerId[i]);
                            Imodel.MilkTypeId = Convert.ToInt32(MilkTypeId[i]);
                            if (Trip1[i] != "")
                                Imodel.Trip1 = Convert.ToDecimal(Trip1[i]);
                            else
                                Imodel.Trip1 = 0;
                            if (Trip2[i] != "")
                                Imodel.Trip2 = Convert.ToDecimal(Trip2[i]);
                            else
                                Imodel.Trip2 = 0;
                            if (Trip3[i] != "")
                                Imodel.Trip3 = Convert.ToDecimal(Trip3[i]);
                            else
                                Imodel.Trip3 = 0;
                            if (Trip4[i] != "")
                                Imodel.Trip4 = Convert.ToDecimal(Trip4[i]);
                            else
                                Imodel.Trip4 = 0;
                            if (Trip5[i] != "")
                                Imodel.Trip5 = Convert.ToDecimal(Trip5[i]);
                            else
                                Imodel.Trip5 = 0;
                            if (Trip6[i] != "")
                                Imodel.Trip6 = Convert.ToDecimal(Trip6[i]);
                            else
                                Imodel.Trip6 = 0;
                            if (Trip7[i] != "")
                                Imodel.Trip7 = Convert.ToDecimal(Trip7[i]);
                            else
                                Imodel.Trip7 = 0;
                            if (Trip8[i] != "")
                                Imodel.Trip8 = Convert.ToDecimal(Trip8[i]);
                            else
                                Imodel.Trip8 = 0;
                            if (Trip9[i] != "")
                                Imodel.Trip9 = Convert.ToDecimal(Trip9[i]);
                            else
                                Imodel.Trip9 = 0;
                            if (Trip10[i] != "")
                                Imodel.Trip10 = Convert.ToDecimal(Trip10[i]);
                            else
                                Imodel.Trip10 = 0;

                            //new integration on 15 

                            if (Trip11[i] != "")
                                Imodel.Trip11 = Convert.ToDecimal(Trip11[i]);
                            else
                                Imodel.Trip11 = 0;

                            if (Trip12[i] != "")
                                Imodel.Trip12 = Convert.ToDecimal(Trip12[i]);
                            else
                                Imodel.Trip12 = 0;

                            if (Trip13[i] != "")
                                Imodel.Trip13 = Convert.ToDecimal(Trip13[i]);
                            else
                                Imodel.Trip13 = 0;

                            if (Trip14[i] != "")
                                Imodel.Trip14 = Convert.ToDecimal(Trip14[i]);
                            else
                                Imodel.Trip14 = 0;

                            if (Trip15[i] != "")
                                Imodel.Trip15 = Convert.ToDecimal(Trip15[i]);
                            else
                                Imodel.Trip15 = 0;


                            modelList.Add(Imodel);
                            i++;
                        }

                        //var milkDemandDetailsList = db.MilkDemandDetails.Where(m => m.MilkDemand.DateTime == Date).ToList();
                        //var milkDemandList = db.MilkDemands.Where(m => m.DateTime == Date).ToList();
                        var mpList = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId).ToList();

                        foreach (var trip1 in triplist)
                        {
                            long acctualTrip = 0;
                            string acctualTripCode = "";
                            List<MilkTripAdjustment> modelList1 = new List<Models.MilkTripAdjustment>();

                            if (trip1.TripId == "1")
                            {
                                //  modelList1 = modelList.Where(r => r.Trip1 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "2")
                            {
                                // modelList1 = modelList.Where(r => r.Trip2 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "3")
                            {
                                // modelList1 = modelList.Where(r => r.Trip3 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "4")
                            {
                                //modelList1 = modelList.Where(r => r.Trip4 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "5")
                            {
                                //  modelList1 = modelList.Where(r => r.Trip5 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "6")
                            {
                                // modelList1 = modelList.Where(r => r.Trip6 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "7")
                            {
                                // modelList1 = modelList.Where(r => r.Trip7 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "8")
                            {
                                // modelList1 = modelList.Where(r => r.Trip8 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "9")
                            {
                                // modelList1 = modelList.Where(r => r.Trip9 != 0).ToList();
                                modelList1 = modelList.ToList();
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }

                            if (trip1.TripId == "10")
                            {
                                // modelList1 = modelList.Where(r => r.Trip10 != 0).ToList();
                                modelList1 = modelList;
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }


                            if (trip1.TripId == "11")
                            {
                                // modelList1 = modelList.Where(r => r.Trip10 != 0).ToList();
                                modelList1 = modelList;
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }


                            if (trip1.TripId == "12")
                            {
                                // modelList1 = modelList.Where(r => r.Trip10 != 0).ToList();
                                modelList1 = modelList;
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }


                            if (trip1.TripId == "13")
                            {
                                // modelList1 = modelList.Where(r => r.Trip10 != 0).ToList();
                                modelList1 = modelList;
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }


                            if (trip1.TripId == "14")
                            {
                                // modelList1 = modelList.Where(r => r.Trip10 != 0).ToList();
                                modelList1 = modelList;
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }


                            if (trip1.TripId == "15")
                            {
                                // modelList1 = modelList.Where(r => r.Trip10 != 0).ToList();
                                modelList1 = modelList;
                                acctualTrip = trip1.Id;
                                acctualTripCode = trip1.TripId;
                            }


                            foreach (var modelview in modelList1)
                            {
                                modelview.MorningDemand = 0;
                                if (acctualTripCode == "1")
                                    modelview.MorningDemand = modelview.Trip1 ?? 0;
                                if (acctualTripCode == "2")
                                    modelview.MorningDemand = modelview.Trip2 ?? 0;
                                if (acctualTripCode == "3")
                                    modelview.MorningDemand = modelview.Trip3 ?? 0;
                                if (acctualTripCode == "4")
                                    modelview.MorningDemand = modelview.Trip4 ?? 0;
                                if (acctualTripCode == "5")
                                    modelview.MorningDemand = modelview.Trip5 ?? 0;
                                if (acctualTripCode == "6")
                                    modelview.MorningDemand = modelview.Trip6 ?? 0;
                                if (acctualTripCode == "7")
                                    modelview.MorningDemand = modelview.Trip7 ?? 0;
                                if (acctualTripCode == "8")
                                    modelview.MorningDemand = modelview.Trip8 ?? 0;
                                if (acctualTripCode == "9")
                                    modelview.MorningDemand = modelview.Trip9 ?? 0;
                                if (acctualTripCode == "10")
                                    modelview.MorningDemand = modelview.Trip10 ?? 0;

                                //New Integration on 15 trip

                                if (acctualTripCode == "11")
                                    modelview.MorningDemand = modelview.Trip11 ?? 0;

                                if (acctualTripCode == "12")
                                    modelview.MorningDemand = modelview.Trip12 ?? 0;

                                if (acctualTripCode == "13")
                                    modelview.MorningDemand = modelview.Trip13 ?? 0;

                                if (acctualTripCode == "14")
                                    modelview.MorningDemand = modelview.Trip14 ?? 0;

                                if (acctualTripCode == "15")
                                    modelview.MorningDemand = modelview.Trip15 ?? 0;


                                decimal? salePrice = 0;
                                var mp = mpList.Where(r => r.MilkCode == modelview.MilkTypeId && r.ZoneCode == modelview.ZoneId).FirstOrDefault();
                                if (mp != null)
                                    salePrice = mp.RetailerPrice;
                                // var ret = db.Retailer_MSTR.Where(r => r.AreaId == areaId && r.Id == modelview.RetailerId).FirstOrDefault();

                                var mainMilkDemand = db.MilkDemands.Where(m => m.Trip == acctualTrip && m.RetailerId == modelview.RetailerId && m.DateTime == Date).FirstOrDefault();
                                var milkDemandDetails = db.MilkDemandDetails.Where(m => m.TripId == acctualTrip && m.MilkTypeId == modelview.MilkTypeId && m.MilkDemand.RetailerId == modelview.RetailerId && m.MilkDemand.DateTime == Date).FirstOrDefault();
                                var getRetailer = db.Retailer_MSTR.Find(modelview.RetailerId);


                                if (shiftid == 1)
                                {
                                    if (mainMilkDemand != null)
                                    {
                                        //var milkDemandDetail = db.MilkDemandDetails.Where(m => m.TripId == acctualTrip && m.MilkTypeId == modelview.MilkTypeId && m.MilkDemand.RetailerId == modelview.RetailerId && m.MilkDemand.DateTime == Date).FirstOrDefault();
                                        // var milkDemand = db.MilkDemands.Find(milkDemandDetails.MilkDemand.Id);
                                        // var getRetailer = db.Retailer_MSTR.Find(milkDemand.RetailerId);
                                        if (milkDemandDetails != null)
                                        {

                                            if (modelview.MorningDemand != milkDemandDetails.MorningDemand)
                                            {
                                                var previousTotal = mainMilkDemand.TotalDemand;
                                          

                                                mainMilkDemand.TotalDemand = (mainMilkDemand.TotalDemand + modelview.MorningDemand * milkDemandDetails.Rate) - (milkDemandDetails.MorningDemand * milkDemandDetails.Rate);

                                                //   getRetailer.ClosingBalance = mainMilkDemand.OpeningBalance + mainMilkDemand.Deposite - mainMilkDemand.TotalDemand;
                                                getRetailer.ClosingBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand) + (milkDemandDetails.MorningDemand * milkDemandDetails.Rate);
                                                // mainMilkDemand.OpeningBalance = mainMilkDemand.OpeningBalance - (salePrice * modelview.MorningDemand) + (milkDemandDetails.MorningDemand * milkDemandDetails.Rate);
                                                mainMilkDemand.OpeningBalance = getRetailer.ClosingBalance + mainMilkDemand.TotalDemand - mainMilkDemand.Deposite;
                                                mainMilkDemand.ClosingBalance = getRetailer.ClosingBalance;

                                                milkDemandDetails.MorningDemand = modelview.MorningDemand;

                                                db.SaveChanges();
                                            }
                                        }

                                        else
                                        {
                                            MilkDemandDetail milkDemandDetailList = new MilkDemandDetail();
                                            milkDemandDetailList.MilkDemandId = mainMilkDemand.Id;
                                            milkDemandDetailList.MilkTypeId = modelview.MilkTypeId;
                                            milkDemandDetailList.MorningDemand = modelview.MorningDemand == null?0:modelview.MorningDemand ;
                                            milkDemandDetailList.EveningDemand = 0;
                                            milkDemandDetailList.Rate = salePrice;
                                            milkDemandDetailList.TripId = acctualTrip;
                                            db.MilkDemandDetails.Add(milkDemandDetailList);

                                            mainMilkDemand.TotalDemand = (mainMilkDemand.TotalDemand + salePrice * modelview.MorningDemand);

                                            getRetailer.ClosingBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand);
                                            //mainMilkDemand.OpeningBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand);
                                            mainMilkDemand.ClosingBalance = getRetailer.ClosingBalance;

                                            db.SaveChanges();
                                        }
                                    }

                                    else
                                    {
                                        if (modelview.MorningDemand != 0)
                                        {
                                            //var getRetailer = db.Retailer_MSTR.Find(modelview.RetailerId);
                                            getRetailer.ClosingBalance = getRetailer.ClosingBalance == null ? 0 : getRetailer.ClosingBalance;

                                            MilkDemand MainMilkDemandList = new MilkDemand();
                                            MainMilkDemandList.RetailerId = modelview.RetailerId;
                                            MainMilkDemandList.OpeningBalance = getRetailer.ClosingBalance;
                                            MainMilkDemandList.Trip = acctualTrip;
                                            MainMilkDemandList.Deposite = 0;
                                            MainMilkDemandList.TotalDemand = 0;
                                            MainMilkDemandList.CreatedBy = userId;
                                            MainMilkDemandList.CreatedOn = DateTime.Now;
                                            MainMilkDemandList.BankId = bankId;
                                            MainMilkDemandList.AreaId = areaId;
                                            MainMilkDemandList.FyId = fYear;
                                            MainMilkDemandList.Date = collection["Date"];
                                            MainMilkDemandList.DateTime = Date;

                                            db.MilkDemands.Add(MainMilkDemandList);
                                            db.SaveChanges();

                                            MilkDemandDetail milkDemandDetailList = new MilkDemandDetail();
                                            milkDemandDetailList.MilkDemandId = MainMilkDemandList.Id;
                                            milkDemandDetailList.MilkTypeId = modelview.MilkTypeId;
                                            milkDemandDetailList.MorningDemand = modelview.MorningDemand==null?0:modelview.MorningDemand;
                                            milkDemandDetailList.EveningDemand = 0;
                                            milkDemandDetailList.Rate = salePrice;
                                            milkDemandDetailList.TripId = acctualTrip;
                                            db.MilkDemandDetails.Add(milkDemandDetailList);

                                            MainMilkDemandList.TotalDemand = salePrice * modelview.MorningDemand;

                                            getRetailer.ClosingBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand);
                                            MainMilkDemandList.ClosingBalance = getRetailer.ClosingBalance;

                                            db.SaveChanges();

                                        }
                                    }
                                }

                                else
                                {

                                    if (mainMilkDemand != null)
                                    {
                                        //var milkDemandDetail = db.MilkDemandDetails.Where(m => m.TripId == acctualTrip && m.MilkTypeId == modelview.MilkTypeId && m.MilkDemand.RetailerId == modelview.RetailerId && m.MilkDemand.DateTime == Date).FirstOrDefault();
                                        // var milkDemand = db.MilkDemands.Find(milkDemandDetails.MilkDemand.Id);
                                        // var getRetailer = db.Retailer_MSTR.Find(milkDemand.RetailerId);
                                        if (milkDemandDetails != null)
                                        {

                                            if (modelview.MorningDemand != milkDemandDetails.EveningDemand)
                                            {
                                                var previousTotal = mainMilkDemand.TotalDemand;

                                                mainMilkDemand.TotalDemand = (mainMilkDemand.TotalDemand + modelview.MorningDemand * milkDemandDetails.Rate) - (milkDemandDetails.MorningDemand * milkDemandDetails.Rate);

                                                //   getRetailer.ClosingBalance = mainMilkDemand.OpeningBalance + mainMilkDemand.Deposite - mainMilkDemand.TotalDemand;
                                                getRetailer.ClosingBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand) + (milkDemandDetails.MorningDemand * milkDemandDetails.Rate);
                                                // mainMilkDemand.OpeningBalance = mainMilkDemand.OpeningBalance - (salePrice * modelview.MorningDemand) + (milkDemandDetails.MorningDemand * milkDemandDetails.Rate);
                                                mainMilkDemand.OpeningBalance = getRetailer.ClosingBalance + mainMilkDemand.TotalDemand - mainMilkDemand.Deposite;
                                                mainMilkDemand.ClosingBalance = getRetailer.ClosingBalance;

                                                milkDemandDetails.EveningDemand = modelview.MorningDemand;

                                                db.SaveChanges();
                                            }
                                        }

                                        else
                                        {
                                            MilkDemandDetail milkDemandDetailList = new MilkDemandDetail();
                                            milkDemandDetailList.MilkDemandId = mainMilkDemand.Id;
                                            milkDemandDetailList.MilkTypeId = modelview.MilkTypeId;
                                            milkDemandDetailList.MorningDemand = 0;
                                            milkDemandDetailList.EveningDemand = modelview.MorningDemand == null ? 0 : modelview.MorningDemand;
                                            milkDemandDetailList.Rate = salePrice;
                                            milkDemandDetailList.TripId = acctualTrip;
                                            db.MilkDemandDetails.Add(milkDemandDetailList);

                                            mainMilkDemand.TotalDemand = (mainMilkDemand.TotalDemand + salePrice * modelview.MorningDemand);

                                            getRetailer.ClosingBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand);
                                            //mainMilkDemand.OpeningBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand);
                                            mainMilkDemand.ClosingBalance = getRetailer.ClosingBalance;

                                            db.SaveChanges();
                                        }
                                    }

                                    else
                                    {
                                        if (modelview.MorningDemand != 0)
                                        {
                                            //var getRetailer = db.Retailer_MSTR.Find(modelview.RetailerId);
                                            getRetailer.ClosingBalance = getRetailer.ClosingBalance == null ? 0 : getRetailer.ClosingBalance;

                                            MilkDemand MainMilkDemandList = new MilkDemand();
                                            MainMilkDemandList.RetailerId = modelview.RetailerId;
                                            MainMilkDemandList.OpeningBalance = getRetailer.ClosingBalance;
                                            MainMilkDemandList.Trip = acctualTrip;
                                            MainMilkDemandList.Deposite = 0;
                                            MainMilkDemandList.TotalDemand = 0;
                                            MainMilkDemandList.CreatedBy = userId;
                                            MainMilkDemandList.CreatedOn = DateTime.Now;
                                            MainMilkDemandList.BankId = bankId;
                                            MainMilkDemandList.AreaId = areaId;
                                            MainMilkDemandList.FyId = fYear;
                                            MainMilkDemandList.Date = collection["Date"];
                                            MainMilkDemandList.DateTime = Date;

                                            db.MilkDemands.Add(MainMilkDemandList);
                                            db.SaveChanges();

                                            MilkDemandDetail milkDemandDetailList = new MilkDemandDetail();
                                            milkDemandDetailList.MilkDemandId = MainMilkDemandList.Id;
                                            milkDemandDetailList.MilkTypeId = modelview.MilkTypeId;
                                            milkDemandDetailList.MorningDemand = 0;
                                            milkDemandDetailList.EveningDemand = modelview.MorningDemand == null ? 0 : modelview.MorningDemand;
                                            milkDemandDetailList.Rate = salePrice;
                                            milkDemandDetailList.TripId = acctualTrip;
                                            db.MilkDemandDetails.Add(milkDemandDetailList);

                                            MainMilkDemandList.TotalDemand = salePrice * modelview.MorningDemand;

                                            getRetailer.ClosingBalance = getRetailer.ClosingBalance - (salePrice * modelview.MorningDemand);
                                            MainMilkDemandList.ClosingBalance = getRetailer.ClosingBalance;

                                            db.SaveChanges();

                                        }
                                    }
                                }
                            }
                        }


                    }
                    scope.Complete();
                    return RedirectToAction("MilkTripAdjustment", new {Msg="Trip adjustment successfully saved", date = collection["Date"] });
                }
            }
            catch (Exception ex)
            {
               
                // return RedirectToAction("MilkTripAdjustment");
                throw ex;
            }
        }
    }
}
