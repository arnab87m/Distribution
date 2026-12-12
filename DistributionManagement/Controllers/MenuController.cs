using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;

namespace DistributionManagement.Controllers
{
      [SessionExpire]
    public class MenuController : Controller
    {
        sinhamarketingEntities db = new sinhamarketingEntities();
        [HttpGet]
        //public ActionResult ShowAllMenu(string Msg, string Err)
        //{

        //    if (Msg != null)
        //    {
        //        ViewBag.Message = Msg;
        //    }
        //    else
        //    {
        //        ViewBag.Error = Err;
        //    }
        //    MenuAccessModelView model = new MenuAccessModelView();
        //    int areaId = Convert.ToInt32(Session["areaid"]);
        //    string roleName = Convert.ToString(Session["Role"]);
        //    int roleId = Convert.ToInt32(Session["RoleId"]);
        //    if (roleName == "Super Admin")
        //    {
        //       // var subid = db.Role_MSTR.Where(d => d.RoleName == "Sub Admin").Select(d=>d.Id).FirstOrDefault();
        //       var sub= db.Role_MSTR.Where(d =>d.RoleName == "Sub Admin").FirstOrDefault();
        //
        //       //ViewBag.Role = sub;
        //        var list = db.Menu_MSTR.OrderBy(d => d.AccessMenuHeaderId).ToList();
        //        var selectedlist = db.MenuAccessUsers.Where(d => d.RoleId == sub.Id && d.AreaId == areaId).ToList();
        //        List<Menu> list1 = new List<Menu>();
        //        foreach (var item in list)
        //        {
        //            var slist = new Menu();
        //            slist.Name = item.Name + "    (" + db.MenuHeader_MSTR.Where(r => r.Id == item.AccessMenuHeaderId).Select(s => s.MenuName).FirstOrDefault() + ")";
        //            slist.AccessMenuId = item.AccessMenuId;
        //            slist.MenuId = item.Id;
        //            var checkInselectedlist = selectedlist.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
        //            if(checkInselectedlist !=null)
        //            {
        //                slist.CreatePermission = checkInselectedlist.CreatePermission;
        //                slist.EditPermission = checkInselectedlist.EditPermission;
        //                slist.DeletePermission = checkInselectedlist.DeletePermission;
        //            }
        //            list1.Add(slist);
        //        }
        //        model.listMenu = list1;
        //        model.RoleId = sub.Id;
        //        model.Role = sub.RoleName;
        //    }
        //    if (roleName == "Sub Admin")
        //    {
                
        //        var sub = db.Role_MSTR.Where(d => d.RoleName == "Moderator").FirstOrDefault();
        //        //ViewBag.Role = sub;
        //        var userAccess = db.MenuAccessUsers.Where(r => r.AreaId == areaId && r.RoleId == roleId).ToList();
        //        var list = userAccess.ToList();
        //        var selectedlist = db.MenuAccessUsers.Where(d => d.RoleId == sub.Id && d.AreaId == areaId).ToList();
               
        //        List<Menu> list1 = new List<Menu>();
        //        foreach (var item in list)
        //        {
        //            var slist = new Menu();
        //            slist.Name = item.Name + "    (" + db.MenuHeader_MSTR.Where(r => r.Id == item.Menu_MSTR.AccessMenuHeaderId).Select(s => s.MenuName).FirstOrDefault() + ")";
        //            slist.AccessMenuId = item.AccessMenuId;
        //            slist.MenuId = item.Id;
        //            var checkInselectedlist = selectedlist.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
        //            if (checkInselectedlist != null)
        //            {
        //                slist.CreatePermission = checkInselectedlist.CreatePermission;
        //                slist.EditPermission = checkInselectedlist.EditPermission;
        //                slist.DeletePermission = checkInselectedlist.DeletePermission;
        //            }
        //            var chksubad = userAccess.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
        //            if (chksubad!=null)
        //            {
        //                slist.PreCreatePermission = chksubad.CreatePermission;
        //                slist.PreEditPermission = chksubad.EditPermission;
        //                slist.PreDeletePermission = chksubad.DeletePermission;
        //            }
        //            list1.Add(slist);
        //        }
        //        model.listMenu = list1;
        //        model.RoleId = sub.Id;
        //        model.Role = sub.RoleName;
        //    }

        //    if (roleName == "Moderator")
        //    {
      
