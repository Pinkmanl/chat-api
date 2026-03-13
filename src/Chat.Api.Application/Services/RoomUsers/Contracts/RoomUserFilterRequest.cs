using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.RoomUsers.Contracts;

public record RoomUserFilterRequest(
    int? RoomId,
    int? UserId) : BaseFilter
{
}
