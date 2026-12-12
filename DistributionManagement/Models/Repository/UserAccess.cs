using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DistributionManagement.Models.Repository
{
    public class UserAccess
    {
        sinhamarketingEntities db = new sinhamarketingEntities();

        public IEnumerable<Menu> GetMenuheader(int userid, int areaId)
        {

            var roleId = db.Users_MSTR.Where(r => r.Id == userid && r.AreaId == areaId).Select(s => s.RoleId).FirstOrDefault();
            var menu = from submenu in db.Menu_MSTR
                       join access in db.MenuAccessUsers
                       on submenu.AccessMenuId equals access.AccessMenuId
                       //where access.AssignedUserId == userid && access.CompanyId == compid && access.RoleId==roleId
                       where access.AreaId == areaId && access.RoleId == roleId

                       select new Menu
                       {

                           Id = submenu.Id,
                           Name = submenu.Name,
                           AccessMenuId = submenu.AccessMenuId,
                           AccessMenuHeaderId = submenu.AccessMenuHeaderId,
                           CreatePermission = access.CreatePermission,
                           DeletePermission = access.DeletePermission,
                           EditPermission = access.EditPermission
                       };

            return menu;

        }
    }
}