using Chat.Api.Application.Repositories;
using Chat.Api.Application.Services.RoomUsers.Contracts;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.RoomUsers;

public class RoomUserService(
    IRepositoryBase<RoomUser, int> roomUsersRepository,
    IRepositoryBase<Message, int> messageRepository,
    IHttpContextAccessor httpContextAccessor) : IRoomUserService
{
    private int GetCurrentUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User
            .Claims.FirstOrDefault(c => c.Type == "id");

        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }

    public async Task<Result<PagedList<RoomUserResponse>>> GetAllAsync(RoomUserFilterRequest request)
    {
        var currentUserId = GetCurrentUserId();

        var query = roomUsersRepository.GetAllAsQueryable()
            .Where(d => !d.IsDeleted)
            .Where(d => d.UserId == currentUserId)
            .Include(d => d.Room)
            .AsNoTracking();

        if (request.RoomId != null)
            query = query.Where(x => x.RoomId == request.RoomId);

        if (request.UserId != null)
            query = query.Where(x => x.UserId == request.UserId);

        query = query.OrderByDescending(x => x.CreatedAt);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip(request.PageIndex * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var mappedItems = items
            .Select(MapToResponse)
            .ToList();

        var pagedResult = new PagedList<RoomUserResponse>(
            mappedItems,
            totalCount,
            request.PageIndex,
            request.PageSize
        );

        return pagedResult;
    }

    private RoomUserResponse MapToResponse(RoomUser roomUser)
    {
        var messagequery = messageRepository.GetAllAsQueryable()
        .Where(x => x.RoomId == roomUser.RoomId)
        .OrderByDescending(x => x.CreatedAt)
        .FirstOrDefault();

        return new RoomUserResponse
        {
            Id = roomUser.Id,
            UserId = roomUser.UserId,
            RoomId = roomUser.RoomId,
            RoomName = roomUser.DisplayName?.Trim() ?? roomUser.Room.Name,
            LastMessage = messagequery?.Description.ToString(),
            IsGroup = roomUser.Room.IsGroup
        };
    }
}
