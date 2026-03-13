using Chat.Api.Application.Services.RoomUsers.Contracts;
using Chat.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Rooms.Contracts;

public record RoomResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsGroup { get; set; }
    public List<RoomUserResponse> Users { get; set; } = new();
}