using Chat.Api.Application.Repositories;
using Chat.Api.Application.Services.Messages.Contracts;
using Chat.Api.Application.Services.Notifications;
using Chat.Api.Application.Services.Rooms;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Chat.Api.Application.Services.Messages;

public class MessageService(
    IRepositoryBase<Message, int> messageRepository,
    IRepositoryBase<RoomUser, int> roomUserRepository,
    IHttpContextAccessor httpContextAccessor,
    IHubNotificationService notificationService) : IMessageService  // <-- qo'shildi
{
    private int GetCurrentUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User
            .Claims.FirstOrDefault(c => c.Type == "id");

        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }

    public async Task<Result<MessageResponse>> SendMessageAsync(MessageRequest request)
    {
        var userId = GetCurrentUserId();

        var isMember = await roomUserRepository.GetAllAsQueryable()
           .AnyAsync(x => x.RoomId == request.RoomId && x.UserId == userId);

        if (!isMember)
            return RoomErrors.NotFound;

        var message = new Message
        {
            SenderId = userId,
            Description = request.Description,
            RoomId = request.RoomId
        };

        await messageRepository.AddAsync(message);

        var response = MapToResponse(message);

        // ✅ Real-time: roomdagi hamma ulangan userlarga yuborish
        await notificationService.SendMessageToRoomAsync(request.RoomId, response);

        return response;
    }

    public async Task<Result<PagedList<MessageResponse>>> GetMessages(GetMessagesFilterRequest request)
    {
        var userId = GetCurrentUserId();

        var isMember = await roomUserRepository.GetAllAsQueryable()
            .AnyAsync(x => x.RoomId == request.RoomId && x.UserId == userId);

        if (!isMember)
            return RoomErrors.NotFound;

        var query = messageRepository.GetAllAsQueryable()
            .Where(x => x.RoomId == request.RoomId);

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(x =>
                EF.Functions.ToTsVector("simple", x.Description)
                .Matches(EF.Functions.PlainToTsQuery(request.SearchTerm)));
        }

        query = query.OrderByDescending(n => n.CreatedAt);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip(request.PageIndex * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var mappedItems = items.Select(MapToResponse).ToList();

        return new PagedList<MessageResponse>(
            mappedItems,
            totalCount,
            request.PageIndex,
            request.PageSize);
    }

    public async Task<Result<MessageResponse>> UpdateAsync(int id, UpdateMessageRequest request)
    {
        var userId = GetCurrentUserId();
        var message = await messageRepository.GetByIdAsync(id);

        if (message.SenderId != userId || message.IsDeleted)
            return RoomErrors.NotFound;

        message.Description = request.Description;
        await messageRepository.UpdateAsync(message);

        var response = MapToResponse(message);

        // ✅ Real-time: tahrirlangan xabarni yuborish
        await notificationService.MessageUpdatedAsync(message.RoomId, response);

        return response;
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var userId = GetCurrentUserId();
        var message = await messageRepository.GetByIdAsync(id);

        if (message.SenderId != userId)
            return RoomErrors.NotFound;

        message.IsDeleted = true;
        await messageRepository.UpdateAsync(message);

        // ✅ Real-time: o'chirilgan xabarni yuborish
        await notificationService.MessageDeletedAsync(message.RoomId, id);

        return Result.Success();
    }

    private static MessageResponse MapToResponse(Message message) => new()
    {
        Id = message.Id,
        SenderId = message.SenderId,
        RoomId = message.RoomId,
        CreatedAt = message.CreatedAt,
        IsDeleted = message.IsDeleted,
        Description = message.IsDeleted ? "deleted message" : message.Description,
    };
}