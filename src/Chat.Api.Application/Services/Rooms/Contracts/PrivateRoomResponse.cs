using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Rooms.Contracts;

public class PrivateRoomResponse
{
    public int RoomId { get; set; }
    public int CurrentUserId { get; set; }
    public int OtherUserId { get; set; }
    public string OtherUserName { get; set; }
}
