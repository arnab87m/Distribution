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
    [SessionExpire]
    public class MilkPurchaseController : Controller
    {
        //
        // GET: /MilkPurchase/

        public ActionResult MilkPurchaseListShow(string Msg, string Err, string date)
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
                List<MilkPurchaseModelView> model = new List<MilkPurchaseModelView>();
                var milkPurchase = db.MilkPurchases.Where(r => r.AreaId == areaId).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).Take(100).ToList();
                foreach (var item in milkPurchase)
                {
                    model.Add(new MilkPurchaseModelView
                    {
                        Id = item.Id,
                        PartyName = item.Party_MSTR.Name,
                        ChallanNo = item.ChallanNo,
                        DepoName = item.Depo_MSTR.Name,
                        Shift = item.Shift,
                        TotalCrate = item.NoOfCrate,
                        TotalAmount = item.TotalPurchaseAmount,
                        Date = item.Date
                    });
                }
                return View(model);
            }
        }

        public ActionResult MilkPurchaseList(int partyId, string dateFrom, string DateTo, string Msg, string Err)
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
                List<MilkPurchaseModelView> model = new List<MilkPurchaseModelView>();
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTime.ParseExact(DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                if (partyId == 10000000)
                {
                    var milkPurchase = db.MilkPurchases.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).ToList();
                    foreach (var item in milkPurchase)
                    {
                        model.Add(new MilkPurchaseModelView
                        {
                            Id = item.Id,
                            PartyName = item.Party_MSTR.Name,
                            ChallanNo = item.ChallanNo,
                            DepoName = item.Depo_MSTR.Name,
                            Shift = item.Shift,
                            TotalCrate = item.NoOfCrate,
                            TotalAmount = item.TotalPurchaseAmount,
                            Date = item.Date
                        });
                    }
                }
                else
                {
                    var milkPurchase = db.MilkPurchases.Where(r => r.AreaId == AreaId && r.DateTime >= DateFrom && r.DateTime <= dateTo && r.PartyId == partyId).OrderByDescending(o => o.DateTime).ThenBy(t => t.PartyId).ToList();
                    foreach (var item in milkPurchase)
                    {
                        model.Add(new MilkPurchaseModelView
                        {
                            Id = item.Id,
                            PartyName = item.Party_MSTR.Name,
                            ChallanNo = item.ChallanNo,
                            DepoName = item.Depo_MSTR.Name,
                            Shift = item.Shift,
                            TotalCrate = item.NoOfCrate,
                            TotalAmount = item.TotalPurchaseAmount,
                            Date = item.Date
                        });
                    }
                }
                return View(model);
            }
        }
        public ActionResult CreateMilkPurchase(MilkPurchaseModelView model, string Msg, string Err)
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
                List<SelectListItem> li = new List<SelectListItem>();
                li.Add(new SelectListItem { Text = "Morning", Value = "1" });
                li.Add(new SelectListItem { Text = "Evening", Value = "2" });
                ViewBag.shift = li;

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);

                var lastTransaction = db.MilkPurchases.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();

                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                var Depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.DepoCode + "-" + s.Name
                }).ToList();
                ViewBag.depo = Depo;

                if (lastTransaction == null)
                {
                    model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                }
                else
                {
                    model.Date = lastTransaction.Date;
                }

                return View(model);
            }
        }

        [HttpPost]
        public ActionResult CreateMilkPurchase(MilkPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var chk = db.MilkPurchases.Any(s => s.ChallanNo == model.ChallanNo);
                if (chk == true)
                {
                    return RedirectToAction("CreateMilkPurchase", new { Msg = "Challan No. Already Exist" });
                }

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);

                var demDate = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var tomorrow = DateTime.Now.AddDays(1);
                if (demDate > tomorrow)
                {
                    return RedirectToAction("CreateMilkPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = demDate.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("CreateMilkPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        int fYear = Convert.ToInt32(Session["fid"]);

                        MilkPurchase milkPurchase = new MilkPurchase();
                        milkPurchase.Date = model.Date;
                        milkPurchase.PartyId = model.PartyId;
                        milkPurchase.DepoId = model.DepoId;
                        milkPurchase.ZoneId = model.ZoneId;
                        milkPurchase.ShiftId = model.ShiftId;
                        milkPurchase.Shift = model.Shift;
                        milkPurchase.ChallanNo = model.ChallanNo;
                        milkPurchase.NoOfCrate = model.TotalCrate;
                        milkPurchase.OpeningBalance = party.OpeningBalance - model.TotalAmount;
                        milkPurchase.TotalPurchaseAmount = model.TotalAmount;
                        milkPurchase.AreaId = areaId;
                        milkPurchase.FyId = fYear;
                        milkPurchase.CreatedBy = 1;
                        milkPurchase.DateTime = DateTime.ParseExact(model.Date, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        milkPurchase.CreatedOn = DateTime.Now;
                        db.MilkPurchases.Add(milkPurchase);
                        db.SaveChanges();

                        // var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        party.OpeningBalance = party.OpeningBalance - model.TotalAmount;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;



                        foreach (var item in model.PurchaseMilkList)
                        {
                            MilkPurchaseDetail milkPurchaseDetail = new MilkPurchaseDetail();
                            milkPurchaseDetail.PurchaseId = milkPurchase.Id;
                            milkPurchaseDetail.MilkTypeId = item.MilkTypeId;
                            milkPurchaseDetail.Rate = item.Rate;
                            milkPurchaseDetail.Quantity = item.Demand == null ? 0 : item.Demand;
                            milkPurchaseDetail.Amount = milkPurchaseDetail.Rate * milkPurchaseDetail.Quantity;
                            db.MilkPurchaseDetails.Add(milkPurchaseDetail);

                        }
                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("CreateMilkPurchase", new { Msg = "Product Purchase Order Saved Successfully...." });
                    }
                    catch
                    {
                        return RedirectToAction("CreateMilkPurchase", new { Msg = "Product Purchase Order Failed To Save...." });
                    }
                }
            }
        }

        public JsonResult getZone(int party)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var zone = db.Party_MSTR.Where(r => r.Id == party && r.AreaId == areaId).Select(s => new
                {
                    name = s.Zone_MSTR.Zone,
                    id = s.ZoneId

                }).FirstOrDefault();

                return Json(zone, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult getAllMilkType(int PartyId, int depoId)
        {
            List<SelectListItem> li = new List<SelectListItem>();
            li.Add(new SelectListItem { Text = "Morning", Value = "1" });
            li.Add(new SelectListItem { Text = "Evening", Value = "2" });
            ViewBag.shift = li;

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";

            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var lastTransaction = db.MilkPurchases.Where(r => r.AreaId == areaId).OrderByDescending(q => q.Id).FirstOrDefault();

                var Party = db.Party_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.PartyCode + "-" + s.Name
                }).ToList();
                ViewBag.party = Party;

                var Depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.DepoCode + "-" + s.Name
                }).ToList();
                ViewBag.depo = Depo;
                MilkPurchaseModelView model = new MilkPurchaseModelView();
                List<PurchaseMilkType> ListMilk = new List<PurchaseMilkType>();
                if (lastTransaction == null)
                {
                    model.Date = DateTime.Today.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                }
                else
                {
                    model.Date = lastTransaction.Date;
                }
                if (PartyId != null && depoId != null)
                {
                    var partyDetails = db.Party_MSTR.Where(r => r.Id == PartyId && r.AreaId == areaId).FirstOrDefault();
                    var milkList = db.DepoRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneId == partyDetails.ZoneId && r.DepoId == depoId && r.IsActive == true).ToList();
                    if (milkList.Count() > 0)
                    {
                        foreach (var item in milkList)
                        {
                            ListMilk.Add(new PurchaseMilkType
                            {
                                MilkType = item.MilkType_MSTR.MilkType,
                                MilkTypeId = item.MilkTypeId,
                                MorningCrate = item.MorningCrate,
                                EveningCrate = item.EveningCrate,
                                Rate = item.PurchasePrice
                            });
                        }

                        model.Zone = milkList.FirstOrDefault().Zone_MSTR.Zone;
                        model.ZoneId = partyDetails.ZoneId;
                        model.OpeningBalance = partyDetails.OpeningBalance;
                        model.PurchaseMilkList = ListMilk;
                        ViewBag.focus = 1;
                        return View("CreateMilkPurchase", model);
                    }
                    else
                    {
                        return RedirectToAction("CreateMilkPurchase", new { Msg = "Product Purchase Order Failed To Save...." });
                    }
                }

                else
                {
                    return RedirectToAction("CreateMilkPurchase");
                }
            }

        }

        public ActionResult EditMilkPurchase(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var roleId = Convert.ToInt32(Session["RoleId"]);
                MilkPurchaseModelView model = new MilkPurchaseModelView();
                List<PurchaseMilkType> purchaseMilkType = new List<PurchaseMilkType>();

                var purchase = db.MilkPurchases.Where(r => r.Id == id).FirstOrDefault();
                var chkEdit = db.Edit_Setting.Where(c => c.AreaId == areaId && c.RoleId == roleId).FirstOrDefault();
                var editLimit = purchase.CreatedOn.Value.AddDays(Convert.ToDouble(chkEdit.Allow));
                if (chkEdit == null)
                {
                    return RedirectToAction("CreateMilkPurchase", new { Msg = "You Are Not Able To Entry Purchase on" + " " + model.Date });
                }
                if (DateTime.Now > editLimit)
                {
                    return RedirectToAction("MilkPurchaseList", new { partyId = 10000000, dateFrom = purchase.Date, DateTo = purchase.Date, Err = "This Transaction is not editable" });
                }

                var purchaseMilk = db.MilkPurchases.Where(r => r.Id == id).FirstOrDefault();
                model.Id = purchaseMilk.Id;
                model.ChallanNo = purchaseMilk.ChallanNo;
                model.Date = purchaseMilk.Date;
                model.PartyName = purchaseMilk.Party_MSTR.PartyCode + " " + purchaseMilk.Party_MSTR.Name;
                model.DepoName = purchaseMilk.Depo_MSTR.DepoCode + " " + purchaseMilk.Depo_MSTR.Name;
                model.Zone = purchaseMilk.Zone_MSTR.ZoneCode + " " + purchaseMilk.Zone_MSTR.Zone;
                model.Shift = purchaseMilk.Shift;
                model.PartyId = purchaseMilk.PartyId;
                model.ShiftId = purchaseMilk.ShiftId;
                model.TotalAmount = purchaseMilk.TotalPurchaseAmount;
                model.TotalCrate = purchaseMilk.NoOfCrate;



                var milkPurchaseDetails = db.MilkPurchaseDetails.Where(r => r.PurchaseId == purchaseMilk.Id).ToList();
                var milkList = db.DepoRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneId == purchaseMilk.ZoneId && r.DepoId == purchaseMilk.DepoId && r.IsActive == true).ToList();
                foreach (var item in milkList)
                {
                    var final = milkPurchaseDetails.Where(r => r.MilkTypeId == item.MilkTypeId).FirstOrDefault();

                    if (final != null)
                    {
                        var shift = final.MilkPurchase.ShiftId;
                        if (shift == 1)
                        {
                            purchaseMilkType.Add(new PurchaseMilkType
                            {
                                purchaseId = final.PurchaseId,
                                MilkTypeId = final.MilkTypeId,
                                MilkType = item.MilkType_MSTR.MilkType,
                                Rate = final.Rate,
                                Demand = final.Quantity,
                                Amount = final.Amount,
                                MorningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault(),
                                EveningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault(),
                                storeCrate = (final.Quantity / milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault()),

                            });
                        }

                        else
                        {
                            purchaseMilkType.Add(new PurchaseMilkType
                            {
                                purchaseId = final.PurchaseId,
                                MilkTypeId = final.MilkTypeId,
                                MilkType = item.MilkType_MSTR.MilkType,
                                Rate = final.Rate,
                                Demand = final.Quantity,
                                Amount = final.Amount,
                                MorningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault(),
                                EveningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault(),
                                storeCrate = (final.Quantity / milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault()),
                            });


                        }
                    }


                    else
                    {
                        purchaseMilkType.Add(new PurchaseMilkType
                        {
                            purchaseId = 0,
                            MilkTypeId = item.MilkTypeId,
                            MilkType = item.MilkType_MSTR.MilkType,
                            Rate = item.PurchasePrice,
                            Demand = 0,
                            Amount = 0,
                            MorningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault(),
                            EveningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault(),
                        });

                    }


                }

                model.PurchaseMilkList = purchaseMilkType;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditMilkPurchase(MilkPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        var demand = db.MilkPurchases.Where(r => r.Id == model.Id).FirstOrDefault();
                        var op = party.OpeningBalance;
                        var preDemand = demand.TotalPurchaseAmount;
                        demand.ChallanNo = model.ChallanNo;
                        demand.OpeningBalance = (op + preDemand) - model.TotalAmount;
                        demand.NoOfCrate = model.TotalCrate;
                        demand.ModifiedBy = 1;
                        demand.ModifiedOn = DateTime.Now;
                        demand.TotalPurchaseAmount = model.TotalAmount;


                        party.OpeningBalance = (op + preDemand) - model.TotalAmount;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var purchaseDetails = db.MilkPurchaseDetails.Where(r => r.PurchaseId == model.Id).ToList();
                        foreach (var item in purchaseDetails)
                        {
                            db.MilkPurchaseDetails.Remove(item);
                        }


                        foreach (var item in model.PurchaseMilkList)
                        {
                            MilkPurchaseDetail milkPurchaseDetail = new MilkPurchaseDetail();
                            milkPurchaseDetail.PurchaseId = model.Id;
                            milkPurchaseDetail.MilkTypeId = item.MilkTypeId;
                            milkPurchaseDetail.Rate = item.Rate;
                            milkPurchaseDetail.Quantity = item.Demand == null ? 0 : item.Demand;
                            milkPurchaseDetail.Amount = milkPurchaseDetail.Rate * milkPurchaseDetail.Quantity;
                            db.MilkPurchaseDetails.Add(milkPurchaseDetail);
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("MilkPurchaseListShow", new { Msg = "Milk Purchase Edited Successfully", date = model.Date });
                        //  return RedirectToAction("MilkPurchaseList", new { partyId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditMilkPurchase", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
                    }
                }

            }
        }

        public ActionResult EditMilkPurchaseNew(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                MilkPurchaseModelView model = new MilkPurchaseModelView();
                List<PurchaseMilkType> purchaseMilkType = new List<PurchaseMilkType>();

                var purchaseMilk = db.MilkPurchases.Where(r => r.Id == id).FirstOrDefault();
                model.Id = purchaseMilk.Id;
                model.ChallanNo = purchaseMilk.ChallanNo;
                model.Date = purchaseMilk.Date;
                model.PartyName = purchaseMilk.Party_MSTR.PartyCode + " " + purchaseMilk.Party_MSTR.Name;
                model.DepoName = purchaseMilk.Depo_MSTR.DepoCode + " " + purchaseMilk.Depo_MSTR.Name;
                model.Zone = purchaseMilk.Zone_MSTR.ZoneCode + " " + purchaseMilk.Zone_MSTR.Zone;
                model.Shift = purchaseMilk.Shift;
                model.PartyId = purchaseMilk.PartyId;
                model.ShiftId = purchaseMilk.ShiftId;
                model.TotalAmount = purchaseMilk.TotalPurchaseAmount;
                model.TotalCrate = purchaseMilk.NoOfCrate;


                var milkPurchaseDetails = db.MilkPurchaseDetails.Where(r => r.PurchaseId == purchaseMilk.Id).ToList();
                var milkList = db.DepoRate_MSTR.Where(r => r.AreaId == areaId && r.ZoneId == purchaseMilk.ZoneId && r.DepoId == purchaseMilk.DepoId && r.IsActive == true).ToList();
                foreach (var item in milkList)
                {
                    var final = milkPurchaseDetails.Where(r => r.MilkTypeId == item.MilkTypeId).FirstOrDefault();
                    var shift = final.MilkPurchase.ShiftId;
                    if (final != null)
                    {
                        if (shift == 1)
                        {
                            purchaseMilkType.Add(new PurchaseMilkType
                            {
                                purchaseId = final.PurchaseId,
                                MilkTypeId = final.MilkTypeId,
                                MilkType = item.MilkType_MSTR.MilkType,
                                Rate = item.PurchasePrice,
                                Demand = final.Quantity,
                                Amount = final.Amount,
                                MorningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault(),
                                EveningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault(),
                                storeCrate = (final.Quantity / milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault()),

                            });
                        }

                        else
                        {
                            purchaseMilkType.Add(new PurchaseMilkType
                            {
                                purchaseId = final.PurchaseId,
                                MilkTypeId = final.MilkTypeId,
                                MilkType = item.MilkType_MSTR.MilkType,
                                Rate = item.PurchasePrice,
                                Demand = final.Quantity,
                                Amount = final.Amount,
                                MorningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault(),
                                EveningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault(),
                                storeCrate = (final.Quantity / milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault()),
                            });


                        }
                    }


                    else
                    {
                        purchaseMilkType.Add(new PurchaseMilkType
                        {
                            purchaseId = 0,
                            MilkTypeId = item.MilkTypeId,
                            MilkType = item.MilkType_MSTR.MilkType,
                            Rate = item.PurchasePrice,
                            Demand = 0,
                            Amount = 0,
                            MorningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.MorningCrate).FirstOrDefault(),
                            EveningCrate = milkList.Where(r => r.MilkTypeId == item.MilkTypeId).Select(s => s.EveningCrate).FirstOrDefault(),
                        });

                    }


                }

                model.PurchaseMilkList = purchaseMilkType;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditMilkPurchaseNew(MilkPurchaseModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        var party = db.Party_MSTR.Where(r => r.Id == model.PartyId).FirstOrDefault();
                        var demand = db.MilkPurchases.Where(r => r.Id == model.Id).FirstOrDefault();
                        var op = party.OpeningBalance;
                        var preDemand = demand.TotalPurchaseAmount;
                        demand.ChallanNo = model.ChallanNo;
                        demand.OpeningBalance = (op + preDemand) - model.TotalAmount;
                        demand.NoOfCrate = model.TotalCrate;
                        demand.ModifiedBy = 1;
                        demand.ModifiedOn = DateTime.Now;
                        demand.TotalPurchaseAmount = model.TotalAmount;


                        party.OpeningBalance = (op + preDemand) - model.TotalAmount;
                        party.ModifiedBy = 1;
                        party.ModifiedOn = DateTime.Now;

                        var purchaseDetails = db.MilkPurchaseDetails.Where(r => r.PurchaseId == model.Id).ToList();
                        foreach (var item in purchaseDetails)
                        {
                            db.MilkPurchaseDetails.Remove(item);
                        }


                        foreach (var item in model.PurchaseMilkList)
                        {
                            MilkPurchaseDetail milkPurchaseDetail = new MilkPurchaseDetail();
                            milkPurchaseDetail.PurchaseId = model.Id;
                            milkPurchaseDetail.MilkTypeId = item.MilkTypeId;
                            milkPurchaseDetail.Rate = item.Rate;
                            milkPurchaseDetail.Quantity = item.Demand;
                            milkPurchaseDetail.Amount = milkPurchaseDetail.Rate * milkPurchaseDetail.Quantity;
                            db.MilkPurchaseDetails.Add(milkPurchaseDetail);
                        }

                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("MilkPurchaseListShow", new { Msg = "Milk Purchase Edited Successfully", date = model.Date });
                        // return RedirectToAction("MilkPurchaseList", new { partyId = 10000000, dateFrom = demand.Date, DateTo = demand.Date, Msg = "Milk Order Edited Successfully...." });
                    }

                    catch
                    {
                        scope.Dispose();
                        return RedirectToAction("EditMilkPurchase", new { id = model.Id, Err = "Milk Order Edit is Failed...." });
                    }
                }

            }
        }

        public JsonResult ChkDupInv(string invoice)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var chk = db.MilkPurchases.Any(s => s.ChallanNo == invoice);
                return Json(chk, JsonRequestBehavior.AllowGet);
            }
        }


    }
}
