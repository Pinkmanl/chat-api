using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Chat.Api.Domain.Enums;
public enum EnumPermissionGroup
{
    [Display(Name = "Пользователи")]
    Users = 1,

    [Display(Name = "Роли")]
    Roles = 2,  
}