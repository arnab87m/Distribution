using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace DistributionManagement.Models
{
    public class MenuAccessModelView
    {
        public long RoleId { get; set; }
        public string Role { get; set; }
        public List<Menu> listMenu { get; set; }
        public List<EditPermission> permissionEdit { get; set; }
        public List<CreditLimitPermission> permissionCredit { get; set; }
    }

    public class Menu
    {
        public long Id { get; set; }
        public long MenuId { get; set; }
        public long AccessMenuHeaderId { get; set; }
        public string Name { get; set; }

        public string AccessMenuId { get; set; }
        public bool CreatePermission { get; set; }
        public bool EditPermission { get; set; }
        public bool DeletePermission { get; set; }
        public long AreaId { get; set; }
        public long RoleId { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public bool PreCreatePermission { get; set; }
        public bool PreEditPermission { get; set; }
        public bool PreDeletePermission { get; set; }
    }

    public class EditPermission
    {
        public long RoleId { get; set; }
        public string Role { get; set; }
        public int? Allow { get; set; }
    }

    public class CreditLimitPermission
    {
        public long? RoleId { get; set; }
        public string Role { get; set; }
        public bool Allow { get; set; }
        public decimal? Amount { get; set; }
    }
}