        //        var sub = db.Role_MSTR.Where(d => d.RoleName == "Sales Person").FirstOrDefault();
        //        var userAccess = db.MenuAccessUsers.Where(r => r.AreaId == areaId && r.RoleId == roleId).ToList();
        //        var list = userAccess.ToList();
        //        var selectedlist = db.MenuAccessUsers.Where(d => d.RoleId == sub.Id && d.AreaId == areaId).ToList();
        //        List<Menu> list1 = new List<Menu>();
        //        foreach (var item in list)
        //        {
        //            var slist = new Menu();
        //            slist.Name = item.Name + "    (" + db.MenuHeader_MSTR.Where(r => r.Id == item.Menu_MSTR.AccessMenuHeaderId).Select(s => s.MenuName).FirstOrDefault() + ")";
        //            slist.AccessMenuId = item.AccessMenuId;
        //            slist.MenuId = item.Id;
        //            var checkInselectedlist = selectedlist.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
        //            if (checkInselectedlist != null)
        //            {
        //                slist.CreatePermission = checkInselectedlist.CreatePermission;
        //                slist.EditPermission = checkInselectedlist.EditPermission;
        //                slist.DeletePermission = checkInselectedlist.DeletePermission;
        //            }

        //            var chksubad = userAccess.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
        //            if (chksubad != null)
        //            {
        //                slist.PreCreatePermission = chksubad.CreatePermission;
        //                slist.PreEditPermission = chksubad.EditPermission;
        //                slist.PreDeletePermission = chksubad.DeletePermission;
        //            }
        //            list1.Add(slist);
        //        }
        //        model.listMenu = list1;
        //        model.RoleId = sub.Id;
        //        model.Role = sub.RoleName;
        //    }
           
        //    return View(model);
        //}

        public ActionResult ShowAllMenu(int RoleId,string Msg, string Err)
        {

            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            MenuAccessModelView model = new MenuAccessModelView();
            int areaId = Convert.ToInt32(Session["areaid"]);
            //string roleName = Convert.ToString(Session["Role"]);
            //int roleId = Convert.ToInt32(Session["RoleId"]);
            if (RoleId == 0)
            {

                var sub = db.Role_MSTR.Where(r => r.AreaId == areaId && r.RoleName != "Super Admin").ToList();
                ViewBag.Role = sub;
                var list = db.Menu_MSTR.OrderBy(d => d.AccessMenuHeaderId).ToList();
                List<Menu> list1 = new List<Menu>();
                foreach (var item in list)
                {
                    var slist = new Menu();
                    slist.Name = item.Name + "    (" + db.MenuHeader_MSTR.Where(r => r.Id == item.AccessMenuHeaderId).Select(s => s.MenuName).FirstOrDefault() + ")";
                    slist.AccessMenuId = item.AccessMenuId;
                    slist.MenuId = item.Id;
                    list1.Add(slist);
                }
                model.listMenu = list1;
           
            }

            else
            {
                var sub1 = db.Role_MSTR.Where(r => r.AreaId == areaId && r.RoleName != "Super Admin").ToList();
                ViewBag.Role = sub1;
                var sub = db.Role_MSTR.Where(d => d.Id == RoleId).FirstOrDefault();
                //var userAccess = db.MenuAccessUsers.Where(r => r.AreaId == areaId).ToList();
                var list = db.Menu_MSTR.OrderBy(d => d.AccessMenuHeaderId).ToList();
                var selectedlist = db.MenuAccessUsers.Where(d => d.RoleId == RoleId && d.AreaId == areaId).ToList();
                List<Menu> list1 = new List<Menu>();
                foreach (var item in list)
                {
                    var slist = new Menu();
                    slist.Name = item.Name + "    (" + db.MenuHeader_MSTR.Where(r => r.Id == item.AccessMenuHeaderId).Select(s => s.MenuName).FirstOrDefault() + ")";
                    slist.AccessMenuId = item.AccessMenuId;
                    slist.MenuId = item.Id;
                    //slist.CreatePermission = item.CreatePermission;
                    //slist.EditPermission = item.EditPermission;
                    //slist.DeletePermission = item.DeletePermission;
                    //var checkInselectedlist = selectedlist.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
                    //if (checkInselectedlist != null)
                    //{
                    //    slist.CreatePermission = checkInselectedlist.CreatePermission;
                    //    slist.EditPermission = checkInselectedlist.EditPermission;
                    //    slist.DeletePermission = checkInselectedlist.DeletePermission;
                    //}

                    var chksubad = selectedlist.Where(s => s.MenuId == slist.MenuId).FirstOrDefault();
                    if (chksubad != null)
                    {
                        slist.PreCreatePermission = chksubad.CreatePermission;
                        slist.PreEditPermission = chksubad.EditPermission;
                        slist.PreDeletePermission = chksubad.DeletePermission;
                        slist.CreatePermission = chksubad.CreatePermission;
                        slist.EditPermission = chksubad.EditPermission;
                        slist.DeletePermission = chksubad.DeletePermission;
                    }
                    list1.Add(slist);
                }
                model.listMenu = list1;
                model.RoleId = RoleId;
                model.Role = sub.RoleName;
            }
            return View(model);
        }

