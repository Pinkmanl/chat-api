using Chat.Api.Application.Services.Messages.Contracts;
using Chat.Api.Application.Services.Rooms.Contracts;
using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Rooms;

public interface IRoomService
{
    Task<Result> CreateRoom(RoomRequest request);
    Task<Result> JoinRoom(JoinRoomRequest request);
}