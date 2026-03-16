using Chat.Api.Application.Services.Messages.Contracts;
using Chat.Api.Application.Services.Notifications;
using Chat.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Api.Services;

public class SignalRNotificationService(IHubContext<ChatHub> hubContext) : IHubNotificationService
{
    public async Task SendMessageToRoomAsync(int roomId, MessageResponse message)
    {
        await hubContext.Clients
            .Group($"room_{roomId}")
            .SendAsync("ReceiveMessage", message);
    }

    public async Task MessageUpdatedAsync(int roomId, MessageResponse message)
    {
        await hubContext.Clients
            .Group($"room_{roomId}")
            .SendAsync("MessageUpdated", message);
    }

    public async Task MessageDeletedAsync(int roomId, int messageId)
    {
        await hubContext.Clients
            .Group($"room_{roomId}")
            .SendAsync("MessageDeleted", new { messageId, roomId });
    }
}