        [HttpPost]

        public ActionResult ShowAllMenu(MenuAccessModelView model)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            MenuAccessUser menuAccessUser = new MenuAccessUser();
            try
            {
                var menuaccess = db.MenuAccessUsers.Where(d => d.AreaId == areaId && d.RoleId == model.RoleId).ToList();
                foreach (var menulist in menuaccess)
                {
                    db.MenuAccessUsers.Remove(menulist);
                    db.SaveChanges();

                }
                foreach (var item in model.listMenu)
                {
                    if (item.CreatePermission == true || item.DeletePermission == true || item.EditPermission == true)
                    {
                        menuAccessUser.MenuId = item.MenuId;
                        menuAccessUser.Name = item.AccessMenuId;
                        menuAccessUser.AccessMenuId = item.AccessMenuId;
                        menuAccessUser.CreatePermission = item.CreatePermission;
                        menuAccessUser.DeletePermission = item.DeletePermission;
                        menuAccessUser.EditPermission = item.EditPermission;
                        menuAccessUser.CreatedBy = 1;
                        menuAccessUser.CreatedOn = DateTime.Now;
                        menuAccessUser.AreaId = areaId;
                        menuAccessUser.RoleId = model.RoleId;
                        db.MenuAccessUsers.Add(menuAccessUser);
                        db.SaveChanges();
                    }
                }

                return RedirectToAction("ShowAllMenu", new {RoleId=model.RoleId, Msg = "Menu has been assign successfuly" });
            }

            catch
            {
                return RedirectToAction("ShowAllMenu", new {RoleId=model.RoleId, Err = "Menu cannot be assigned" });
            }
        }

        //[HttpPost]
        //public ActionResult ShowAllMenu(string company, string role, string menu, string menuId)
        //{
        //    try
        //    {
        //        int areaId = Convert.ToInt32(Session["areaid"]);
        //        var menuaccess = db.MenuAccessUsers.Where(d => d.AreaId == areaId && d.RoleId == roleid).ToList();
        //        foreach (var menulist in menuaccess)
        //        {
        //            db.MenuAccessUsers.Remove(menulist);
        //            db.SaveChanges();

        //        }

        //        MenuAccessUser access = new MenuAccessUser();


        //        string[] value = menu.Split(',');
        //        string[] id = menuId.Split(',');
        //        var i = 0;
        //        foreach (var key in value)
        //        {
        //            access.RoleId = Convert.ToInt32(role);
        //            access.AssignedUserId = 0;
        //            access.CreatedBy = 1;
        //            access.Userid = userid;
        //            access.CreatedOn = DateTime.Now;
        //            access.Name = key;
        //            access.AccessManuId = id[i];
        //            db.MenuaccessUser_USA.Add(access);

        //            i++;
        //        }
        //        db.SaveChanges();


        //        var setup = db.SetUps.Where(d => d.CompanyId == companyid).FirstOrDefault();
        //        if (setup.Assign != true)
        //        {
        //            if (db.MenuaccessUser_USA.Where(d => d.CompanyId == companyid).Count() > 0)
        //            {
        //                setup.Assign = true;
        //                db.SaveChanges();
        //            }
        //        }
        //        return RedirectToAction("ShowAllMenu", new { Msg = "Menu has been assign successfuly" });
        //    }
        //    catch
        //    {

        //        return RedirectToAction("ShowAllMenu", new { Err = "Menu cannot be assigned" });

        //    }
        //}




        //public JsonResult GetUserName(int type)
        //{

        //    long companyid = Convert.ToInt32(Session["companyid"]);

        //    int userid = Convert.ToInt32(Session["userid"]);


        //    var group = rep.GetUsersName(type, companyid, userid);
        //    return Json(group, JsonRequestBehavior.AllowGet);
        //}





        [HttpGet]
        public JsonResult ShowAllAccessMenu(int roleId)
        {
            int areaId = Convert.ToInt32(Session["areaid"]);
            List<Menu> list1 = new List<Menu>();
            var acess = db.MenuAccessUsers.Where(d => d.AreaId == areaId && d.RoleId == roleId).ToList();
            foreach (var menu in acess)
            {
                var usermenu = new Menu();
                usermenu.Name = menu.Name;
                usermenu.AccessMenuId = menu.AccessMenuId;
                usermenu.CreatePermission = menu.CreatePermission;
                usermenu.DeletePermission = menu.DeletePermission;
                usermenu.EditPermission = menu.EditPermission;
                list1.Add(usermenu);
            }
            return Json(list1, JsonRequestBehavior.AllowGet);
        }


    }
}
