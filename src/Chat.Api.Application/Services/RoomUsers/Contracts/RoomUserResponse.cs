using Chat.Api.Application.Services.SimpleUsers.Contracts;
using Chat.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.RoomUsers.Contracts;

public record RoomUserResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RoomId { get; set; }
    public string? LastMessage { get; set; }
    public string RoomName { get; set; }
    public bool IsGroup { get; set; }
}