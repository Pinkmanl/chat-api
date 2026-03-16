using Chat.Api.Application.Services.Localization;
using Chat.Api.Application.Services.Messages;
using Chat.Api.Application.Services.Messages.Contracts;
using Chat.Api.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

/// <inheritdoc />
[Route("api/messages")]
public class MessageController(
    IMessageService messageService,
    ILocalizationService localizationService) : AuthorizedController
{
    /// <summary>
    /// Method for sending a message to a chat room. The request body should contain the room ID and the message description.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IResult> SendMessageAsync([FromBody] MessageRequest request)
    {
        var result = await messageService.SendMessageAsync(request);
        return result.IsSuccess ? Results.Ok(result.Data) : result.ToProblemDetails(localizationService);
    }

    /// <summary>
    /// Gets messages from a chat room. The request should contain the room ID and pagination parameters (page number and page size) as query parameters.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IResult> GetMessages([FromQuery] GetMessagesFilterRequest request)
    {
        var result = await messageService.GetMessages(request);
        return result.IsSuccess ? Results.Ok(result.Data) : result.ToProblemDetails(localizationService);
    }

    /// <summary>
    /// Updates the description of a message. The request should contain the message ID as a route parameter and the new description in the request body.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IResult> UpdateMessageAsync(int id, [FromBody] UpdateMessageRequest request)
    {
        var result = await messageService.UpdateAsync(id, request);
        return result.IsSuccess ? Results.Ok(result.Data) : result.ToProblemDetails(localizationService);
    }

    /// <summary>
    /// Deletes a message. The request should contain the message ID as a route parameter.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete]
    public async Task<IResult> DeleteMessageAsync(int id)
    {
        var result = await messageService.DeleteAsync(id);
        return result.IsSuccess ? Results.Ok() : result.ToProblemDetails(localizationService);
    }
}