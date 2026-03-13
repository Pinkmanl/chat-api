using Chat.Api.Application.Services.Auth.Contracts;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace Chat.Api.Application.Services.Auth
{
    public interface IAuthService
    {
        Task<Result<TokenResponse>> LoginWithCredentialsAsync(CredentialsLoginRequest request);
    }
}
