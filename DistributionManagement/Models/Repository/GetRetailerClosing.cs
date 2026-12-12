using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DistributionManagement.Models.Repository
{
    public class GetRetailerClosing
    {
        public decimal? GetRetailerClosingDetails(long? retailerId, long? areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";

            // var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var DateFrom = db.FinancualYear_MSTR.Where(r=>r.AreaId==areaId).FirstOrDefault().StartDate;
                var DateTo = DateTime.Now.AddDays(10);
              //  var openingBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == retailerId && r.AreaId == areaId).Select(s => s.OpeningBalance).FirstOrDefault() ?? 0;
                var milkDemand = db.MilkDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo).Sum(s => s.Deposite);
                var productDemand = db.ProductDemands.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo);



                var details = db.MilkDemandDetails.Include("MilkDemand").Where(row => row.MilkDemand.RetailerId == retailerId
                                         && (row.MilkDemand.DateTime >= DateFrom)
                                         && (row.MilkDemand.DateTime <= DateTo)
                                         ).Select(q =>
                              new RetailerLedgerList
                              {
                                  MilkAmount = (q.MorningDemand + q.EveningDemand) * q.Rate
                              }).ToList();

                var getProPurAmo = db.ProductDemands.Include("ProductDemandDetails").Where(row =>
                                     row.AreaId == areaId

                                  && row.RetailerId == retailerId
                                 && (row.DateTime >= DateFrom)
                                  && (row.DateTime <= DateTo)

                                  )
                   .Select(q =>
                       new RetailerLedgerList
                       {
                           DateTime = q.DateTime,
                           Date = q.Date,
                           ProductAmount = q.ProductDemandDetails.Sum(s => s.Amount) + q.ProductDemandDetails.Sum(s => s.Vat),
                           // DepositeAmount = q.Deposite
                       }).ToList();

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

                var depoAmo = db.PartyPayment_Penalty.Where(row => row.AreaId == areaId && row.PartyId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo).Sum(s => s.Deposite) ?? 0;

                var penalAmo = db.RetailerDiscounts.Where(row => row.AreaId == areaId && row.RetailerId == retailerId && row.DateTime >= DateFrom && row.DateTime <= DateTo).Sum(s => s.DiscountAmount) ?? 0;

                var OpeningBalanceFinal =  totDepo - (getMilkPurAmo + prodAmo + (penalAmo));

                return OpeningBalanceFinal;
            }

        }
    }
}