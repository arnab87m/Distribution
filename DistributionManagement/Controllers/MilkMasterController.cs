using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Data.Entity.Validation;

namespace DistributionManagement.Controllers
{
    [SessionExpire]
    public class MilkMasterController : Controller
    {


        #region AREA OPERATION
        public ActionResult OperationAreaList(string Msg, string Err)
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
                var route = db.OperationArea_MSTR.ToList();
                return View(route);
            }
        }

        public ActionResult AreaList(string Msg, string Err)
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
                var route = db.OperationArea_MSTR.ToList();
                return View(route);
            }
        }

        public ActionResult CreateOperationArea()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateOperationArea(OperationArea_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int userId = Convert.ToInt32(Session["userid"]);

                Setting modelSetting = new Setting();
                var checkcodeDuplicate = db.OperationArea_MSTR.Any(c => c.AreaCode == model.AreaCode && c.AreaName == model.AreaName);
                if (checkcodeDuplicate)
                {
                    return RedirectToAction("AreaList", new { Err = "Area Already Exist..." });
                }
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.IsActive = true;
                    db.OperationArea_MSTR.Add(model);
                    db.SaveChanges();
                    var settings = db.Settings.Where(r => r.AreaId == model.Id).ToList();
                    if (settings.Count() > 0)
                    {
                        foreach (var item in settings)
                        {
                            if (item.Name.Trim() != "Days Allows To Edit")
                            {
                                modelSetting.Name = "Days Allows To Edit";
                                modelSetting.Allow = 0;
                                modelSetting.AreaId = model.Id;
                                modelSetting.CreatedBy = userId;
                                modelSetting.CreatedOn = DateTime.Now;
                                db.Settings.Add(modelSetting);
                            }

                            else if (item.Name.Trim() != "Enable Or Disable Credit Limit")
                            {
                                modelSetting.Name = "Enable Or Disable Credit Limit";
                                modelSetting.Allow = userId;
                                modelSetting.AreaId = model.Id;
                                modelSetting.CreatedBy = userId;
                                modelSetting.EnableCreditLimit = "Yes";
                                modelSetting.CreatedOn = DateTime.Now;
                                db.Settings.Add(modelSetting);
                            }
                        }
                    }

                    else
                    {
                        for (int i = 1; i <= 2; i++)
                        {
                            if (i == 1)
                            {
                                modelSetting.Name = "Days Allows To Edit";
                                modelSetting.Allow = 0;
                                modelSetting.AreaId = model.Id;
                                modelSetting.CreatedBy = userId;
                                modelSetting.CreatedOn = DateTime.Now;
                                db.Settings.Add(modelSetting);
                                db.SaveChanges();
                            }
                            else if (i == 2)
                            {
                                modelSetting.Name = "Enable Or Disable Credit Limit";
                                modelSetting.Allow = 1;
                                modelSetting.AreaId = model.Id;
                                modelSetting.CreatedBy = userId;
                                modelSetting.EnableCreditLimit = "Yes";
                                modelSetting.CreatedOn = DateTime.Now;
                                db.Settings.Add(modelSetting);
                                db.SaveChanges();
                            }

                        }

                    }

                    return RedirectToAction("AreaList", new { Msg = "Area Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("AreaList", new { Err = "Area Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditOperationArea(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.OperationArea_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditOperationArea(OperationArea_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int userId = Convert.ToInt32(Session["userid"]);
                    var checkcodeDuplicate = db.OperationArea_MSTR.Any(c => c.AreaCode == model.AreaCode && c.AreaName == model.AreaName);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("AreaList", new { Err = "Area Already Exist..." });
                    }
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.IsActive = true;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("AreaList", new { Msg = "Area Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("AreaList", new { Err = "Area Updation Failed...." });
                }
            }
        }


        #endregion

        #region ZONE Master
        public ActionResult ZoneList(string Msg, string Err)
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
                var zone = db.Zone_MSTR.Where(r => r.AreaId == AreaId).ToList();
                return View(zone);
            }

        }

        public ActionResult CreateZone()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateZone(Zone_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int AreaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    var checkcodeDuplicate = db.Zone_MSTR.Any(c => c.AreaId == AreaId && c.ZoneCode == model.ZoneCode && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("ZoneList", new { Err = "Zone Code Already Exist..." });
                    }
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.IsActive = true;
                    model.AreaId = AreaId;
                    db.Zone_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("ZoneList", new { Msg = "Zone Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("ZoneList", new { Err = "Zone Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditZone(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Zone_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditZone(Zone_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int AreaId = Convert.ToInt32(Session["areaid"]);
                    int userId = Convert.ToInt32(Session["userid"]);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.IsActive = true;
                    model.AreaId = AreaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("ZoneList", new { Msg = "Zone Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("ZoneList", new { Err = "Zone Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteZone(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Zone_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Zone_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("ZoneList", new { Msg = "Zone Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("ZoneList", new { Err = "Zone Is Not Deleted.It Is Used In Application Data...." });
                }
            }
        }

        [HttpGet]
        public ActionResult DisplayZone(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Zone_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }
        #endregion

        #region ROUTE MASTER
        public ActionResult RouteList(string Msg, string Err)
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
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var route = db.Route_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(route);
            }
        }

        public ActionResult CreateRoute()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode + "-" + s.Zone
                }).ToList();
                ViewBag.Zone = zoneCode;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateRoute(Route_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                var checkcodeDuplicate = db.Route_MSTR.Any(c => c.RouteCode == model.RouteCode && c.AreaId == areaId);
                if (checkcodeDuplicate)
                {
                    return RedirectToAction("RouteList", new { Err = "Route Code Already Exist..." });
                }
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.AreaId = areaId;
                    db.Route_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("RouteList", new { Msg = "Route Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RouteList", new { Err = "Route Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditRoute(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode + "-" + s.Zone
                }).ToList();
                ViewBag.Zone = zoneCode;
                var details = db.Route_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditRoute(Route_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    int userId = Convert.ToInt32(Session["userid"]);
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("RouteList", new { Msg = "Route Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RouteList", new { Err = "Route Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteRoute(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Route_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Route_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("RouteList", new { Msg = "Route Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RouteList", new { Err = "Route Is Not Deleted. It Is Used In Application Data...." });
                }
            }
        }

        public ActionResult ViewRoute(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Route_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }
        #endregion

        #region TRIP MASTER
        public ActionResult TripList(string Msg, string Err)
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
                var route = db.Trip_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(route);
            }
        }

        public ActionResult CreateTrip()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateTrip(Trip_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.AreaId = areaId;
                    db.Trip_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("TripList", new { Msg = "Trip Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("TripList", new { Err = "Trip Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditTrip(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Trip_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditTrip(Trip_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("TripList", new { Msg = "Trip Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("TripList", new { Err = "Trip Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteTrip(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Trip_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Trip_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("TripList", new { Msg = "Trip Deleted Successfully. ...." });
                }
                catch
                {
                    return RedirectToAction("TripList", new { Err = "Trip Is Not Deleted.It IS Used In Application Data...." });
                }
            }
        }
        #endregion

        #region RETAILER MASTER

        public ActionResult RetailerList(string Msg, string Err)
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
                List<RetailerModelView> model = new List<RetailerModelView>();
                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).OrderBy(o => o.SerialNo).ToList();
                foreach (var item in retailer)
                {
                    model.Add(new RetailerModelView
                    {
                        Zone = item.Zone_MSTR.ZoneCode + "-" + item.Zone_MSTR.Zone,
                        RetailerCode = item.RetailerCode,
                        RetailerName = item.RetailerName,
                        Address = item.Address == null ? "NA" : item.Address,
                        SecurityDeposite = item.SecurityDeposite,
                        OpeningBalance = item.OpeningBalance,
                        ClosingBalance = item.ClosingBalance,
                        Id = item.Id,
                        MobileNo = item.MobileNo,
                        Status = item.IsActive == true ? "Active" : "In-Active"
                    });
                }
                return View(model);
            }

        }

        public ActionResult CreateRetailer()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var route = db.Route_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RouteDescription
                }).ToList();
                ViewBag.Route = route;

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripDescription
                }).ToList();
                ViewBag.Trip = trip;

                var bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.Bank = bank;

                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateRetailer(RetailerModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    var checkcodeDuplicate = db.Retailer_MSTR.Any(c => c.AreaId == areaId && c.ZoneCode == model.ZoneCode && c.RetailerCode == model.RetailerCode && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("RetailerList", new { Err = "Retailer Code Already Exist..." });
                    }

                    var checkNameDuplicate = db.Retailer_MSTR.Any(c => c.AreaId == areaId && c.ZoneCode == model.ZoneCode && c.RetailerName.Trim() == model.RetailerName.Trim() && c.IsActive == true);
                    if (checkNameDuplicate)
                    {
                        return RedirectToAction("RetailerList", new { Err = "Retailer Name Already Exist..." });
                    }

                    var role = db.Role_MSTR.Where(r => r.AreaId == areaId && r.RoleName.Trim() == "Retailer").ToList();
                    if (role.Count() == 0)
                    {
                        Role_MSTR role_MSTR = new Role_MSTR();
                        role_MSTR.RoleName = "Retailer";
                        role_MSTR.AreaId = areaId;
                        role_MSTR.CreatedBy = userId;
                        role_MSTR.CreatedOn = DateTime.Now;
                        role_MSTR.IsActive = true;
                        db.Role_MSTR.Add(role_MSTR);
                        db.SaveChanges();
                    }

                    var roleDetails = db.Role_MSTR.Where(r => r.AreaId == areaId && r.RoleName.Trim() == "Retailer").ToList();

                    Retailer_MSTR retailer_MSTR = new Retailer_MSTR();
                    retailer_MSTR.Address = model.Address;
                    retailer_MSTR.BalanceType = model.BalanceType;
                    retailer_MSTR.ClosingBalance = model.OpeningBalance == null ? 0 : model.OpeningBalance;
                    retailer_MSTR.OpeningBalance = model.OpeningBalance == null ? 0 : model.OpeningBalance;
                    retailer_MSTR.AreaId = areaId;
                    retailer_MSTR.TripId = model.TripId;
                    retailer_MSTR.CreatedBy = userId;
                    retailer_MSTR.CreatedOn = DateTime.Now;
                    retailer_MSTR.CreditLimit = model.CreditLimit == null ? 0 : model.CreditLimit;
                    retailer_MSTR.Description = model.Description;
                    retailer_MSTR.EveningRoute = model.EveningRoute;
                    retailer_MSTR.MobileNo = model.MobileNo;
                    retailer_MSTR.MorningRoute = model.MorningRoute;
                    retailer_MSTR.ProductRoute = model.ProductRoute;
                    retailer_MSTR.RetailerCode = model.RetailerCode;
                    retailer_MSTR.RetailerName = model.RetailerName;
                    retailer_MSTR.SecurityDeposite = model.SecurityDeposite;
                    retailer_MSTR.SerialNo = model.SerialNo;
                    retailer_MSTR.TinNo = model.TinNo == "" ? null : model.TinNo;
                    retailer_MSTR.ZoneCode = model.ZoneCode;
                    retailer_MSTR.YearlyTarget = model.YearlyTarget == null ? 0 : model.YearlyTarget;
                    retailer_MSTR.ExtendedCreditLimit = model.ExtendedCreditLimit == null ? 0 : model.ExtendedCreditLimit;
                    retailer_MSTR.IsActive = true;
                    retailer_MSTR.BankId = model.BankId;
                    retailer_MSTR.BlackListed = model.IsBlacklist;
                    retailer_MSTR.ProductTripId = model.ProductTripId;
                    db.Retailer_MSTR.Add(retailer_MSTR);
                    db.SaveChanges();

                    RetailerOpeningBalance retailerOpeningBalance = new RetailerOpeningBalance();
                    retailerOpeningBalance.RetailerId = retailer_MSTR.Id;
                    retailerOpeningBalance.OpeningBalance = model.OpeningBalance == null ? 0 : model.OpeningBalance;
                    retailerOpeningBalance.CreatedBy = userId;
                    retailerOpeningBalance.CreatedOn = DateTime.Now;
                    retailerOpeningBalance.FYearId = fYear;
                    retailerOpeningBalance.AreaId = areaId;
                    db.RetailerOpeningBalances.Add(retailerOpeningBalance);
                    db.SaveChanges();

                    var retailerName = retailer_MSTR.RetailerName.Trim();
                    var userName = retailerName.Replace(" ", "");

                    Users_MSTR users_MSTR = new Users_MSTR();
                    users_MSTR.Name = retailer_MSTR.RetailerName;
                    users_MSTR.UserName = userName.ToLower();
                    users_MSTR.Password = "123456";
                    users_MSTR.MobileNo = retailer_MSTR.MobileNo;
                    users_MSTR.RoleId = roleDetails.Select(s => s.Id).FirstOrDefault();
                    users_MSTR.Address = retailer_MSTR.Address;
                    users_MSTR.AreaId = areaId;
                    users_MSTR.IsActive = true;
                    users_MSTR.CreatedBy = userId;
                    users_MSTR.CreatedOn = DateTime.Now;
                    users_MSTR.RetailerCode = retailer_MSTR.RetailerCode;
                    db.Users_MSTR.Add(users_MSTR);
                    db.SaveChanges();

                    return RedirectToAction("RetailerList", new { Msg = "Retailer Creatrd Successfully" });
                }

                //catch
                //{
                //    return RedirectToAction("RetailerList", new { Err = "Retailer Creation Failed " });
                //}

                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                        }
                    }
                    throw;
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    return RedirectToAction("ShowAllUser", new { Err = "User details  not  saved successfully.." });

                }
            }
        }

        public ActionResult EditRetailer(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var route = db.Route_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RouteDescription
                }).ToList();
                ViewBag.Route = route;

                var trip = db.Trip_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.TripId
                }).ToList();
                ViewBag.Trip = trip;


                var bank = db.Bank_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.Bank = bank;

                var retailer = db.Retailer_MSTR.Where(r => r.Id == id).FirstOrDefault();
                ViewBag.ZoneName = retailer.Zone_MSTR.Zone;


                return View(retailer);
            }
        }


        [HttpPost]
        public ActionResult EditRetailer(Retailer_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int fYear = Convert.ToInt32(Session["fid"]);
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    int userId = Convert.ToInt32(Session["userid"]);
                    //var checkcodeDuplicate = db.Retailer_MSTR.Any(c => c.AreaId == areaId && c.ZoneCode == model.ZoneCode && c.RetailerCode == model.RetailerCode && c.IsActive == true);
                    //if (checkcodeDuplicate)
                    //{
                    //    return RedirectToAction("RetailerList", new { Err = "Retailer Code Already Exist..." });
                    //}
                    var retDetails = db.Retailer_MSTR.Where(r => r.Id == model.Id).FirstOrDefault();
                    var opBal = db.RetailerOpeningBalances.Where(r => r.RetailerId == model.Id).FirstOrDefault();
                    var closing = retDetails.ClosingBalance - (opBal.OpeningBalance - model.OpeningBalance);


                    retDetails.Address = model.Address;
                    retDetails.BalanceType = model.BalanceType;
                    retDetails.OpeningBalance = model.OpeningBalance == null ? 0 : model.OpeningBalance;
                    retDetails.AreaId = areaId;
                    retDetails.TripId = model.TripId;
                    retDetails.CreatedBy = userId;
                    retDetails.CreditLimit = model.CreditLimit == null ? 0 : model.CreditLimit;
                    retDetails.Description = model.Description;
                    retDetails.EveningRoute = model.EveningRoute;
                    retDetails.MobileNo = model.MobileNo;
                    retDetails.MorningRoute = model.MorningRoute;
                    retDetails.ProductRoute = model.ProductRoute;
                    retDetails.RetailerCode = model.RetailerCode;
                    retDetails.RetailerName = model.RetailerName;
                    retDetails.SecurityDeposite = model.SecurityDeposite;
                    retDetails.SerialNo = model.SerialNo;
                    retDetails.TinNo = model.TinNo == "" ? null : model.TinNo;
                    retDetails.BankId = model.BankId;
                    retDetails.ZoneCode = model.ZoneCode;
                    retDetails.YearlyTarget = model.YearlyTarget == null ? 0 : model.YearlyTarget;
                    retDetails.ExtendedCreditLimit = model.ExtendedCreditLimit == null ? 0 : model.ExtendedCreditLimit;
                    retDetails.IsActive = model.IsActive;
                    retDetails.ModifiedOn = DateTime.Now;
                    retDetails.ModifiedBy = userId;
                    retDetails.ClosingBalance = closing;
                    retDetails.BlackListed = model.BlackListed;
                    retDetails.ProductTripId = model.ProductTripId;
                    //db.Entry(model).CurrentValues.SetValues(model);
                    // db.Entry(model).State = EntityState.Modified;
                    opBal.OpeningBalance = model.OpeningBalance;
                    db.SaveChanges();
                    return RedirectToAction("RetailerList", new { Msg = "Retailer Updated Successfully" });
                }
                //catch
                //{
                //    return RedirectToAction("RetailerList", new { Msg = "Retailer Updation Failed" });
                //}
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Response.Write("- Property:" + ve.PropertyName + ", Error: " + ve.ErrorMessage);

                        }
                    }
                    throw;
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    return RedirectToAction("ShowAllUser", new { Err = "User details  not  saved successfully.." });

                }
            }
        }

        public ActionResult DeleteRetailer(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Retailer_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Retailer_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("RetailerList", new { Msg = "Retailer Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RetailerList", new { Err = "Retailer Is Not Deleted.It IS Used In Application Data...." });
                }
            }
        }

        public ActionResult DisplayRetailer(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var route = db.Route_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RouteDescription
                }).ToList();
                ViewBag.Route = route;
                RetailerModelView model = new RetailerModelView();
                var retailer = db.Retailer_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                model.Address = retailer.Address;
                model.BalanceType = retailer.BalanceType;
                model.ClosingBalance = retailer.ClosingBalance;
                model.CreditLimit = retailer.CreditLimit;
                model.Description = retailer.Description;
                model.EveningRoute = retailer.EveningRoute;
                model.ExtendedCreditLimit = retailer.ExtendedCreditLimit;
                model.MobileNo = retailer.MobileNo;
                model.MorningRoute = retailer.MorningRoute;
                // model.OpeningBalance = retailer.OpeningBalance;
                model.ProductRoute = retailer.ProductRoute;
                model.RetailerCode = retailer.RetailerCode;
                model.RetailerName = retailer.RetailerName;
                model.SecurityDeposite = retailer.SecurityDeposite;
                model.SerialNo = retailer.SerialNo;
                model.TinNo = retailer.TinNo;
                model.YearlyTarget = retailer.YearlyTarget;
                model.Zone = retailer.Zone_MSTR.Zone;
                model.ZoneCode = retailer.ZoneCode;
                model.IsActive = retailer.IsActive;
                return View(model);
            }
        }
        #endregion

        #region Milk Type

        public ActionResult MilkMasterLog(string Msg, string Err)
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
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var milkType = db.MilkType_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(milkType);
            }
        }

        public ActionResult CreateMilkType()
        {

            return View();
        }

        [HttpPost]
        public ActionResult CreateMilkType(MilkType_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    int userId = Convert.ToInt32(Session["userid"]);
                    var checkcodeDuplicate = db.MilkType_MSTR.Any(c => c.AreaId == areaId && c.MilkCode == model.MilkCode && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("MilkMasterLog", new { Err = "Milk Type Code Already Exist..." });
                    }
                    model.CreatedOn = DateTime.Now;
                    model.CreaterdBy = userId;
                    model.UserId = userId;
                    model.AreaId = areaId;
                    db.MilkType_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("MilkMasterLog", new { Msg = "Milk Type Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("MilkMasterLog", new { Err = "Milk Type Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditMilkType(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.MilkType_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditMilkType(MilkType_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                //    var getMilkType = db.MilkType_MSTR.Find(model.Id);
                var checkcodeDuplicate = db.MilkType_MSTR.Any(c => c.AreaId == areaId && c.MilkCode == model.MilkCode && c.Id != model.Id && c.IsActive == true);
                if (checkcodeDuplicate)
                {
                    return RedirectToAction("MilkMasterLog", new { Err = "Milk Type Code Already Exist..." });
                }
                var checkTypeDuplicate = db.MilkType_MSTR.Any(c => c.AreaId == areaId && c.MilkType == model.MilkType && c.Id != model.Id && c.IsActive == true);
                if (checkTypeDuplicate)
                {
                    return RedirectToAction("MilkMasterLog", new { Err = "Milk Type Name Already Exist..." });
                }
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("MilkMasterLog", new { Msg = "Milk Type Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("MilkMasterLog", new { Err = "Milk Type Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteMilkMaster(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.MilkType_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.MilkType_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("MilkMasterLog", new { Msg = "Milk Type Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("MilkMasterLog", new { Err = "Milk Type Is Not Deleted.It IS Used In Application Data...." });
                }
            }
        }

        [HttpGet]
        public ActionResult DisplayMilkType(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.MilkType_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        #endregion

        #region MILK Sales Rate
        public ActionResult MilkSalesList(string Msg, string Err)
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
                List<MilkSalesRateModelView> model = new List<MilkSalesRateModelView>();
                var salesRate = db.MilkSalesRate_MSTR.Where(r => r.AreaId == areaId && r.IsActive == true).ToList();
                foreach (var item in salesRate)
                {
                    model.Add(new MilkSalesRateModelView
                    {
                        Zone = item.Zone_MSTR.Zone,
                        MilkType = item.MilkType_MSTR.MilkType,
                        MorningCrate = item.MorningCrate,
                        EveningCrate = item.EveningCrate,
                        PurchasePrice = item.PurchasePrice,
                        RetailerPrice = item.RetailerPrice,
                        Id = item.Id
                    });

                }
                return View(model);
            }

        }

        public ActionResult CreateMilkSalesRate()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var milkCode = db.MilkType_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.MilkCode
                }).ToList();
                ViewBag.Milk = milkCode;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateMilkSalesRate(MilkSalesRateModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    MilkSalesRate_MSTR milkSalesRate_MSTR = new MilkSalesRate_MSTR();
                    milkSalesRate_MSTR.MilkCode = model.MilkCode;
                    milkSalesRate_MSTR.ZoneCode = model.ZoneCode;
                    milkSalesRate_MSTR.MorningCrate = model.MorningCrate;
                    milkSalesRate_MSTR.EveningCrate = model.EveningCrate;
                    milkSalesRate_MSTR.PurchasePrice = model.PurchasePrice;
                    milkSalesRate_MSTR.RetailerPrice = model.RetailerPrice;
                    milkSalesRate_MSTR.IsActive = true;
                    milkSalesRate_MSTR.CreatedBy = userId;
                    milkSalesRate_MSTR.CreatedOn = DateTime.Now;
                    milkSalesRate_MSTR.AreaId = areaId;
                    db.MilkSalesRate_MSTR.Add(milkSalesRate_MSTR);
                    db.SaveChanges();
                    return RedirectToAction("MilkSalesList", new { Msg = "Milk Sales Rate Creatrd Successfully" });
                }
                catch
                {

                    return RedirectToAction("MilkSalesList", new { Err = "Milk Sales Rate Creation Failed" });
                }
            }
        }

        public ActionResult EditMilkSalesRate(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var milkCode = db.MilkType_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.MilkCode
                }).ToList();
                ViewBag.Milk = milkCode;
                var salesRate = db.MilkSalesRate_MSTR.Where(r => r.Id == id).FirstOrDefault();
                ViewBag.ZoneName = salesRate.Zone_MSTR.Zone;//db.Zone_MSTR.Where(r => r.Id == salesRate.ZoneCode).Select(s => s.Zone).FirstOrDefault();
                ViewBag.MilkType = salesRate.MilkType_MSTR.MilkType;//db.MilkType_MSTR.Where(r => r.Id == salesRate.MilkCode).Select(s => s.MilkType).FirstOrDefault();
                return View(salesRate);
            }
        }


        [HttpPost]
        public ActionResult EditMilkSalesRate(MilkSalesRate_MSTR model)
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
                    return RedirectToAction("MilkSalesList", new { Msg = "Milk Sales Rate Updated Successfully" });
                }
                catch
                {
                    return RedirectToAction("MilkSalesList", new { Msg = "Milk Sales Rate Updation Failed" });
                }
            }
        }

        public ActionResult DeleteSalesRate(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.MilkSalesRate_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.MilkSalesRate_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("MilkSalesList", new { Msg = "Sales Rate Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("MilkSalesList", new { Err = "Sales Rate Is Not Deleted.It Is Used In Application Data...." });
                }
            }
        }


        public JsonResult getZone(int code)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var zone = db.Zone_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => s.Zone).FirstOrDefault();

                return Json(zone, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getMilkType(int code)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var milk = db.MilkType_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => s.MilkType).FirstOrDefault();

                return Json(milk, JsonRequestBehavior.AllowGet);
            }
        }


        #endregion

        #region  Product MASTER

        public ActionResult ProdiuctList(string Msg, string Err)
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
                List<ProductModelView> model = new List<ProductModelView>();
                var productList = db.Product_MSTR.Where(r => r.AreaId == areaId).ToList();
                var productOpeningDetails = db.ProductOpeningStocks.Where(r => r.AreaId == areaId).ToList();
                //var productList = from p in db.Product_MSTR
                //                  where p.AreaId == areaId
                //                  orderby p.DsrPosition.HasValue descending, p.DsrPosition
                //                  select p;

                foreach (var item in productList)
                {
                    model.Add(new ProductModelView
                    {
                        ProductCode = item.BasicProduct_MSTR.Code,
                        BasicProductName = item.BasicProduct_MSTR.ProductName,
                        DsrPosition = item.DsrPosition == null ? 100000 : item.DsrPosition,
                        PackSize = item.PackSize,
                        PackUnitCode = item.PackUnit_MSTR.Code == null ? " " : item.PackUnit_MSTR.Code,
                        PurchasePriceB = item.PurchasePriceB,
                        RetailerPriceN = item.RetailerPriceN,
                        RetailerPriceB = item.RetailerPriceB,
                        PurchasePriceN = item.PurchasePriceN,
                        DecimalPlace=item.DecimalPlace,
                        OpeningStock = productOpeningDetails.Where(r => r.ProductId == item.Id).Select(s => s.OpeningStock).FirstOrDefault() == null ? 0 : productOpeningDetails.Where(r => r.ProductId == item.Id).Select(s => s.OpeningStock).FirstOrDefault(),
                        Vat = item.Vat,
                        Id = item.Id
                    });

                }
                return View(model.OrderBy(o => o.DsrPosition));
            }

        }

        public ActionResult CreateProduct()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var basicProduct = db.BasicProduct_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.basic = basicProduct;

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
        public ActionResult CreateProduct(ProductModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    Product_MSTR product_MSTR = new Product_MSTR();
                    product_MSTR.AreaId = areaId;
                    product_MSTR.CreatedBy = userId;
                    product_MSTR.CreatedOn = DateTime.Now;
                    product_MSTR.DecimalPlace = model.DecimalPlace;
                    product_MSTR.DsrPosition = model.DsrPosition;
                    product_MSTR.IsActive = model.IsActive;
                    product_MSTR.OpeningStock = model.OpeningStock;
                    product_MSTR.PackSize = model.PackSize;
                    product_MSTR.PackSizeUnitId = model.PackUnit;
                    product_MSTR.ProductId = model.ProductId;
                    product_MSTR.PurchasePriceB = model.PurchasePriceB;
                    product_MSTR.PurchasePriceN = model.PurchasePriceN;
                    product_MSTR.RetailerPriceB = model.RetailerPriceB;
                    product_MSTR.RetailerPriceN = model.RetailerPriceN;
                    product_MSTR.UnitId = model.Unit;
                    product_MSTR.Vat = model.Vat;
                    product_MSTR.Hsn_Code = model.Hsn_Code;
                    db.Product_MSTR.Add(product_MSTR);
                    db.SaveChanges();

                    ProductOpeningStock productOpeningStock = new ProductOpeningStock();
                    productOpeningStock.ProductId = product_MSTR.Id;
                    productOpeningStock.AreaId = areaId;
                    productOpeningStock.CreatedBy = userId;
                    productOpeningStock.CreatedOn = DateTime.Now;
                    productOpeningStock.FYearId = fYear;
                    productOpeningStock.OpeningStock = product_MSTR.OpeningStock;
                    db.ProductOpeningStocks.Add(productOpeningStock);
                    db.SaveChanges();
                    return RedirectToAction("ProdiuctList", new { Msg = "Product Create Successfully" });
                }
                catch
                {

                    return RedirectToAction("ProdiuctList", new { Err = "Product Creation Failed" });
                }

            }
        }

        public ActionResult EditProduct(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var basicProduct = db.BasicProduct_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Code
                }).ToList();
                ViewBag.basic = basicProduct;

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

                var product = db.Product_MSTR.Where(r => r.Id == id).FirstOrDefault();
                product.OpeningStock = db.ProductOpeningStocks.Where(r => r.ProductId == product.Id).Select(s => s.OpeningStock).FirstOrDefault();
                ViewBag.basicProductName = product.BasicProduct_MSTR.ProductName; //db.BasicProduct_MSTR.Where(r => r.Id == product.ProductId).Select(s => s.ProductName).FirstOrDefault();
                // ViewBag.MilkType = db.MilkType_MSTR.Where(r => r.Id == salesRate.MilkCode).Select(s => s.MilkType).FirstOrDefault();
                return View(product);
            }
        }

        [HttpPost]
        public ActionResult EditProduct(Product_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    //model.IsActive = true;
                    model.AreaId = areaId;

                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();

                    var opDetails = db.ProductOpeningStocks.Where(r => r.ProductId == model.Id).FirstOrDefault();
                    opDetails.OpeningStock = model.OpeningStock;
                    db.SaveChanges();
                    return RedirectToAction("ProdiuctList", new { Msg = "Product Updated Successfully" });
                }
                catch
                {
                    return RedirectToAction("ProdiuctList", new { Msg = "Product Updation Failed" });
                }
            }
        }

        public ActionResult DeleteProduct(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var proOp = db.ProductOpeningStocks.Where(r => r.ProductId == Id).FirstOrDefault();
                    var product = db.Product_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.ProductOpeningStocks.Remove(proOp);
                    db.Product_MSTR.Remove(product);

                    db.SaveChanges();
                    return RedirectToAction("ProdiuctList", new { Msg = "Product Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("ProdiuctList", new { Err = "Product Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }


        public JsonResult getBasicProduct(int code)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var basic = db.BasicProduct_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => s.ProductName).FirstOrDefault();

                return Json(basic, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region BASIC Product
        public ActionResult BasicProductList(string Msg, string Err)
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
                var basicProduct = db.BasicProduct_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(basicProduct);
            }
        }

        public ActionResult CreateBasicProduct()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateBasicProduct(BasicProduct_MSTR model)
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
                    db.BasicProduct_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("BasicProductList", new { Msg = "Basic Product Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("BasicProductList", new { Err = "Basic Product Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditBasicProduct(int id)
        {

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.BasicProduct_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditBasicProduct(BasicProduct_MSTR model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("BasicProductList", new { Msg = "Basic Product Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("BasicProductList", new { Err = "Basic Product Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteBasicProduct(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.BasicProduct_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.BasicProduct_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("BasicProductList", new { Msg = "Basic Product Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("BasicProductList", new { Err = "Basic Product Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }

        #endregion

        #region UNIT MASTER
        public ActionResult UnitList(string Msg, string Err)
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
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var route = db.Unit_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(route);
            }
        }

        public ActionResult CreateUnit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateUnit(Unit_MSTR model)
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
                    db.Unit_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("UnitList", new { Msg = "Unit Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("UnitList", new { Err = "Unit Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditUnit(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Unit_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditUnit(Unit_MSTR model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("UnitList", new { Msg = "Unit Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("UnitList", new { Err = "Unit Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteUnit(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Unit_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Unit_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("UnitList", new { Msg = "Unit Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("UnitList", new { Err = "Unit Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }

        #endregion

        #region PACK UNIT MASTER
        public ActionResult PackUnitList(string Msg, string Err)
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
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var route = db.PackUnit_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(route);
            }
        }

        public ActionResult CreatePackUnit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreatePackUnit(PackUnit_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.AreaId = areaId;
                    db.PackUnit_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("PackUnitList", new { Msg = "Pack Unit Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("PackUnitList", new { Err = "Pack Unit Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditPackUnit(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.PackUnit_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditPackUnit(PackUnit_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    model.AreaId = areaId;
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("PackUnitList", new { Msg = "Pack Unit Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("PackUnitList", new { Err = "Pack Unit Updation Failed...." });
                }
            }
        }

        public ActionResult DeletePackUnit(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.PackUnit_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.PackUnit_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("PackUnitList", new { Msg = "Pack Unit Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("PackUnitList", new { Err = "Pack Unit Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }

        #endregion

        #region Milk DEPO MASTER
        public ActionResult DepoList(string Msg, string Err)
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
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var depo = db.Depo_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(depo);
            }
        }

        public ActionResult CreateDepo()
        {

            return View();
        }

        [HttpPost]
        public ActionResult CreateDepo(Depo_MSTR model)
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
                    db.Depo_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("DepoList", new { Msg = "Depo Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("DepoList", new { Err = "Depo Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditDepo(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Depo_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditDepo(Depo_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    int userId = Convert.ToInt32(Session["userid"]);
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("DepoList", new { Msg = "Depo Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("DepoList", new { Err = "Depo Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteDepo(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Depo_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Depo_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("DepoList", new { Msg = "Depo Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("DepoList", new { Err = "Depo Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }

        public JsonResult getDepo(int code)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var depo = db.Depo_MSTR.Where(r => r.Id == code && r.AreaId == areaId).Select(s => s.Name).FirstOrDefault();

                return Json(depo, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Depo RATE
        public ActionResult DepoRateList(string Msg, string Err)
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
                List<DepoRateModelView> model = new List<DepoRateModelView>();
                var depoRate = db.DepoRate_MSTR.Where(r => r.AreaId == areaId).OrderBy(r => r.DepoId).ThenBy(r => r.ZoneId).ToList();
                foreach (var item in depoRate)
                {
                    model.Add(new DepoRateModelView
                    {
                        ZoneName = item.Zone_MSTR.Zone,
                        MilkName = item.MilkType_MSTR.MilkType,
                        DepoName = item.Depo_MSTR.Name,
                        MorningCrate = item.MorningCrate,
                        EveningCrate = item.EveningCrate,
                        PurchasePrice = item.PurchasePrice,
                        IsActive = item.IsActive,
                        Id = item.Id
                    });
                }
                return View(model);
            }

        }

        public ActionResult CreateDepoRate()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var milkCode = db.MilkType_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.MilkCode
                }).ToList();
                ViewBag.Milk = milkCode;

                var depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.Depo = depo;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateDepoRate(DepoRateModelView model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    var checkcodeDuplicate = db.DepoRate_MSTR.Any(c => c.AreaId == areaId && c.ZoneId == model.ZoneId && c.DepoId == model.DepoId && c.MilkTypeId == model.MilkTypeId && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("DepoRateList", new { Err = "Depo Rate For This Milk Type Already Exist..." });
                    }

                    DepoRate_MSTR depoRate_MSTR = new DepoRate_MSTR();
                    depoRate_MSTR.MilkTypeId = model.MilkTypeId;
                    depoRate_MSTR.ZoneId = model.ZoneId;
                    depoRate_MSTR.DepoId = model.DepoId;
                    depoRate_MSTR.MorningCrate = model.MorningCrate;
                    depoRate_MSTR.EveningCrate = model.EveningCrate;
                    depoRate_MSTR.PurchasePrice = model.PurchasePrice;
                    depoRate_MSTR.IsActive = true;
                    depoRate_MSTR.CreatedBy = userId;
                    depoRate_MSTR.CreatedOn = DateTime.Now;
                    depoRate_MSTR.AreaId = areaId;
                    db.DepoRate_MSTR.Add(depoRate_MSTR);
                    db.SaveChanges();
                    return RedirectToAction("DepoRateList", new { Msg = "Depo Rate Creatrd Successfully" });
                }
                catch
                {

                    return RedirectToAction("DepoRateList", new { Err = "Depo Rate Creation Failed" });
                }
            }
        }

        public ActionResult EditDepoRate(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var milkCode = db.MilkType_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.MilkCode
                }).ToList();
                ViewBag.Milk = milkCode;

                var depo = db.Depo_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
                ViewBag.Depo = depo;
                var depoRate = db.DepoRate_MSTR.Where(r => r.Id == id && r.AreaId == areaId).FirstOrDefault();
                ViewBag.DepoName = depoRate.Depo_MSTR.Name;
                ViewBag.ZoneName = depoRate.Zone_MSTR.Zone;
                ViewBag.milkType = depoRate.MilkType_MSTR.MilkType;
                return View(depoRate);
            }
        }


        [HttpPost]
        public ActionResult EditDepoRate(DepoRate_MSTR model)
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
                    return RedirectToAction("DepoRateList", new { Msg = "Depo Rate Updated Successfully" });
                }
                catch
                {
                    return RedirectToAction("DepoRateList", new { Msg = "Depo Rate Updation Failed" });
                }
            }
        }

        public ActionResult DeleteDepoRate(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    var type = db.DepoRate_MSTR.Where(r => r.Id == Id && r.AreaId == areaId).FirstOrDefault();
                    db.DepoRate_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("DepoRateList", new { Msg = "Depo Rate Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("DepoRateList", new { Err = "Depo Rate Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }
        #endregion

        #region BANK MASTER
        public ActionResult BankList(string Msg, string Err)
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
                var depo = db.Bank_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(depo);
            }
        }

        public ActionResult CreateBank()
        {

            return View();
        }

        [HttpPost]
        public ActionResult CreateBank(Bank_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = userId;
                    model.AreaId = areaId;
                    db.Bank_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("BankList", new { Msg = "Bank Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("BankList", new { Err = "Bank Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditBank(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Bank_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditBank(Bank_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                int userId = Convert.ToInt32(Session["userid"]);
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("BankList", new { Msg = "Bank Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("BankList", new { Err = "Bank Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteBank(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Bank_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Bank_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("BankList", new { Msg = "Bank Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("BankList", new { Err = "Bank Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }
        #endregion

        #region PARTY
        public ActionResult PartyList(string Msg, string Err)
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
                List<PartyModelView> model = new List<PartyModelView>();
                var party = db.Party_MSTR.Where(r => r.AreaId == areaId).ToList();
                foreach (var item in party)
                {
                    model.Add(new PartyModelView
                    {
                        ZoneName = item.Zone_MSTR.Zone,
                        PartyCode = item.PartyCode,
                        Name = item.Name,
                        OpeningCrate = item.OpeningCrate,
                        OpeningBalance = item.OpeningBalance,
                        Id = item.Id

                    });

                }
                return View(model);
            }

        }

        public ActionResult CreateParty()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;
                return View();
            }
        }

        [HttpPost]
        public ActionResult CreateParty(PartyModelView model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var checkcodeDuplicate = db.Party_MSTR.Any(c => c.AreaId == areaId && c.ZoneId == model.ZoneId && c.PartyCode == model.PartyCode && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("PartyList", new { Err = "Party Code Already Exist..." });
                    }

                    var checkNameDuplicate = db.Party_MSTR.Any(c => c.AreaId == areaId && c.ZoneId == model.ZoneId && c.Name == model.Name && c.IsActive == true);
                    if (checkNameDuplicate)
                    {
                        return RedirectToAction("PartyList", new { Err = "Party Name Already Exist..." });
                    }
                    Party_MSTR party_MSTR = new Party_MSTR();
                    party_MSTR.PartyCode = model.PartyCode;
                    party_MSTR.Name = model.Name;
                    party_MSTR.ZoneId = model.ZoneId;
                    party_MSTR.OpeningCrate = model.OpeningCrate;
                    party_MSTR.OpeningBalance = model.OpeningBalance;
                    party_MSTR.CreatedBy = userId;
                    party_MSTR.CreatedOn = DateTime.Now;
                    party_MSTR.AreaId = areaId;
                    party_MSTR.IsActive = true;
                    db.Party_MSTR.Add(party_MSTR);
                    db.SaveChanges();

                    OpeningBalance openingBalance = new OpeningBalance();
                    openingBalance.PartyId = party_MSTR.Id;
                    openingBalance.OpeningBalance1 = model.OpeningBalance;
                    openingBalance.FYearId = 1;
                    openingBalance.CreatedBy = userId;
                    openingBalance.CreatedOn = DateTime.Now;
                    db.OpeningBalances.Add(openingBalance);
                    db.SaveChanges();
                    return RedirectToAction("PartyList", new { Msg = "Party Creatrd Successfully" });
                }
                catch
                {

                    return RedirectToAction("PartyList", new { Err = "Party Creation Failed" });
                }
            }
        }

        public ActionResult EditParty(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;


                var party = db.Party_MSTR.Where(r => r.Id == id).FirstOrDefault();
                ViewBag.ZoneName = db.Zone_MSTR.Where(r => r.Id == party.ZoneId).Select(s => s.Zone).FirstOrDefault();

                return View(party);
            }
        }


        [HttpPost]
        public ActionResult EditParty(Party_MSTR model)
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
                    var openingBal = db.OpeningBalances.Where(r => r.PartyId == model.Id).FirstOrDefault();
                    openingBal.OpeningBalance1 = model.OpeningBalance;
                    openingBal.AreaId = areaId;
                    db.SaveChanges();
                    return RedirectToAction("PartyList", new { Msg = "Party Updated Successfully" });
                }
                catch
                {
                    return RedirectToAction("PartyList", new { Msg = "Party Updation Failed" });
                }
            }
        }

        public ActionResult DeleteParty(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Party_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Party_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("PartyList", new { Msg = "Party Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("PartyList", new { Err = "Party Is Not Deleted.It Is Used In Application Data..." });
                }
            }
        }

        #endregion

        #region CREDIT LIMIT
        public ActionResult CreditLimitList(string Msg, string Err)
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
                List<RetailerModelView> model = new List<RetailerModelView>();
                var retailer = db.Retailer_MSTR.Where(r => r.AreaId == areaId).ToList();
                foreach (var item in retailer)
                {
                    model.Add(new RetailerModelView
                    {
                        Zone = item.Zone_MSTR.Zone,
                        RetailerCode = item.RetailerCode,
                        RetailerName = item.RetailerName,
                        ExtendedCreditLimit = item.ExtendedCreditLimit,
                        SecurityDeposite = item.SecurityDeposite,
                        ClosingBalance = item.ClosingBalance,
                        CreditLimit = item.CreditLimit,
                        MobileNo = item.MobileNo,
                        Id = item.Id
                    });
                }
                return View(model);
            }

        }


        public ActionResult EditCreditLimit(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var zoneCode = db.Zone_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.ZoneCode
                }).ToList();
                ViewBag.Zone = zoneCode;

                var route = db.Route_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RouteDescription
                }).ToList();
                ViewBag.Route = route;

                var retailer = db.Retailer_MSTR.Where(r => r.Id == id && r.AreaId == areaId).FirstOrDefault();
                ViewBag.ZoneName = retailer.Zone_MSTR.Zone; //db.Zone_MSTR.Where(r => r.Id == retailer.ZoneCode).Select(s => s.Zone).FirstOrDefault();
                // ViewBag.MilkType = db.MilkType_MSTR.Where(r => r.Id == salesRate.MilkCode).Select(s => s.MilkType).FirstOrDefault();
                return View(retailer);
            }
        }


        [HttpPost]
        public ActionResult EditCreditLimit(Retailer_MSTR model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = userId;
                    model.IsActive = true;
                    model.AreaId = areaId;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("EditCreditLimit", new { Msg = "Retailer Updated Successfully" });
                }
                catch
                {
                    return RedirectToAction("EditCreditLimit", new { Msg = "Retailer Updation Failed" });
                }
            }
        }


        #endregion


    }
}
