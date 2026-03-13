using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Rooms.Contracts;

public record RoomMessageResponse
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public string Description { get; set; }
    public int RoomId { get; set; }
    public DateTime CreatedAt { get; set; }
}