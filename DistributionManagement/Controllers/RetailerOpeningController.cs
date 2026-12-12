using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class RetailerOpeningController : Controller
    {

        public ActionResult CalculateOpening()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                FYear_OpeningBalance opBal = new FYear_OpeningBalance();
                 int areaId = Convert.ToInt32(Session["areaid"]);

                 //db.FYear_OpeningBalance.RemoveRange(db.FYear_OpeningBalance.Where(c => c.AreaId == areaId));

                 //db.FYear_OpeningBalance.Where(x => x.AreaId == areaId).ToList().ForEach(db.FYear_OpeningBalance.DeleteObject);
                 //db.SaveChanges();
                 var data = db.FYear_OpeningBalance.Where(r => r.AreaId == areaId).ToList();
                 if (data.Count() > 0)
                 {
                     db.FYear_OpeningBalance.Where(p => p.AreaId == areaId).ToList().ForEach(p => db.FYear_OpeningBalance.Remove(p));
                     db.SaveChanges();
                 }

                 var finyr = db.FinancualYear_MSTR.Where(r => r.AreaId == areaId).FirstOrDefault();
                 var totRetailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).ToList();
              
                var DateFrom = finyr.StartDate.Value;

                foreach(var item in totRetailer)
                {
                    opBal.RetailerId = item.Id;
                    opBal.OpeningDate = finyr.StartDate;
                    opBal.OpeningBalance = GetRetailerClosingDetails(item.Id, areaId,DateFrom);
                    opBal.CreatedOn = DateTime.Now;
                    opBal.AreaId = areaId;
                    opBal.Fyear = finyr.Year;
                    db.FYear_OpeningBalance.Add(opBal);
                    db.SaveChanges();
                }

                data = db.FYear_OpeningBalance.Include("Retailer_MSTR").Where(r => r.AreaId == areaId).ToList();
                return View(data);
            }
        }

        private decimal? GetRetailerClosingDetails(long? retailerId, long? areaId, DateTime? DateFrom)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
           // var DateFrom = DateTime.Now.AddDays(10);
            // var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite);
                var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom));

                //var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Select(s => new
                //{
                //    prodAmoOnly = s.TotalDemand ?? 0,
                //    prodAmoVat = s.Vat ?? 0,
                //    proDepo = s.Deposite ?? 0
                //});

                var details = db.MilkDemandDetails.Where(row =>
                                            row.MilkDemand.AreaId == areaId
                                                //&& row.MilkDemand.FyId == fYear
                                         && row.MilkDemand.RetailerId == retailerId
                                         && (row.MilkDemand.DateTime < DateFrom)
                                         ).Select(q =>
                              new RetailerLedgerList
                              {
                                  MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                              });

                var getProPurAmo = db.ProductDemands.Where(row =>
                                     row.AreaId == areaId

                                  && row.RetailerId == retailerId
                                  && (row.DateTime < DateFrom)

                                  )
                   .Select(q =>
                       new RetailerLedgerList
                       {
                           DateTime = q.DateTime,
                           Date = q.Date,
                           ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
                           // DepositeAmount = q.Deposite
                       });

                var getMilkPurAmo = details.Sum(s => s.MilkAmount) ?? 0;

                //  var prodAmoOnly = productDemand.Sum(s => s.Amount) ?? 0;
                var prodAmoOnly = productDemand.Sum(s => s.TotalDemand) ?? 0;
                // var prodAmoOnly = productDemand.FirstOrDefault().prodAmoOnly == null ? 0 : productDemand.Sum(s => s.prodAmoOnly);

                var prodAmoVat = productDemand.Sum(s => s.Vat) ?? 0;
                // var prodAmoVat = productDemand == null ? 0 : productDemand.Sum(s => s.prodAmoVat);

                //  var prodAmo = prodAmoOnly + prodAmoVat;
                var prodAmo = getProPurAmo.Sum(s => s.ProductAmount) ?? 0;

                // var milkDepo = milkDemand.Sum(s => s.Deposite) ?? 0;
                var milkDepo = milkDemand == null ? 0 : milkDemand;
                // var proDepo = productDemand.Sum(s => s.ProductDemand.Deposite) ?? 0;
                var proDepo = productDemand.Sum(s => s.Deposite) ?? 0;
                //var proDepo = productDemand == null ? 0 : productDemand.Sum(s => s.proDepo);

                var totDepo = milkDepo + proDepo;

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && (row.DateTime < DateFrom)).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal = (openingBal + totDepo) - (getMilkPurAmo + prodAmo + (penalAmo));

                return OpeningBalanceFinal;
            }

        }

    }
}
