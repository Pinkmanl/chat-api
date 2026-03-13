using Chat.Api.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Domain.Entities;

public class RoomUser : AuditableModelBase<int>
{
    public int RoomId { get; set; }
    public Room Room { get; set; }
    public string? DisplayName { get; set; }
    public int UserId { get; set; }
    public SimpleUser User { get; set; }
}