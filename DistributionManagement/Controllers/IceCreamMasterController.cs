using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class IceCreamMasterController : Controller
    {

        #region ICE CREAM TYPE
        public ActionResult IceCreamTypeList(string Msg, string Err)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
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
                var iceType = db.IceCreamType_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(iceType);
            }
        }

        public ActionResult CreateIceCreamType()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateIceCreamType(IceCreamType_MSTR model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.AreaId = areaId;
                    db.IceCreamType_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("IceCreamTypeList", new { Msg = "Ice Cream Type Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("IceCreamTypeList", new { Err = "Ice Cream Type Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditIceCreamType(int id)
        {

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.IceCreamType_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditIceCreamType(IceCreamType_MSTR model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {

                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("IceCreamTypeList", new { Msg = "Ice Cream Type Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("IceCreamTypeList", new { Err = "Ice Cream Type Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteIceCreamType(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.IceCreamType_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.IceCreamType_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("IceCreamTypeList", new { Msg = "Ice Cream Type Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("IceCreamTypeList", new { Err = "Ice Cream Type Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }

        #endregion


        #region  ICE CREAM PRODUCT

        public ActionResult IceCreamList(string Msg, string Err)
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
                List<IceCreamProductModelView> model = new List<IceCreamProductModelView>();
                var productList = db.IceCreamProducts.Where(r => r.AreaId == areaId).ToList();
                var productOpeningDetails = db.IceCreamOpeningStocks.Where(r => r.AreaId == areaId).ToList();


                foreach (var item in productList)
                {
                    model.Add(new IceCreamProductModelView
                    {
                        IceTypeCode = item.IceCreamType_MSTR.Code,
                        IceType = item.IceCreamType_MSTR.Icecream_Type,
                        DsrPosition = item.DsrPosition == null ? 100000 : item.DsrPosition,
                        PackSize = item.PackSize,
                        PackUnitCode = item.PackUnit_MSTR.Code == null ? " " : item.PackUnit_MSTR.Code,
                        PurchasePriceB = item.PurchasePriceB,
                        RetailerPriceN = item.RetailerPriceN,
                        RetailerPriceB = item.RetailerPriceB,
                        PurchasePriceN = item.PurchasePriceN,
                        OpeningStock = productOpeningDetails.Where(r => r.IceCreamId == item.Id).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productOpeningDetails.Where(r => r.IceCreamId == item.Id).Select(s => s.OpeningStock).FirstOrDefault(),
                        Vat = item.Vat,
                        Id = item.Id
                    });

                }
                return View(model.OrderBy(o => o.DsrPosition));
            }

        }

        public ActionResult CreateIceCreamProduct()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var iceCreamType = db.IceCreamType_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.icecreamtype = iceCreamType;

                var Unit = db.Unit_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.unit = Unit;

                var packUnit = db.PackUnit_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.PackUnit = packUnit;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateIceCreamProduct(IceCreamProductModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    IceCreamProduct iceCreamProduct = new IceCreamProduct();
                    iceCreamProduct.AreaId = areaId;
                    iceCreamProduct.CreatedBy = userId;
                    iceCreamProduct.CreatedOn = DateTime.Now;
                    iceCreamProduct.DecimalPlace = model.DecimalPlace;
                    iceCreamProduct.DsrPosition = model.DsrPosition;
                    iceCreamProduct.IsActive = true;
                    iceCreamProduct.OpeningStock = model.OpeningStock;
                    iceCreamProduct.PackSize = model.PackSize;
                    iceCreamProduct.PackSizeUnitId = model.PackSizeUnitId;
                    iceCreamProduct.IceType_Id = model.IceType_Id;
                    iceCreamProduct.PurchasePriceB = model.PurchasePriceB;
                    iceCreamProduct.PurchasePriceN = model.PurchasePriceN;
                    iceCreamProduct.RetailerPriceB = model.RetailerPriceB;
                    iceCreamProduct.RetailerPriceN = model.RetailerPriceN;
                    iceCreamProduct.UnitId = model.UnitId;
                    iceCreamProduct.Vat = model.Vat;
                    iceCreamProduct.Hsn_Code = model.Hsn_Code;
                    db.IceCreamProducts.Add(iceCreamProduct);
                    db.SaveChanges();

                    IceCreamOpeningStock iceCreamOpeningStock = new IceCreamOpeningStock();
                    iceCreamOpeningStock.IceCreamId = iceCreamProduct.Id;
                    iceCreamOpeningStock.AreaId = areaId;
                    iceCreamOpeningStock.CreatedBy = userId;
                    iceCreamOpeningStock.CreatedOn = DateTime.Now;
                    iceCreamOpeningStock.FYearId = fYear;
                    iceCreamOpeningStock.OpeningStock = iceCreamProduct.OpeningStock;
                    db.IceCreamOpeningStocks.Add(iceCreamOpeningStock);
                    db.SaveChanges();
                    return RedirectToAction("IceCreamList", new { Msg = "Ice Cream Product Create Successfully" });
                }
                catch
                {

                    return RedirectToAction("IceCreamList", new { Err = "Ice Cream Product Creation Failed" });
                }

            }
        }

        public ActionResult EditIceCreamProduct(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var iceCreamType = db.IceCreamType_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.icecreamtype = iceCreamType;

                var Unit = db.Unit_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.unit = Unit;

                var packUnit = db.PackUnit_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.PackUnit = packUnit;

                var icecreamProduct = db.IceCreamProducts.Include("IceCreamType_MSTR").Where(r => r.Id == id).FirstOrDefault();
                icecreamProduct.OpeningStock = db.IceCreamOpeningStocks.Where(r => r.IceCreamId == icecreamProduct.Id).Select(s => s.OpeningStock).FirstOrDefault();
                ViewBag.basicProductName = icecreamProduct.IceCreamType_MSTR.Icecream_Type; //db.BasicProduct_MSTR.Where(r => r.Id == product.ProductId).Select(s => s.ProductName).FirstOrDefault();
                // ViewBag.MilkType = db.MilkType_MSTR.Where(r => r.Id == salesRate.MilkCode).Select(s => s.MilkType).FirstOrDefault();
                return View(icecreamProduct);
            }
        }

        [HttpPost]
        public ActionResult EditIceCreamProduct(IceCreamProduct model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.IsActive = true;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();

                    var opDetails = db.IceCreamOpeningStocks.Where(r => r.IceCreamId == model.Id).FirstOrDefault();
                    opDetails.OpeningStock = model.OpeningStock;
                    db.SaveChanges();
                    return RedirectToAction("IceCreamList", new { Msg = "Ice Cream Product Updated Successfully" });
                }
                catch
                {
                    return RedirectToAction("IceCreamList", new { Msg = "Ice Cream Product Updation Failed" });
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

        public ActionResult DeleteProduct(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var proOp = db.IceCreamOpeningStocks.Where(r => r.IceCreamId == Id).FirstOrDefault();
                    var product = db.IceCreamProducts.Where(r => r.Id == Id).FirstOrDefault();
                    db.IceCreamOpeningStocks.Remove(proOp);
                    db.IceCreamProducts.Remove(product);

                    db.SaveChanges();
                    return RedirectToAction("IceCreamList", new { Msg = "Ice Cream Product Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("IceCreamList", new { Err = "Ice Cream Product Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }


        public JsonResult getBasicProduct(int code)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var basic = db.IceCreamType_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => new { Name = s.Icecream_Type, Value = s.Id }).FirstOrDefault();

                return Json(basic, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

    }
}
