using Chat.Api.Application.Services.RoomUsers.Contracts;
using Chat.Api.Application.Services.SimpleUsers.Contracts;
using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.RoomUsers;

public interface IRoomUserService
{
    Task<Result<PagedList<RoomUserResponse>>> GetAllAsync(RoomUserFilterRequest request);
}