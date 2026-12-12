using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Data.Entity.Validation;

namespace DistributionManagement.Controllers
{
      [SessionExpire]
    public class RoleUserController : Controller
    {
        //
        // GET: /RoleUser/

        #region ROLE

        public ActionResult RoleList(string Msg, string Err)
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
                var roles = db.Role_MSTR.Where(r => r.AreaId == areaId).ToList();
                return View(roles);
            }
        }

        public ActionResult CreateRole()
        {

            return View();
        }

        [HttpPost]
        public ActionResult CreateRole(Role_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    var checkcodeDuplicate = db.Role_MSTR.Any(c => c.AreaId == areaId && c.RoleName == model.RoleName && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("RoleList", new { Err = "This Type Of Role Already Exist..." });
                    }
                    model.CreatedOn = DateTime.Now;
                    model.CreatedBy = 1;
                    model.AreaId = areaId;
                    db.Role_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("RoleList", new { Msg = "Role Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RoleList", new { Err = "Role Does Not Save Successfully...." });
                }

            }
        }

        [HttpGet]
        public ActionResult EditRole(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var details = db.Role_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditRole(Role_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                //var checkcodeDuplicate = db.Role_MSTR.Any(c => c.AreaId == areaId && c.RoleName == model.RoleName && c.IsActive == true);
                //if (checkcodeDuplicate)
                //{
                //    return RedirectToAction("RoleList", new { Err = "This Type Of Role Already Exist..." });
                //}
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifiedOn = DateTime.Now;
                    model.ModifiedBy = 1;
                    model.AreaId = areaId;
                    model.IsActive = true;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("RoleList", new { Msg = "Role Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RoleList", new { Err = "Role Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteRole(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Role_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Role_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("RoleList", new { Msg = "Role Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("RoleList", new { Err = "Role Is Not Deleted.It IS Used In Application Data...." });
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

        #region User

        public ActionResult UserList(string Msg, string Err)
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
                var user = db.Users_MSTR.Include("OperationArea_MSTR").Include("Role_MSTR").Where(r => r.AreaId == areaId).ToList();
                return View(user);
            }
        }

            [HttpGet]
        public ActionResult CreateUser()
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                string roleName = Convert.ToString(Session["Role"]);
                int roleId = Convert.ToInt32(Session["RoleId"]);

                if (roleName == "Super Admin")
                {
                   var role = db.Role_MSTR.Where(r=>r.AreaId==areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RoleName
                }).ToList();
                   ViewBag.Role = role;
                }
                if (roleName == "Sub Admin")
                {
                    //ViewBag.Role = db.Role_MSTR.Where(d => d.AreaId == areaId && d.RoleName == "Moderator").ToList();
                    var role = db.Role_MSTR.Where(d => d.RoleName != "Super Admin" && d.RoleName != "Sub Admin" && d.AreaId==areaId).Select(s => new
                    {
                        Id = s.Id,
                        Name = s.RoleName
                    }).ToList();
                    ViewBag.Role = role;
                }
                if (roleName == "Moderator")
                {
                    //ViewBag.Role = db.Role_MSTR.Where(d => d.AreaId == areaId && d.RoleName == "Sales Person").ToList();
                    var role = db.Role_MSTR.Where(d =>d.RoleName == "Sales Person" && d.AreaId==areaId).Select(s => new
                    {
                        Id = s.Id,
                        Name = s.RoleName
                    }).ToList();
                    ViewBag.Role = role;
                }
                //var role = db.Role_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                //{
                //    Id = s.Id,
                //    Name = s.RoleName
                //}).ToList();
                //ViewBag.Role = role;
                return View();
            }
        }
        [HttpPost]
        public ActionResult CreateUser(Users_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    int areaId = Convert.ToInt32(Session["areaid"]);
                    var checkcodeDuplicate = db.Users_MSTR.Any(c => c.AreaId == areaId && c.Name == model.Name && c.RoleId == model.RoleId && c.IsActive == true);
                    if (checkcodeDuplicate)
                    {
                        return RedirectToAction("UserList", new { Err = "User In This Role Already Exist..." });
                    }

                    model.CreatedBy = 1;
                    model.CreatedOn = DateTime.Now;
                    model.AreaId = areaId;
                    model.IsActive = model.IsActive;
                    db.Users_MSTR.Add(model);
                    db.SaveChanges();
                    return RedirectToAction("UserList", new { Msg = "User Saved Successfully...." });
                }
                catch
                {
                    return RedirectToAction("UserList", new { Err = "User Does Not Save Successfully...." });
                }
            }
        }

        [HttpGet]
        public ActionResult EditUser(int id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int areaId = Convert.ToInt32(Session["areaid"]);
                var role = db.Role_MSTR.Where(r => r.IsActive == true && r.AreaId == areaId).Select(s => new
                {
                    Id = s.Id,
                    Name = s.RoleName
                }).ToList();
                ViewBag.Role = role;
                var details = db.Users_MSTR.Where(r => r.Id == id).FirstOrDefault();
                return View(details);
            }
        }

        [HttpPost]

        public ActionResult EditUser(Users_MSTR model)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
           
                int areaId = Convert.ToInt32(Session["areaid"]);
                //var checkcodeDuplicate = db.Users_MSTR.Any(c => c.AreaId == areaId && c.Name == model.Name && c.RoleId==model.RoleId && c.IsActive == true);
                //if (checkcodeDuplicate)
                //{
                //    return RedirectToAction("UserList", new { Err = "User In This Role Already Exist..." });
                //}
                try
                {
                    // var milkType = db.MilkType_MSTR.Where(d => d.Id == model.Id);
                    model.ModifieOn = DateTime.Now;
                    model.ModifiedBy = 1;
                    model.AreaId = areaId;
                    model.IsActive = model.IsActive;
                    db.Entry(model).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("UserList", new { Msg = "User Updated Successfully...." });
                }
                catch
                {
                    return RedirectToAction("UserList", new { Err = "User Updation Failed...." });
                }
            }
        }

        public ActionResult DeleteUser(int Id)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                try
                {
                    var type = db.Users_MSTR.Where(r => r.Id == Id).FirstOrDefault();
                    db.Users_MSTR.Remove(type);
                    db.SaveChanges();
                    return RedirectToAction("UserList", new { Msg = "User Deleted Successfully...." });
                }
                catch
                {
                    return RedirectToAction("UserList", new { Err = "User Is Not Deleted.It IS Used In Application Data...." });
                }
            }
        }

        #endregion

    }
}
