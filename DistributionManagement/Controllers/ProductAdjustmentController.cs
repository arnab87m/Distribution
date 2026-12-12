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
    public class ProductAdjustmentController : Controller
    {
        //
        // GET: /ProductAdjustment/

        public ActionResult ProductTripAdjustment(string Msg, string Err)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                if (Msg != null)
                {
                    ViewBag.Message = Msg;
                }
                else
                {
                    ViewBag.Error = Err;
                }
                int areaId = Convert.ToInt32(Session["areaid"]);
                List<SalesProductList> List = new List<SalesProductList>();
                var Product = db.Product_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).ToList();
                foreach (var item in Product)
                {
                    List.Add(new SalesProductList
                    {
                        Value = item.Id,
                        Text = item.BasicProduct_MSTR.ProductName + "-" + item.PackSize + " " + item.PackUnit_MSTR.Description

                    });
                }

                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Zone
                }).ToList();


                ViewBag.zone = Zone;
                ViewBag.product = List;
                return View();
            }
        }


        public ActionResult TripAdjustProduct(string date, int zoneId, int tripId, int productId)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                TripAdjustmentModelView model = new TripAdjustmentModelView();
                List<ProductTripAdjustment> List = new List<ProductTripAdjustment>();
                int areaId = Convert.ToInt32(Session["areaid"]);
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var Date = DateTime.ParseExact(date, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                var salesDetails = db.ProductDemandDetails.Include("ProductDemand").Where(r => r.ProductId == productId && r.TripId == tripId && r.ProductDemand.Retailer_MSTR.ZoneCode == zoneId &&
                                                   r.ProductDemand.AreaId == areaId &&
                                                   r.ProductDemand.FyId == fYear &&
                                                   r.ProductDemand.DateTime == Date).Select(s => new ProductTripAdjustment
                                                   {
                                                       RetailerCode = s.ProductDemand.Retailer_MSTR.RetailerCode,
                                                       ZoneName = s.ProductDemand.Retailer_MSTR.Zone_MSTR.Zone,
                                                       Place = s.ProductDemand.Retailer_MSTR.Address,
                                                       TotalDemand = s.Demand,
                                                       TotalSupply = s.Demand,
                                                       DemandId = s.ProductDemandId
                                                   }).ToList();

                model.adjustProduct = salesDetails;
                model.ProductId = productId;
                model.TimeDate = Date;
                model.ZoneId = zoneId;
                model.TripId = tripId;
                return View(model);

            }
        }


        [HttpPost]
        public ActionResult AdjustTripForProduct(TripAdjustmentModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var userId = Convert.ToInt32(Session["userid"]);
                List<SalesProductList> List = new List<SalesProductList>();
                var DemandDetails = db.ProductDemandDetails.Where(r => r.ProductDemand.DateTime == model.TimeDate && r.ProductId == model.ProductId && r.ProductDemand.Retailer_MSTR.ZoneCode == model.ZoneId && r.TripId == model.TripId).ToList();
                var today = DateTime.Today;
                if ((DateTime.Today - model.TimeDate).Days > 2)
                {
                    return RedirectToAction("ProductTripAdjustment", new { Err = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }
                if ((model.TimeDate - DateTime.Today).Days > 2)
                {
                    return RedirectToAction("ProductTripAdjustment", new { Err = "You Are Not Able To Entry Demand on" + " " + model.Date });
                }
                else
                {
                    foreach (var item in model.adjustProduct)
                    {
                        var demand = db.ProductDemands.Where(r => r.Id == item.DemandId).FirstOrDefault();
                        var proDem = DemandDetails.Where(r => r.ProductDemandId == item.DemandId).FirstOrDefault();

                        if (item.TotalDemand != item.TotalSupply)
                        {
                            demand.ClosingBalance = (demand.ClosingBalance - proDem.Amount) + (item.TotalSupply * proDem.Rate);
                            demand.TotalDemand = (demand.TotalDemand - proDem.Amount) + (item.TotalSupply * proDem.Rate);
                            demand.Vat = (demand.Vat - proDem.Vat) + (((proDem.VatPercentage * proDem.Rate) / 100) * item.TotalSupply);
                            proDem.Demand = item.TotalSupply;
                            proDem.Amount = item.TotalSupply * proDem.Rate;
                            proDem.Vat = ((proDem.VatPercentage * proDem.Rate) / 100) * item.TotalSupply;
                            demand.ModifiedBy = userId;
                            demand.ModifiedOn = DateTime.Now;
                            db.SaveChanges();
                        }
                    }
                }


                var Product = db.Product_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).ToList();
                foreach (var item in Product)
                {
                    List.Add(new SalesProductList
                    {
                        Value = item.Id,
                        Text = item.BasicProduct_MSTR.ProductName + "-" + item.PackSize + " " + item.PackUnit_MSTR.Description

                    });
                }

                var Zone = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.ZoneCode + "-" + s.Zone
                }).ToList();


                ViewBag.zone = Zone;
                ViewBag.product = List;

                return View("ProductTripAdjustment");
            }
        }

    }
}
