using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Rooms.Contracts;

public record PrivateRoomRequest
{
    public int TargetUserId { get; set; }
}