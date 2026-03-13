using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chat.Api.Domain.Entities.Common;

namespace Chat.Api.Domain.Entities;

public class Message : AuditableModelBase<int>
{
    public int SenderId { get; set; }

    public string Description { get; set; }

    public int RoomId { get; set; }
    public Room Room { get; set; }
}