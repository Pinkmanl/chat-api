using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Rooms;

public class RoomErrors
{
    public static readonly Error NotFound = Error.NotFound(
    "Room.NotFound.");

    public static readonly Error Exists = Error.Exists(
    "Room.Exists.");

    public static readonly Error CannotSendToSelf = Error.CannotSendToSelf(
    "Room.CannotSendToSelf.");

    public static readonly Error UsersRequired = Error.UsersRequired(
    "Room.CannotSendToSelf.");
}