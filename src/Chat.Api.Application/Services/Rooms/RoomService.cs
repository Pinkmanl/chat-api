using Chat.Api.Application.Repositories;
using Chat.Api.Application.Services.Rooms.Contracts;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Chat.Api.Application.Services.Rooms;

public class RoomService(
    IRepositoryBase<Room, int> roomRepository,
    IRepositoryBase<SimpleUser, int> userRepository,
    IHttpContextAccessor httpContextAccessor) : IRoomService
{
    private int GetCurrentUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User
            .Claims.FirstOrDefault(c => c.Type == "id");

        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }

    public async Task<Result> CreateRoom(RoomRequest request)
    {
        var userId = GetCurrentUserId();

        if (request.IsGroup)
        {
            if (request.UserIds is null || !request.UserIds.Any())
                return RoomErrors.UsersRequired;

            var existingUsers = await userRepository.GetAllAsQueryable()
                .Where(u => request.UserIds.Contains(u.Id))
                .Select(u => u.Id)
                .ToListAsync();

            if (existingUsers.Count != request.UserIds.Count)
                return RoomErrors.NotFound;

            var room = new Room
            {
                Name = request.Name,
                CreatorId = userId,
                IsGroup = true,
                Users = new List<RoomUser>()
            };

            room.Users.Add(new RoomUser { UserId = userId });

            foreach (var id in existingUsers)
            {
                if (id == userId) continue;
                room.Users.Add(new RoomUser { UserId = id });
            }

            await roomRepository.AddAsync(room);
        }
        else
        {
            if (request.UserIds is null)
                return RoomErrors.UsersRequired;

            if (userId == request.UserIds[0])
                return RoomErrors.CannotSendToSelf;

            var targetUser = await userRepository.GetAllAsQueryable()
                .FirstOrDefaultAsync(u => u.Id == request.UserIds[0]);

            if (targetUser is null)
                return RoomErrors.NotFound;

            var currentUser = await userRepository.GetAllAsQueryable()
                .FirstOrDefaultAsync(u => u.Id == userId);

            var privateRoomExists = await roomRepository.GetAllAsQueryable()
                .Include(r => r.Users)
                .AnyAsync(r => r.IsGroup == false &&
                               r.Users.Any(u => u.UserId == userId) &&
                               r.Users.Any(u => u.UserId == request.UserIds[0]));

            if (privateRoomExists)
                return RoomErrors.Exists;

            var room = new Room
            {
                Name = $"private_{userId}_{request.UserIds[0]}",
                CreatorId = userId,
                IsGroup = false,
                Users = new List<RoomUser>
                {
                    new RoomUser { UserId = userId, DisplayName = targetUser.UserName },
                    new RoomUser { UserId = request.UserIds[0], DisplayName = currentUser.UserName }
                }
            };

            await roomRepository.AddAsync(room);
        }

        return Result.Success();
    }

    public async Task<Result> JoinRoom(JoinRoomRequest request)
    {
        var room = await roomRepository.GetAllAsQueryable()
            .Include(r => r.Users)
            .FirstOrDefaultAsync(r => r.Id == request.RoomId);

        if (room is null || room.IsGroup is false)
            return RoomErrors.NotFound;

        var userId = GetCurrentUserId();

        if (room.Users.Any(u => u.UserId == userId))
            return RoomErrors.Exists;

        room.Users.Add(new RoomUser
        {
            UserId = userId,
            RoomId = room.Id
        });

        await roomRepository.UpdateAsync(room);

        return Result.Success();
    }
}