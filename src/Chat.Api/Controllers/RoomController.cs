using Chat.Api.Application.Services.Localization;
using Chat.Api.Application.Services.Messages;
using Chat.Api.Application.Services.Messages.Contracts;
using Chat.Api.Application.Services.Rooms;
using Chat.Api.Application.Services.Rooms.Contracts;
using Chat.Api.Application.Services.RoomUsers;
using Chat.Api.Application.Services.RoomUsers.Contracts;
using Chat.Api.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

/// <inheritdoc />
[Route("api/rooms")]
public class RoomController(
    IRoomService roomService,
    IRoomUserService roomUserService,
    ILocalizationService localizationService) : AuthorizedController
{

    /// <summary>
    /// Creates a new room based on the specified request data.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IResult> CreateRoom([FromBody] RoomRequest request)
    {
        var result = await roomService.CreateRoom(request);
        return result.IsSuccess ? Results.Ok() : result.ToProblemDetails(localizationService);
    }

    /// <summary>
    /// joins the user to the specified room based on the provided request data.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost("join-room")]
    public async Task<IResult> JoinRoom([FromBody] JoinRoomRequest request)
    {
        var result = await roomService.JoinRoom(request);
        return result.IsSuccess ? Results.Ok() : result.ToProblemDetails(localizationService);
    }

    /// <summary>
    /// Gets the list of rooms that the user is a member of, based on the specified filter criteria in the request.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IResult> GetRoomAsync([FromQuery] RoomUserFilterRequest request)
    {
        var result = await roomUserService.GetAllAsync(request);
        return result.IsSuccess ? Results.Ok(result.Data) : result.ToProblemDetails(localizationService);
    }
}