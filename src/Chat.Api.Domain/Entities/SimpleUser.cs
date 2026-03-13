using Chat.Api.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Domain.Entities;

public class SimpleUser : AuditableModelBase<int>
{
    public string UserName { get; set; }
    public string PasswordHash { get; set; }
}