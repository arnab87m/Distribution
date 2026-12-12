using DistributionManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace DistributionManagement.Controllers
{
    public class GeneralSettingController : Controller
    {
        //
        // GET: /GeneralSetting/

        [SessionExpire]
        public ActionResult EditAllow(string Msg, string Err)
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
                Setting model = new Setting();
                int areaId = Convert.ToInt32(Session["areaid"]);
                var editAllow = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Days Allows To Edit").FirstOrDefault();
                model.Name = editAllow.Name;
                model.Allow = editAllow.Allow;
                model.AreaId = editAllow.AreaId;
                model.Id = editAllow.Id;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditAllow(Setting model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    model.ModifiedBy = 1;
                    model.ModifiedOn = DateTime.Now;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("EditAllow", new { Msg = "Edit Action Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("EditAllow", new { Err = "Edit Action Updation Failed...." });
                }
            }
        }


        public ActionResult CreditLimitAction(string Msg, string Err)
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
                li.Add(new SelectListItem { Text = "No", Value = "0" });
                li.Add(new SelectListItem { Text = "Yes", Value = "1" });
                ViewBag.Allow = li;

                Setting model = new Setting();
                int areaId = Convert.ToInt32(Session["areaid"]);
                var editAllow = db.Settings.Where(r => r.AreaId == areaId && r.Name == "Enable Or Disable Credit Limit").FirstOrDefault();
                model.Name = editAllow.Name;
                model.Allow = editAllow.Allow;
                model.AreaId = editAllow.AreaId;
                model.EnableCreditLimit = editAllow.EnableCreditLimit;
                model.Id = editAllow.Id;
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult CreditLimitAction(Setting model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    model.ModifiedBy = 1;
                    model.ModifiedOn = DateTime.Now;
                    if (model.Allow == 0)
                    {
                        model.EnableCreditLimit = "No";
                    }
                    else { model.EnableCreditLimit = "Yes"; }
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("CreditLimitAction", new { Msg = "Edit Action Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("CreditLimitAction", new { Err = "Edit Action Updation Failed...." });
                }
            }
        }


        #region NEW EDIT PERMISSION
        public ActionResult EditSetting(string Msg, string Err)
        {
            int AreaId = Convert.ToInt32(Session["areaid"]);
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            MenuAccessModelView model = new MenuAccessModelView();
            List<EditPermission> editSet = new List<EditPermission>();
            //Edit_Setting editSet = new Edit_Setting();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var role = db.Role_MSTR.Where(r => r.AreaId == AreaId).ToList();
                var currentSet = db.Edit_Setting.Where(r => r.AreaId == AreaId).ToList();
                if (currentSet.Count() > 0)
                {
                    var super = currentSet.Where(r => r.RoleId == 1).FirstOrDefault();
                    editSet.Add(new EditPermission
                    {
                        Role = super.RoleName,
                        RoleId = super.RoleId,
                        Allow = super.Allow,
                    });

                    foreach (var item1 in role)
                    {
                        var details = currentSet.Where(r => r.RoleId == item1.Id).FirstOrDefault();
                        if (details != null)
                        {
                            editSet.Add(new EditPermission
                            {
                                Role = details.RoleName,
                                RoleId = details.RoleId,
                                Allow = details.Allow,
                            });
                        }

                        else
                        {
                            if (item1.RoleName != "Super Admin")
                            {
                                editSet.Add(new EditPermission
                                {
                                    Role = item1.RoleName,
                                    RoleId = item1.Id,
                                    Allow = 0,
                                });
                            }
                        }
                    }
                }
                else
                {

                    foreach (var item in role)
                    {
                        editSet.Add(new EditPermission
                        {
                            Role = item.RoleName,
                            RoleId = item.Id,
                            Allow = 0,
                        });
                    }

                }
                model.permissionEdit = editSet;
                return View(model);

            }
        }

        [HttpPost]
        public ActionResult EditSetting(MenuAccessModelView model)
        {
            int AreaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var currentSet = db.Edit_Setting.Where(r => r.AreaId == AreaId).ToList();
                if (currentSet.Count() > 0)
                {
                    foreach (var item in currentSet)
                    {
                        db.Edit_Setting.Remove(item);
                    }
                    db.SaveChanges();
                }

                foreach (var item in model.permissionEdit)
                {
                    Edit_Setting edit_Setting = new Edit_Setting();
                    if (item.Role == "Super Admin")
                    {
                        item.RoleId = 1;
                    }
                    edit_Setting.Allow = item.Allow;
                    edit_Setting.AreaId = AreaId;
                    edit_Setting.CreatedBy = userId;
                    edit_Setting.CreatedOn = DateTime.Now;
                    edit_Setting.EnableCreditLimit = "Yes";
                    edit_Setting.Name = "Days Allows To Edit";
                    edit_Setting.RoleId = item.RoleId;
                    edit_Setting.RoleName = item.Role;
                    db.Edit_Setting.Add(edit_Setting);
                }
                db.SaveChanges();
                return RedirectToAction("EditSetting", new { Msg = "Edit Setting Created Sucessfully" });

            }
        }

        #endregion

        #region NEW CREDIT LIMIT PERMISSION
        public ActionResult CreditLimit(string Msg, string Err)
        {

            int AreaId = Convert.ToInt32(Session["areaid"]);
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            MenuAccessModelView model = new MenuAccessModelView();
            List<CreditLimitPermission> editSet = new List<CreditLimitPermission>();
            //Edit_Setting editSet = new Edit_Setting();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var role = db.Role_MSTR.Where(r => r.AreaId == AreaId).ToList();
                var currentSet = db.CreditLimitActions.Where(r => r.AreaId == AreaId).ToList();
                if (currentSet.Count() > 0)
                {
                    var super = currentSet.Where(r => r.RoleId == 1).FirstOrDefault();
                    editSet.Add(new CreditLimitPermission
                    {
                        Role = "Super Admin",
                        RoleId = super.RoleId,
                        Allow = super.Status,
                        Amount = super.Amount
                    });

                    foreach (var item1 in role)
                    {
                        var details = currentSet.Where(r => r.RoleId == item1.Id).FirstOrDefault();
                        if (details != null)
                        {
                            editSet.Add(new CreditLimitPermission
                            {
                                Role = role.Where(r => r.Id == item1.Id).Select(s => s.RoleName).FirstOrDefault(),
                                RoleId = details.RoleId,
                                Allow = details.Status,
                                Amount = details.Amount
                            });
                        }

                        else
                        {
                            if (item1.RoleName != "Super Admin")
                            {
                                editSet.Add(new CreditLimitPermission
                                {
                                    Role = role.Where(r => r.Id == item1.Id).Select(s => s.RoleName).FirstOrDefault(),
                                    RoleId = details == null ? item1.Id : details.RoleId,
                                    Allow = details == null ? false : details.Status,
                                    Amount = details == null ? 0 : details.Amount
                                });
                            }
                        }
                    }
                }
                else
                {

                    foreach (var item in role)
                    {
                        editSet.Add(new CreditLimitPermission
                        {
                            Role = item.RoleName,
                            RoleId = item.Id,
                            Allow = false,
                            Amount = 0
                        });
                    }

                }
                model.permissionCredit = editSet;
                return View(model);

            }
        }

        [HttpPost]
        public ActionResult CreditLimit(MenuAccessModelView model)
        {
            int AreaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var currentSet = db.CreditLimitActions.Where(r => r.AreaId == AreaId).ToList();
                if (currentSet.Count() > 0)
                {
                    foreach (var item in currentSet)
                    {
                        db.CreditLimitActions.Remove(item);
                    }
                    db.SaveChanges();
                }

                foreach (var item in model.permissionCredit)
                {
                    CreditLimitAction credit_Setting = new CreditLimitAction();
                    if (item.Role == "Super Admin")
                    {
                        item.RoleId = 1;
                    }
                    credit_Setting.Status = item.Allow;
                    credit_Setting.AreaId = AreaId;
                    credit_Setting.CreatedBy = userId;
                    credit_Setting.CreatedOn = DateTime.Now;
                    credit_Setting.RoleId = item.RoleId;
                    credit_Setting.Amount = item.Amount;
                    db.CreditLimitActions.Add(credit_Setting);
                }
                db.SaveChanges();
                return RedirectToAction("CreditLimit", new { Msg = "Edit Setting Created Sucessfully" });

            }
        }

        public ActionResult CreditLimit_Product(string Msg, string Err)
        {

            int AreaId = Convert.ToInt32(Session["areaid"]);
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            MenuAccessModelView model = new MenuAccessModelView();
            List<CreditLimitPermission> editSet = new List<CreditLimitPermission>();
            //Edit_Setting editSet = new Edit_Setting();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var role = db.Role_MSTR.Where(r => r.AreaId == AreaId).ToList();
                var currentSet = db.CreditLimitAction_Product.Where(r => r.AreaId == AreaId).ToList();
                if (currentSet.Count() > 0)
                {
                    var super = currentSet.Where(r => r.RoleId == 1).FirstOrDefault();
                    editSet.Add(new CreditLimitPermission
                    {
                        Role = "Super Admin",
                        RoleId = super.RoleId,
                        Allow = super.Status,
                        Amount = super.Amount,
                    });

                    foreach (var item1 in role)
                    {
                        var details = currentSet.Where(r => r.RoleId == item1.Id).FirstOrDefault();
                        if (details != null)
                        {
                            editSet.Add(new CreditLimitPermission
                            {
                                Role = role.Where(r => r.Id == item1.Id).Select(s => s.RoleName).FirstOrDefault(),
                                RoleId = details.RoleId,
                                Allow = details.Status,
                                Amount = details.Amount
                            });
                        }

                        else
                        {
                            if (item1.RoleName != "Super Admin")
                            {

                                editSet.Add(new CreditLimitPermission
                                {
                                    Role = role.Where(r => r.Id == item1.Id).Select(s => s.RoleName).FirstOrDefault(),
                                    RoleId = details == null ? item1.Id : details.RoleId,
                                    Allow = details == null ? false : details.Status,
                                    Amount = details == null ? 0 : details.Amount
                                });

                            }
                        }
                    }
                }
                else
                {

                    foreach (var item in role)
                    {
                        editSet.Add(new CreditLimitPermission
                        {
                            Role = item.RoleName,
                            RoleId = item.Id,
                            Allow = false,
                            Amount = 0
                        });
                    }

                }
                model.permissionCredit = editSet;
                return View(model);

            }
        }

        [HttpPost]
        public ActionResult CreditLimit_Product(MenuAccessModelView model)
        {
            int AreaId = Convert.ToInt32(Session["areaid"]);
            int userId = Convert.ToInt32(Session["userid"]);
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var currentSet = db.CreditLimitAction_Product.Where(r => r.AreaId == AreaId).ToList();
                if (currentSet.Count() > 0)
                {
                    foreach (var item in currentSet)
                    {
                        db.CreditLimitAction_Product.Remove(item);
                    }
                    db.SaveChanges();
                }

                foreach (var item in model.permissionCredit)
                {
                    CreditLimitAction_Product credit_Setting = new CreditLimitAction_Product();
                    if (item.Role == "Super Admin")
                    {
                        item.RoleId = 1;
                    }
                    credit_Setting.Status = item.Allow;
                    credit_Setting.AreaId = AreaId;
                    credit_Setting.CreatedBy = userId;
                    credit_Setting.CreatedOn = DateTime.Now;
                    credit_Setting.RoleId = item.RoleId;
                    credit_Setting.Amount = item.Amount;
                    db.CreditLimitAction_Product.Add(credit_Setting);
                }
                db.SaveChanges();
                return RedirectToAction("CreditLimit_Product", new { Msg = "Product Edit Setting Created Sucessfully" });

            }
        }
        #endregion

    }
}
