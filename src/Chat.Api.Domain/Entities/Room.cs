using Chat.Api.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Domain.Entities;

public class Room : AuditableModelBase<int>
{
    public string Name { get; set; }
    public int CreatorId { get; set; }
    public bool IsGroup { get; set; }

    public ICollection<RoomUser> Users { get; set; }
}