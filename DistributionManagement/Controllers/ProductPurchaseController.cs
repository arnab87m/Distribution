using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Globalization;
using System.Transactions;
using System.Data.Entity.Validation;

namespace DistributionManagement.Controllers
{
    [SessionExpire]
    public class ProductPurchaseController : Controller
    {
        //
        // GET: /ProductPurchase/

        public ActionResult ProductPurchaseListShow(string Msg, string Err, string date)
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
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Value = s.Id,
                    Text = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.Party = party;
                List<ProductPurchaseModelView> model = new List<ProductPurchaseModelView>();
                var productPurchase = db.ProductPurchases.Where(r => r.AreaId == areaId ).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).Take(100).ToList();
                foreach (var item in productPurchase)
                {
                    model.Add(new ProductPurchaseModelView
                    {
                        Id = item.Id,
                        PartyName = item.Party_MSTR.Name,
                        ChallanNo = item.ChallanNo,
                        TotalDemand = item.GrandTotal,
                        Date = item.Date
                    });
                }
                return View(model);
            }
        }
        public ActionResult ProductPurchaseList(int partyId, string dateFrom, string DateTo, string Msg, string Err)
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

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                List<ProductPurchaseModelView> model = new List<ProductPurchaseModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                if (partyId == 10000000)
                {
                    var productPurchase = db.ProductPurchases.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).ToList();
                    foreach (var item in productPurchase)
                    {
                        model.Add(new ProductPurchaseModelView
                        {
                            Id = item.Id,
                            PartyName = item.Party_MSTR.Name,
                            ChallanNo = item.ChallanNo,
                            TotalDemand = item.GrandTotal,
                            Date = item.Date
                        });
                    }
                }

                else
                {
                    var productPurchase = db.ProductPurchases.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo && r.PartyId == partyId).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).ToList();
                    foreach (var item in productPurchase)
                    {
                        model.Add(new ProductPurchaseModelView
                        {
                            Id = item.Id,
                            PartyName = item.Party_MSTR.Name,
                            ChallanNo = item.ChallanNo,
                            TotalDemand = item.GrandTotal,
                            Date = item.Date
                        });
                    }
                }
                return View(model);
            }
        }
        public ActionResult CreateProductPurchase(ProductPurchaseModelView model, string Msg, string Err)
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
                List<PurchaseProductList> productList = new List<PurchaseProductList>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                var lastTransaction = db.ProductPurchases.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                if (lastTransaction == null)
                { model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture)); }
                else { model.Date = lastTransaction.Date; }



                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive==true).OrderBy(o => o.DsrPosition).ToList();
                foreach (var item in productDatails)
                {
                    productList.Add(new PurchaseProductList
                    {
                        Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                        Rate = item.PurchasePriceB,
                        VatUnit = item.Vat,
                        ProductId = item.Id
                    });
                }
                model.purchaseProductListDetails = productList;
                return View(model);
            }

        }

        [HttpPost]
        public ActionResult CreateProductPurchase(ProductPurchaseModelView model)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            int areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var chk = db.ProductPurchases.Any(s => s.ChallanNo == model.ChallanNo);
                if (chk==true)
                {
                    return RedirectToAction("CreateProductPurchase", new { Msg = "Challan No. Already Exist" });

                }
                var roleId = Convert.ToInt32(Session["RoleId"]);
                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);
                if (demDate > tomorrow)
                {
                    return RedirectToAction("CreateProductPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateProductPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        ProductPurchase productPurchase = new ProductPurchase();
                        productPurchase.PartyId = model.PartyId;
                        productPurchase.AreaId = areaId;
                        productPurchase.FyId = fYear;
                        productPurchase.ChallanNo = model.ChallanNo;
                        productPurchase.CreatedBy = 1;
                        productPurchase.CreatedOn = DateTime.Now;
                        productPurchase.Date = model.Date;
                        productPurchase.OpeningBalance = party.OpeningBalance - model.GrandTotal;
                        productPurchase.GrandTotal = model.GrandTotal;
                        productPurchase.TortalVat = model.TotalVat;
                        productPurchase.TotalDemand = model.TotalDemand;
                        productPurchase.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        db.ProductPurchases.Add(productPurchase);
                        db.SaveChanges();


                        party.OpeningBalance = party.OpeningBalance - model.GrandTotal;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var productDetails = db.Product_MSTR.ToList();
                        foreach (var item in model.purchaseProductListDetails)
                        {
                            if (!(item.Demand == 0 || item.Demand == null))
                            {
                                ProductPurchaseDetail productPurchaseDetail = new ProductPurchaseDetail();
                                productPurchaseDetail.ProductPurchaseId = productPurchase.Id;
                                productPurchaseDetail.ProductId = item.ProductId;
                                productPurchaseDetail.Rate = item.Rate;
                                //productPurchaseDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                //productPurchaseDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productPurchaseDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productPurchaseDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                                productPurchaseDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productPurchaseDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                db.ProductPurchaseDetails.Add(productPurchaseDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                productPurchaseDetail.Product_MSTR.OpeningStock = opStock + item.Demand;
                            }
                        }
                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("CreateProductPurchase", new { Msg = "Product Purchase Order Saved Successfully...." });

                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("CreateProductPurchase", new { Msg = "Product Purchase Order Failed...." });
                    }
                }
            }
        }

        public ActionResult EditProductPurchase(int id, string Msg, string Err)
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
                var roleId = Convert.ToInt32(Session["RoleId"]);
                ProductPurchaseModelView model = new ProductPurchaseModelView();
                List<PurchaseProductList> purchaseProductList = new List<PurchaseProductList>();

                var purchase1 = db.ProductPurchases.Where(r => r.Id == id).FirstOrDefault();
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = purchase1.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateProductPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("ProductPurchaseList", new { partyId = 10000000, dateFrom = purchase1.Date, DateTo = purchase1.Date, Err = "This Transaction is not editable" });
                }


                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;


                var purchase = db.ProductPurchases.Where(r => r.Id == id).FirstOrDefault();
                model.Id = purchase.Id;
                model.ChallanNo = purchase.ChallanNo;
                model.Date = purchase.Date;
                model.PartyId = purchase.PartyId;
                model.TotalDemand = purchase.TotalDemand;
                model.TotalVat = purchase.TortalVat;
                model.GrandTotal = purchase.GrandTotal;
                model.PartyName = purchase.Party_MSTR.PartyCode + "-" + purchase.Party_MSTR.Name;

                var purchaseDetails = db.ProductPurchaseDetails.Where(r => r.ProductPurchaseId == purchase.Id).ToList();
                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId && r.IsActive==true).OrderBy(o => o.DsrPosition).ToList();
                foreach (var item in productDatails)
                {
                    var final = purchaseDetails.Where(r => r.ProductId == item.Id).FirstOrDefault();
                    if (final != null)
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            PurchaseProductId = final.ProductPurchaseId,
                            ProductId = final.ProductId,
                            Rate = final.Rate,
                           // Rate = item.PurchasePriceB,
                            ProductVat = final.Vat,
                            VatUnit = item.Vat,
                            Demand = final.Demand,
                            Amount = final.Amount,
                        });
                    }

                    else
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            ProductId = item.Id,
                            Rate = item.PurchasePriceB,
                            VatUnit = item.Vat,
                        });
                    }
                }

                model.purchaseProductListDetails = purchaseProductList;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditProductPurchase(ProductPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        var demand = db.ProductPurchases.Where(r => r.Id == model.Id).FirstOrDefault();
                        var op = demand.OpeningBalance;
                        var preDemand = demand.GrandTotal;
                        demand.ChallanNo = model.ChallanNo;
                        demand.OpeningBalance = (op + preDemand) - model.GrandTotal;
                        demand.TotalDemand = model.TotalDemand;
                        demand.TortalVat = model.TotalVat;
                        demand.GrandTotal = model.GrandTotal;
                        demand.ModifiedBy = 1;
                        demand.ModifiedOn = DateTime.Now;

                        var purchaseDetails = db.ProductPurchaseDetails.Where(r => r.ProductPurchaseId == model.Id).ToList();
                        foreach (var item in purchaseDetails)
                        {
                            db.ProductPurchaseDetails.Remove(item);
                        }

                        party.OpeningBalance = (party.OpeningBalance + preDemand) - model.GrandTotal;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();
                        foreach (var item in model.purchaseProductListDetails)
                        {
                            if (!(item.Demand == 0 || item.Demand == null))
                            {
                                ProductPurchaseDetail productPurchaseDetail = new ProductPurchaseDetail();
                                productPurchaseDetail.ProductPurchaseId = model.Id;
                                productPurchaseDetail.ProductId = item.ProductId;
                              //  productPurchaseDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productPurchaseDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productPurchaseDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productPurchaseDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productPurchaseDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                              //  productPurchaseDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productPurchaseDetail.Rate = item.Rate;
                                db.ProductPurchaseDetails.Add(productPurchaseDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                decimal? openingStock = (opStock + productPurchaseDetail.Demand) ?? 0;
                                var proDet = productDetails.Where(r => r.Id == item.ProductId).FirstOrDefault();
                                proDet.OpeningStock = openingStock;
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("ProductPurchaseListShow", new { Msg="Product Purchase Edited Successfully",date=model.Date});
                       // return RedirectToAction("ProductPurchaseList", new { partyId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditProductPurchase", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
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
        }

        public ActionResult EditProductPurchaseNew(int id, string Msg, string Err)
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
                ProductPurchaseModelView model = new ProductPurchaseModelView();
                List<PurchaseProductList> purchaseProductList = new List<PurchaseProductList>();
                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;


                var purchase = db.ProductPurchases.Where(r => r.Id == id).FirstOrDefault();
                model.Id = purchase.Id;
                model.ChallanNo = purchase.ChallanNo;
                model.Date = purchase.Date;
                model.PartyId = purchase.PartyId;
                model.TotalDemand = purchase.TotalDemand;
                model.TotalVat = purchase.TortalVat;
                model.GrandTotal = purchase.GrandTotal;
                model.PartyName = purchase.Party_MSTR.PartyCode + "-" + purchase.Party_MSTR.Name;

                var purchaseDetails = db.ProductPurchaseDetails.Where(r => r.ProductPurchaseId == purchase.Id).ToList();
                var productDatails = db.Product_MSTR.Where(r => r.AreaId == areaId).OrderBy(o => o.DsrPosition).ToList();
                foreach (var item in productDatails)
                {
                    var final = purchaseDetails.Where(r => r.ProductId == item.Id).FirstOrDefault();
                    if (final != null)
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            PurchaseProductId = final.ProductPurchaseId,
                            ProductId = final.ProductId,
                           // Rate = final.Rate,
                            Rate = item.PurchasePriceB,
                            ProductVat = final.Vat,
                            VatUnit = item.Vat,
                            Demand = final.Demand,
                            Amount = final.Amount,
                        });
                    }

                    else
                    {
                        purchaseProductList.Add(new PurchaseProductList
                        {
                            Product = item.BasicProduct_MSTR.ProductName + " " + item.PackSize + " " + item.PackUnit_MSTR.Description,
                            ProductId = item.Id,
                            Rate = item.PurchasePriceB,
                            VatUnit = item.Vat,
                        });
                    }
                }

                model.purchaseProductListDetails = purchaseProductList;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditProductPurchaseNew(ProductPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        int areaId = Convert.ToInt32(Session["areaid"]);
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        var demand = db.ProductPurchases.Where(r => r.Id == model.Id).FirstOrDefault();
                        var op = demand.OpeningBalance;
                        var preDemand = demand.GrandTotal;
                        demand.ChallanNo = model.ChallanNo;
                        demand.OpeningBalance = (op + preDemand) - model.GrandTotal;
                        demand.TotalDemand = model.TotalDemand;
                        demand.TortalVat = model.TotalVat;
                        demand.GrandTotal = model.GrandTotal;
                        demand.ModifiedBy = 1;
                        demand.ModifiedOn = DateTime.Now;

                        var purchaseDetails = db.ProductPurchaseDetails.Where(r => r.ProductPurchaseId == model.Id).ToList();
                        foreach (var item in purchaseDetails)
                        {
                            db.ProductPurchaseDetails.Remove(item);
                        }

                        party.OpeningBalance = (party.OpeningBalance + preDemand) - model.GrandTotal;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var productDetails = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();
                        foreach (var item in model.purchaseProductListDetails)
                        {
                            if (!(item.Demand == 0 || item.Demand == null))
                            {
                                ProductPurchaseDetail productPurchaseDetail = new ProductPurchaseDetail();
                                productPurchaseDetail.ProductPurchaseId = model.Id;
                                productPurchaseDetail.ProductId = item.ProductId;
                              //  productPurchaseDetail.Vat = item.ProductVat == null ? 0 : item.ProductVat;
                                productPurchaseDetail.VatPercentage = item.VatUnit == null ? 0 : item.VatUnit;
                                productPurchaseDetail.Demand = item.Demand == null ? 0 : item.Demand;
                                productPurchaseDetail.Vat = Math.Round((decimal)((((item.Demand == null ? 0 : item.Demand) * item.Rate) * item.VatUnit) / 100), 2);
                                productPurchaseDetail.Amount = Math.Round((decimal)((item.Demand == null ? 0 : item.Demand) * item.Rate), 2);
                            //    productPurchaseDetail.Amount = item.Amount == null ? 0 : item.Amount;
                                productPurchaseDetail.Rate = item.Rate;
                                db.ProductPurchaseDetails.Add(productPurchaseDetail);
                                var opStock = productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productDetails.Where(r => r.Id == item.ProductId).Select(s => s.OpeningStock).FirstOrDefault();
                                decimal? openingStock = (opStock + productPurchaseDetail.Demand) ?? 0;
                                var proDet = productDetails.Where(r => r.Id == item.ProductId).FirstOrDefault();
                                proDet.OpeningStock = openingStock;
                            }
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("ProductPurchaseListShow", new { Msg = "Product Purchase Edited Successfully", date = model.Date });
                       // return RedirectToAction("ProductPurchaseList", new { partyId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditProductPurchase", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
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
        }

        public JsonResult ChkDupInv(string invoice)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var chk = db.ProductPurchases.Any(s => s.ChallanNo == invoice);
                return Json(chk, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
