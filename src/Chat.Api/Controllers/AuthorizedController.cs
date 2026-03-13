using Chat.Api.Application.Services.Auth.Authentication;
using Chat.Api.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Chat.Api.Controllers;

/// <inheritdoc />
[ApiController]
[Authorize]
public class AuthorizedController : ControllerBase
{
    private int? _userId;

    /// <summary>
    /// Current user identifier
    /// </summary>
    public int UserId
    {
        get
        {
            if (_userId.HasValue)
                return _userId.Value;

            var rawValue = HttpContext.User.FindFirstValue(CustomClaims.Id) ??
                           throw new UnauthorizedException($"Required claim not found");

            var value = Convert.ChangeType(rawValue, typeof(int));

            _userId = (int)(value ?? throw new UnauthorizedException($"Required claim not found"));

            return _userId.Value;
        }
    }
}