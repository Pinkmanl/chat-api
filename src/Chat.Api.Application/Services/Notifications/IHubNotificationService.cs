using Chat.Api.Application.Services.Messages.Contracts;

namespace Chat.Api.Application.Services.Notifications;

public interface IHubNotificationService
{
    Task SendMessageToRoomAsync(int roomId, MessageResponse message);
    Task MessageUpdatedAsync(int roomId, MessageResponse message);
    Task MessageDeletedAsync(int roomId, int messageId);
}
