using Chat.Api.Application.Extensions;
using Chat.Api.Application.Repositories;
using Chat.Api.Application.Services.Auth.Authentication;
using Chat.Api.Application.Services.Auth.Contracts;
using Chat.Api.Application.Services.SimpleUsers.Contracts;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.SimpleUsers;

public class SimpleUserService(
    IRepositoryBase<SimpleUser, int> simpleUserRepository,
    IRepositoryBase<RefreshToken, long> refreshTokenRepository,
    IJwtProvider jwtProvider,
    IOptions<JwtOptions> options,
    IHttpContextAccessor contextAccessor
) : ISimpleUserService
{
    private readonly JwtOptions _jwtOptions = options.Value;


    public async Task<Result<TokenResponse>> SingIn(SimpleUserRequest request)
    {
        var existing = await simpleUserRepository
                           .GetAllAsQueryable()
                           .FirstOrDefaultAsync(u => u.UserName == request.UserName);

        if (existing is not null)
            return SimpleUserErrors.Exists;

        var user = new SimpleUser
        {
            UserName = request.UserName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await simpleUserRepository.AddAsync(user);

        var token = jwtProvider.GenerateAccessToken(user);
        await SaveRefreshTokenAsync(user.Id);

        return new TokenResponse
        {
            AccessToken = new JwtSecurityTokenHandler()
              .WriteToken(token),
            ExpireDate = token.ValidTo
        };
    }

    public async Task<Result<TokenResponse>> LogIn(SimpleUserRequest request)
    {
        var existingUser = await simpleUserRepository
            .GetAllAsQueryable()
            .FirstOrDefaultAsync(u => u.UserName == request.UserName);

        if (existingUser is null)
            return SimpleUserErrors.NotFound;

        var isValid = BCrypt.Net.BCrypt.Verify(
            request.Password,
            existingUser.PasswordHash);

        if (!isValid)
            return SimpleUserErrors.ErrorPassword;

        var token = jwtProvider.GenerateAccessToken(existingUser);
        await SaveRefreshTokenAsync(existingUser.Id);

        return new TokenResponse
        {
            AccessToken = new JwtSecurityTokenHandler()
              .WriteToken(token),
            ExpireDate = token.ValidTo
        };
    }

    public async Task<Result<PagedList<SimpleUserResponse>>> GetAllAsync(SimpleUserFilterRequest request) 
    {
        var query = simpleUserRepository.GetAllAsQueryable(asNoTracking: true)
    .Where(n => !n.IsDeleted);

        query = query.OrderByDescending(n => n.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip(request.PageIndex * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var mappedItems = items.Select(MapToResponse).ToList();
        var pagedResult = new PagedList<SimpleUserResponse>(
            mappedItems,
            totalCount,
            request.PageIndex,
            request.PageSize
        );

        return pagedResult;
    }

    private async Task SaveRefreshTokenAsync(int userId)
    {
        var tokens = await refreshTokenRepository
            .GetAllAsQueryable()
            .Where(x => !x.IsRevoked && x.UserId == userId)
            .ToListAsync();

        foreach (var token in tokens)
            token.IsRevoked = true;

        await refreshTokenRepository.SaveChangesAsync();

        var refreshToken = GenerateRefreshToken();
        var expirationInMinutes = _jwtOptions.RefreshTokenExpiration;

        RefreshToken newToken = new()
        {
            TokenHash = refreshToken,
            UserId = userId,
            ExpiryDate = DateTime.Now.AddMinutes(expirationInMinutes),
            IsRevoked = false
        };

        await refreshTokenRepository.AddAsync(newToken);

        contextAccessor.HttpContext!.SetCookie(
            "refresh-token",
            refreshToken,
            DateTime.Now.AddMinutes(expirationInMinutes));
    }

    private string GenerateRefreshToken()
    {
        var randomBytes = new byte[32];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);

        return Convert.ToBase64String(randomBytes);
    }

    private static SimpleUserResponse MapToResponse(SimpleUser user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        CreatedAt = user.CreatedAt
    };
}