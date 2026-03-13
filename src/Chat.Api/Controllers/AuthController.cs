using Chat.Api.Application.Services.Auth;
using Chat.Api.Application.Services.Auth.Contracts;
using Chat.Api.Application.Services.Localization;
using Chat.Api.Application.Services.SimpleUsers;
using Chat.Api.Application.Services.SimpleUsers.Contracts;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[Route("api/auth")]
public class AuthController(
    ISimpleUserService simpleUserService,
    ILocalizationService localizationService) : AuthorizedController
{
    /// <summary>
    /// Sign up a new user with the provided username and password. Returns a token if successful.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("sign-up")]
    public async Task<IResult> SingIn([FromBody] SimpleUserRequest request)
    {
        var result = await simpleUserService.SingIn(request);
        return result.IsSuccess? Results.Ok(result.Data): result.ToProblemDetails(localizationService);
    }

    /// <summary>
    /// Sign in an existing user with the provided username and password. Returns a token if successful.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("sign-in")]
    public async Task<IResult> LogIn([FromBody] SimpleUserRequest request)
    {
        var result = await simpleUserService.LogIn(request);
        return result.IsSuccess? Results.Ok(result.Data): result.ToProblemDetails(localizationService);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IResult> GetAll([FromQuery] SimpleUserFilterRequest request)
    {
        var result = await simpleUserService.GetAllAsync(request);
        return result.IsSuccess ? Results.Ok(result.Data) : result.ToProblemDetails(localizationService);
    }
}